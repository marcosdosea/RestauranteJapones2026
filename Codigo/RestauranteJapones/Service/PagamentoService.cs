using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class PagamentoService : IPagamentoService
    {
        private readonly RestauranteContext context;

        public PagamentoService(RestauranteContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Registra um pagamento em um atendimento.
        /// </summary>
        /// <param name="pagamento"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public uint Create(Pagamento pagamento)
        {
            if (pagamento.Valor <= 0)
            {
                throw new ArgumentException("O valor do pagamento deve ser maior que zero.");
            }

            var atendimento = context.Atendimentos
                .FirstOrDefault(a => a.Id == pagamento.IdAtendimento);

            if (atendimento is null)
            {
                throw new ArgumentException("Atendimento não encontrado.");
            }

            if (atendimento.Status != "I")
            {
                throw new ArgumentException("Não é possível pagar um atendimento que não está em andamento.");
            }

            if (!context.Formapagamentos.Any(f => f.Id == pagamento.IdFormaPagamento))
                throw new ArgumentException("A forma de pagamento selecionada não existe.");

            var totalConta = context.Pedidos
                .Where(p => p.IdAtendimento == atendimento.Id)
                .SelectMany(p => p.Pedidoitemcardapios)
                .Join(context.Itemcardapios, i => i.IdItemCardapio, c => c.Id, (i, c) => i.Quantidade * (c.Preco ?? 0))
                .Sum();
            var total = totalConta + atendimento.TotalServico - atendimento.TotalDesconto;
            var saldo = total - GetTotalPago(atendimento.Id);

            if(pagamento.Valor > saldo)
                throw new ArgumentException(
                    $"O valor informado ({pagamento.Valor:C}) é maior que o saldo restante ({Math.Max(saldo, 0m):C}).");

            pagamento.DataHora = DateTime.Now;

            context.Pagamentos.Add(pagamento);
            context.SaveChanges();

            return pagamento.Id;
        }

        /// <summary>
        /// Busca os pagamentos de um atendimento.
        /// </summary>
        /// <param name="idAtendimento"></param>
        /// <returns></returns>
        public IEnumerable<Pagamento> GetByAtendimento(uint idAtendimento)
        {
            return context.Pagamentos
                .AsNoTracking()
                .Include(p => p.IdFormaPagamentoNavigation)
                .Where(p => p.IdAtendimento == idAtendimento)
                .OrderBy(p => p.DataHora)
                .ToList();
        }

        /// <summary>
        /// Calcula o total pago em um atendimento.
        /// </summary>
        /// <param name="idAtendimento"></param>
        /// <returns></returns>
        public decimal GetTotalPago(uint idAtendimento)
        {
            return context.Pagamentos
                .Where(p => p.IdAtendimento == idAtendimento)
                .Sum(p => (decimal?)p.Valor) ?? 0m;
        }
    }
}
