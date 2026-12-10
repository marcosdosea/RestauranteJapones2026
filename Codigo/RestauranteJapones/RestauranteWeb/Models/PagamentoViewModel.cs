using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models
{
    public class PagamentoViewModel
    {
        [Display(Name = "Código")]
        public uint? Id { get; set; }

        [Required(ErrorMessage = "Selecione uma forma de pagamento.")]
        public uint? IdFormaPagamento { get; set; }

        public List<SelectListItem> FormasPagamento { get; set; }
            = new List<SelectListItem>();

        [Required(ErrorMessage = "Informe o valor do pagamento.")]
        [Range(typeof(decimal), "0,01", "9999999999", ErrorMessage = "O valor deve ser maior que zero.")]
        [Display(Name = "Valor do pagamento")]
        public decimal Valor { get; set; }

        [Display(Name = "Total da conta")]
        public decimal TotalConta { get; set; }

        [Display(Name = "Taxa de serviço")]
        public decimal TotalServico { get; set; }

        [Display(Name = "Desconto")]
        public decimal TotalDesconto { get; set; }

        [Display(Name = "Total pago")]
        public decimal TotalPago { get; set; }

        [HiddenInput(DisplayValue = false)]
        public uint IdAtendimento { get; set; }

        public string? IdentificacaoMesa { get; set; }

        public decimal SaldoRestante =>
            Math.Max(0m, TotalConta + TotalServico - TotalDesconto - TotalPago);
    }
}
