using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;

namespace Service
{
    public class PedidoService : IPedidoService
    {
        private const string StatusAtendimentoIniciado = "I";
        private const string StatusPedidoSolicitado = "S";

        private readonly RestauranteContext context;

        public PedidoService(RestauranteContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Cria um pedido para um atendimento já iniciado.
        /// </summary>
        /// <param name="pedido">Dados do pedido.</param>
        /// <returns>O id do pedido criado.</returns>
        public int Create(Pedido pedido)
        {
            GarantirAtendimentoIniciado(pedido.IdAtendimento);

            if (pedido.DataHoraSolicitacao == default)
            {
                pedido.DataHoraSolicitacao = DateTime.Now;
            }

            if (pedido.DaaHoraAtendimento == default)
            {
                pedido.DaaHoraAtendimento = pedido.DataHoraSolicitacao;
            }

            if (string.IsNullOrWhiteSpace(pedido.Status))
            {
                pedido.Status = StatusPedidoSolicitado;
            }

            context.Pedidos.Add(pedido);
            context.SaveChanges();
            return (int)pedido.Id;
        }

        /// <summary>
        /// Atualiza um pedido existente.
        /// </summary>
        /// <param name="pedido">Dados do pedido.</param>
        public void Update(Pedido pedido)
        {
            GarantirAtendimentoIniciado(pedido.IdAtendimento);

            var atual = context.Pedidos.Find(pedido.Id);
            if (atual is null)
            {
                return;
            }

            atual.DataHoraSolicitacao = pedido.DataHoraSolicitacao;
            atual.DaaHoraAtendimento = pedido.DaaHoraAtendimento;
            atual.IdAtendimento = pedido.IdAtendimento;
            atual.IdGarcom = pedido.IdGarcom;
            atual.Status = pedido.Status;
            context.SaveChanges();
        }

        /// <summary>
        /// Remove um pedido da base de dados.
        /// </summary>
        /// <param name="id">Id do pedido.</param>
        public void Delete(int id)
        {
            var pedido = context.Pedidos
                .Include(p => p.Pedidoitemcardapios)
                .FirstOrDefault(p => p.Id == (uint)id);

            if (pedido is null)
                return;

            var atendimento = context.Atendimentos
                .Include(a => a.Pagamentos)
                .FirstOrDefault(a => a.Id == pedido.IdAtendimento);

            if (atendimento is null ||
                atendimento.Status != StatusAtendimentoIniciado ||
                atendimento.Pagamentos.Any())
            {
                throw new InvalidOperationException(
                    "Não é possível excluir pedidos de atendimentos finalizados ou com pagamentos registrados.");
            }

            context.Pedidoitemcardapios.RemoveRange(pedido.Pedidoitemcardapios);
            context.Pedidos.Remove(pedido);

            context.SaveChanges();
        }

        /// <summary>
        /// Busca um pedido pelo id.
        /// </summary>
        /// <param name="id">Id do pedido.</param>
        /// <returns>O pedido encontrado.</returns>
        public Pedido Get(int id)
        {
            return ConsultaComRelacionamentos()
                .FirstOrDefault(pedido => pedido.Id == (uint)id)!;
        }

        /// <summary>
        /// Busca todos os pedidos.
        /// </summary>
        /// <returns>Lista de pedidos.</returns>
        public IEnumerable<Pedido> GetAll()
        {
            return ConsultaComRelacionamentos()
                .Where(pedido => pedido.IdAtendimentoNavigation.Status == StatusAtendimentoIniciado)
                .OrderByDescending(pedido => pedido.DataHoraSolicitacao)
                .ToList();
        }

        /// <summary>
        /// Busca os pedidos de um atendimento.
        /// </summary>
        /// <param name="idAtendimento">Id do atendimento.</param>
        /// <returns>Lista de pedidos do atendimento.</returns>
        public IEnumerable<Pedido> GetByAtendimento(int idAtendimento)
        {
            return ConsultaComRelacionamentos()
                .Where(pedido => pedido.IdAtendimento == (uint)idAtendimento)
                .OrderByDescending(pedido => pedido.DataHoraSolicitacao)
                .ToList();
        }

        /// <summary>
        /// Busca os pedidos por status.
        /// </summary>
        /// <param name="status">S, C ou A.</param>
        /// <returns>Lista de pedidos com o status informado.</returns>
        public IEnumerable<Pedido> GetByStatus(string status)
        {
            return ConsultaComRelacionamentos()
                .Where(pedido => pedido.Status == status)
                .OrderByDescending(pedido => pedido.DataHoraSolicitacao)
                .ToList();
        }

        /// <summary>
        /// Verifica se o atendimento está iniciado e pode receber pedidos.
        /// </summary>
        /// <param name="idAtendimento">Id do atendimento.</param>
        /// <returns>Verdadeiro quando o atendimento está iniciado.</returns>
        public bool AtendimentoPodeReceberPedidos(int idAtendimento)
        {
            if (idAtendimento <= 0)
            {
                return false;
            }

            var status = context.Atendimentos
                .AsNoTracking()
                .Where(atendimento => atendimento.Id == (uint)idAtendimento)
                .Select(atendimento => atendimento.Status)
                .FirstOrDefault();

            return status == StatusAtendimentoIniciado;
        }

        /// <summary>
        /// Lista atendimentos iniciados para o cadastro do pedido.
        /// </summary>
        /// <param name="idAtendimentoAtual">Atendimento já vinculado, quando houver.</param>
        /// <returns>Atendimentos que podem ser selecionados.</returns>
        public IEnumerable<Atendimento> GetAtendimentosDisponiveis(int? idAtendimentoAtual = null)
        {
            var idAtual = idAtendimentoAtual.GetValueOrDefault();

            return context.Atendimentos
                .Include(atendimento => atendimento.IdMesaNavigation)
                .AsNoTracking()
                .Where(atendimento =>
                    atendimento.Status == StatusAtendimentoIniciado
                    || (idAtual > 0 && atendimento.Id == (uint)idAtual))
                .OrderByDescending(atendimento => atendimento.DataHoraInicio)
                .ToList();
        }

        private IQueryable<Pedido> ConsultaComRelacionamentos()
        {
            return context.Pedidos
                .AsNoTracking()
                .Include(pedido => pedido.IdAtendimentoNavigation)
                    .ThenInclude(atendimento => atendimento.IdMesaNavigation)
                .Include(pedido => pedido.IdGarcomNavigation);
        }

        private void GarantirAtendimentoIniciado(uint idAtendimento)
        {
            if (!AtendimentoPodeReceberPedidos((int)idAtendimento))
            {
                throw new InvalidOperationException("O pedido só pode ser cadastrado para um atendimento iniciado.");
            }
        }
    }
}
