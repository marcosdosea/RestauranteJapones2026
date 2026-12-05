using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RestauranteWeb.Models
{
    public class PedidoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo {0} é de preenchimento obrigatório.")]
        [DisplayName("Data e hora da solicitação")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime DataHoraSolicitacao { get; set; }

        [Required(ErrorMessage = "O campo {0} é de preenchimento obrigatório.")]
        [DisplayName("Data e hora do atendimento do pedido")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime DaaHoraAtendimento { get; set; }

        [Required(ErrorMessage = "O campo {0} é de preenchimento obrigatório.")]
        [Range(1, uint.MaxValue, ErrorMessage = "Selecione um atendimento iniciado.")]
        [DisplayName("Atendimento")]
        public uint IdAtendimento { get; set; }

        [Required(ErrorMessage = "O campo {0} é de preenchimento obrigatório.")]
        [Range(1, uint.MaxValue, ErrorMessage = "Selecione um garçom.")]
        [DisplayName("Garçom")]
        public uint IdGarcom { get; set; }

        [Required(ErrorMessage = "O campo {0} é de preenchimento obrigatório.")]
        [RegularExpression("^[SCA]$", ErrorMessage = "O status deve ser Solicitado, Cancelado ou Atendido.")]
        [DisplayName("Status")]
        public string Status { get; set; } = "S";

        [DisplayName("Mesa")]
        public string? Mesa { get; set; }

        [DisplayName("Garçom")]
        public string? NomeGarcom { get; set; }

        public string StatusTexto => Status switch
        {
            "S" => "Solicitado",
            "C" => "Cancelado",
            "A" => "Atendido",
            _ => Status
        };
    }
}
