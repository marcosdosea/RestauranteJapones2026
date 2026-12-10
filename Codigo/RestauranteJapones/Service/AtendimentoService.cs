using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Service
{
    public class AtendimentoService : IAtendimentoService
    {
        private const string StatusIniciado = "I";
        private const string StatusFinalizado = "F";
        private const string StatusCancelado = "C";
        private const string StatusPedidoSolicitado = "S";

        private readonly RestauranteContext context;

        public AtendimentoService(RestauranteContext context)
        {
            this.context = context;
        }

        public Atendimento Iniciar(int idMesa)
        {
            using var transaction = context.Database.IsRelational()
                ? context.Database.BeginTransaction()
                : null;

            if (idMesa <= 0 || !context.Mesas.Any(mesa => mesa.Id == idMesa))
            {
                throw new InvalidOperationException("A mesa selecionada não existe.");
            }

            if (context.Atendimentos.Any(atendimento => atendimento.IdMesa == idMesa && atendimento.Status == StatusIniciado))
            {
                throw new InvalidOperationException("A mesa já possui um atendimento iniciado.");
            }

            var atendimento = new Atendimento
            {
                IdMesa = idMesa,
                DataHoraInicio = DateTime.Now,
                Status = StatusIniciado,
                TotalConta = 0,
                TotalServico = 0,
                TotalDesconto = 0,
                Total = 0
            };

            context.Atendimentos.Add(atendimento);
            context.SaveChanges();
            transaction?.Commit();
            return Get((int)atendimento.Id)!;
        }

        public Atendimento? Get(int id)
        {
            return ConsultaAtendimentos()
                .FirstOrDefault(atendimento => atendimento.Id == (uint)id);
        }

        public IEnumerable<Atendimento> GetAtivos()
        {
            return ConsultaAtendimentos()
                .Where(atendimento => atendimento.Status == StatusIniciado)
                .OrderBy(atendimento => atendimento.IdMesaNavigation.Identificacao)
                .ToList();
        }

        public int AdicionarPedido(int idAtendimento, uint idGarcom, IEnumerable<Pedidoitemcardapio> itens)
        {
            var itensRecebidos = itens?.ToList() ?? new List<Pedidoitemcardapio>();
            var atendimento = context.Atendimentos.FirstOrDefault(item => item.Id == (uint)idAtendimento);
            if (atendimento is null || atendimento.Status != StatusIniciado)
            {
                throw new InvalidOperationException("O atendimento não está iniciado.");
            }

            if (idGarcom == 0 || !context.Funcionarios.Any(funcionario => funcionario.Id == idGarcom))
            {
                throw new InvalidOperationException("O garçom selecionado não existe.");
            }

            var itensAgrupados = itensRecebidos
                .GroupBy(item => item.IdItemCardapio)
                .Select(grupo => new Pedidoitemcardapio
                {
                    IdItemCardapio = grupo.Key,
                    Quantidade = grupo.Sum(item => item.Quantidade)
                })
                .ToList();

            if (itensAgrupados.Count == 0 || itensAgrupados.Any(item => item.IdItemCardapio == 0 || item.Quantidade <= 0))
            {
                throw new InvalidOperationException("Inclua ao menos um item com quantidade positiva.");
            }

            var idsItens = itensAgrupados.Select(item => item.IdItemCardapio).ToList();
            var itensValidos = context.Itemcardapios
                .Where(item => idsItens.Contains(item.Id) && item.Ativo == 1 && item.Disponivel == "1")
                .Select(item => item.Id)
                .ToHashSet();

            if (itensValidos.Count != idsItens.Count)
            {
                throw new InvalidOperationException("Um ou mais itens selecionados não estão disponíveis.");
            }

            var pedido = new Pedido
            {
                DataHoraSolicitacao = DateTime.Now,
                DaaHoraAtendimento = DateTime.Now,
                IdAtendimento = atendimento.Id,
                IdGarcom = idGarcom,
                Status = StatusPedidoSolicitado,
                Pedidoitemcardapios = itensAgrupados
            };

            context.Pedidos.Add(pedido);
            context.SaveChanges();
            return (int)pedido.Id;
        }

        public void Finalizar(int id)
        {
            AlterarStatus(id, StatusFinalizado);
        }

        public void Cancelar(int id)
        {
            AlterarStatus(id, StatusCancelado);
        }

        private void AlterarStatus(int id, string status)
        {
            var atendimento = context.Atendimentos.Find((uint)id);
            if (atendimento is null)
            {
                throw new InvalidOperationException("O atendimento não foi encontrado.");
            }

            if (atendimento.Status != StatusIniciado)
            {
                throw new InvalidOperationException("Somente um atendimento iniciado pode ser encerrado.");
            }

            atendimento.TotalConta = context.Pedidos
                .Where(pedido => pedido.IdAtendimento == atendimento.Id)
                .SelectMany(pedido => pedido.Pedidoitemcardapios)
                .Join(context.Itemcardapios, item => item.IdItemCardapio, cardapio => cardapio.Id, (item, cardapio) => item.Quantidade * (cardapio.Preco ?? 0))
                .Sum();
            atendimento.Total = atendimento.TotalConta + atendimento.TotalServico - atendimento.TotalDesconto;

            if (status == StatusFinalizado)
            {
                var totalPago = context.Pagamentos
                    .Where(pagamento => pagamento.IdAtendimento == atendimento.Id)
                    .Sum(pagamento => (decimal?)pagamento.Valor) ?? 0m;

                if (totalPago < atendimento.Total)
                {
                    throw new InvalidOperationException(
                        $"Não é possível finalizar o atendimento: o pagamento total ainda não foi realizado (Total: {atendimento.Total:C} | Pago: {totalPago:C}).");
                }
            }

            atendimento.Status = status;
            atendimento.DataHoraFim = DateTime.Now;
            context.SaveChanges();
        }

        private IQueryable<Atendimento> ConsultaAtendimentos()
        {
            return context.Atendimentos
                .AsNoTracking()
                .Include(atendimento => atendimento.IdMesaNavigation)
                .Include(atendimento => atendimento.Pedidos)
                    .ThenInclude(pedido => pedido.IdGarcomNavigation)
                .Include(atendimento => atendimento.Pedidos)
                    .ThenInclude(pedido => pedido.Pedidoitemcardapios)
                        .ThenInclude(item => item.IdItemCardapioNavigation)
                .Include(atendimento => atendimento.Pagamentos)
                        .ThenInclude(pagamento => pagamento.IdFormaPagamentoNavigation);
        }
    }
}