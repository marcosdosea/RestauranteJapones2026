using Core;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers
{
    public static class PedidoMapper
    {
        public static Pedido ToEntity(PedidoViewModel viewModel)
        {
            return new Pedido
            {
                Id = (uint)viewModel.Id,
                DataHoraSolicitacao = viewModel.DataHoraSolicitacao,
                DaaHoraAtendimento = viewModel.DaaHoraAtendimento,
                IdAtendimento = viewModel.IdAtendimento,
                IdGarcom = viewModel.IdGarcom,
                Status = viewModel.Status
            };
        }

        public static PedidoViewModel ToViewModel(Pedido entity)
        {
            return new PedidoViewModel
            {
                Id = (int)entity.Id,
                DataHoraSolicitacao = entity.DataHoraSolicitacao,
                DaaHoraAtendimento = entity.DaaHoraAtendimento,
                IdAtendimento = entity.IdAtendimento,
                IdGarcom = entity.IdGarcom,
                Status = entity.Status,
                Mesa = entity.IdAtendimentoNavigation?.IdMesaNavigation?.Identificacao,
                NomeGarcom = entity.IdGarcomNavigation?.Nome
            };
        }

        public static IEnumerable<PedidoViewModel> ToViewModel(IEnumerable<Pedido> entities)
        {
            return entities.Select(ToViewModel);
        }
    }
}
