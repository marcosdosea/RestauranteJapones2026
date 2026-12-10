using Core;
using Mapster;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers
{
    public class PagamentoMapper
    {
        public static PagamentoViewModel ToViewModel(Pagamento pagamento)
        {
            return new PagamentoViewModel
            {
                Id = pagamento.Id,
                IdAtendimento = pagamento.IdAtendimento,
                IdFormaPagamento = pagamento.IdFormaPagamento,
                Valor = pagamento.Valor
            };
        }

        public static Pagamento ToEntity(PagamentoViewModel pagamentoViewModel)
        {
            return new Pagamento
            {
                Id = pagamentoViewModel.Id ?? 0,
                IdAtendimento = pagamentoViewModel.IdAtendimento,
                IdFormaPagamento = pagamentoViewModel.IdFormaPagamento ?? 0,
                Valor = pagamentoViewModel.Valor
            };
        }

        public static IEnumerable<PagamentoViewModel> ToViewModel(IEnumerable<Pagamento> pagamentos)
        {
            return pagamentos.Select(ToViewModel).ToList();
        }

        public static IEnumerable<Pagamento> ToEntity(IEnumerable<PagamentoViewModel> pagamentosViewModel)
        {
            return pagamentosViewModel.Select(ToEntity).ToList();
        }
    }
}
