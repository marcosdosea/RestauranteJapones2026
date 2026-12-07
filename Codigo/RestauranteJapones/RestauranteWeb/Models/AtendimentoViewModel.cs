using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models
{
    public class AtendimentoViewModel
    {
        public int Id { get; set; }

        [DisplayName("Mesa")]
        public string Mesa { get; set; } = string.Empty;

        [DisplayName("Início")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime DataHoraInicio { get; set; }

        [DisplayName("Fim")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime? DataHoraFim { get; set; }

        public string Status { get; set; } = "I";
        public string StatusTexto => Status switch
        {
            "I" => "Iniciado",
            "F" => "Finalizado",
            "C" => "Cancelado",
            _ => Status
        };

        [DisplayName("Total da Conta")]
        public decimal Total { get; set; }

        [DisplayName("Total Pago")]
        public decimal TotalPago { get; set; }

        [DisplayName("Saldo Restante")]
        public decimal SaldoRestante => Math.Max(0m, Total - TotalPago);

        public List<AtendimentoPedidoViewModel> Pedidos { get; set; } = new();
        public List<AtendimentoItemViewModel> Itens { get; set; } = new();

        [Required(ErrorMessage = "Selecione um garçom.")]
        [Range(1, uint.MaxValue, ErrorMessage = "Selecione um garçom.")]
        public uint IdGarcom { get; set; }
    }

    public class AtendimentoPedidoViewModel
    {
        public int Id { get; set; }
        public DateTime DataHoraSolicitacao { get; set; }
        public string Status { get; set; } = string.Empty;
        public string NomeGarcom { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<AtendimentoItemViewModel> Itens { get; set; } = new();
    }

    public class AtendimentoItemViewModel
    {
        public uint IdItemCardapio { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal? Preco { get; set; }

        [Range(1, 9999, ErrorMessage = "Informe uma quantidade válida.")]
        public decimal Quantidade { get; set; }
    }
}