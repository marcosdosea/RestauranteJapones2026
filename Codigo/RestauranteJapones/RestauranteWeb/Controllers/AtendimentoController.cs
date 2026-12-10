using Core;
using Core.DTO;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers
{
    public class AtendimentoController : Controller
    {
        private readonly IAtendimentoService atendimentoService;
        private readonly IMesaService mesaService;
        private readonly IFuncionarioService funcionarioService;
        private readonly IItemCardapioService itemCardapioService;
        private readonly ILogger<AtendimentoController> logger;

        public AtendimentoController(
            IAtendimentoService atendimentoService,
            IMesaService mesaService,
            IFuncionarioService funcionarioService,
            IItemCardapioService itemCardapioService,
            ILogger<AtendimentoController> logger)
        {
            this.atendimentoService = atendimentoService;
            this.mesaService = mesaService;
            this.funcionarioService = funcionarioService;
            this.itemCardapioService = itemCardapioService;
            this.logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                return View(atendimentoService.GetAtivos().Select(ToViewModel).ToList());
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao listar os atendimentos ativos.");
                TempData["ErrorMessage"] = "Não foi possível consultar os atendimentos.";
                return View(new List<AtendimentoViewModel>());
            }
        }

        public IActionResult Iniciar(int idMesa)
        {
            try
            {
                var mesa = mesaService.Get(idMesa);
                if (mesa is null)
                {
                    TempData["ErrorMessage"] = "A mesa selecionada não foi encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(new AtendimentoViewModel
                {
                    Id = mesa.Id,
                    Mesa = mesa.Identificacao
                });
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, "consultar a mesa para iniciar o atendimento");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Iniciar(AtendimentoViewModel model)
        {
            try
            {
                var atendimento = atendimentoService.Iniciar(model.Id);
                TempData["SuccessMessage"] = "Atendimento iniciado com sucesso.";
                return RedirectToAction(nameof(Details), new { id = atendimento.Id });
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                return View(model);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao iniciar o atendimento da mesa {MesaId}.", model.Id);
                ModelState.AddModelError(string.Empty, "Não foi possível iniciar o atendimento. Tente novamente.");
                return View(model);
            }
        }

        public IActionResult Details(int id)
        {
            try
            {
                var atendimento = atendimentoService.Get(id);
                if (atendimento is null)
                {
                    TempData["ErrorMessage"] = "O atendimento não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                var model = ToViewModel(atendimento);
                CarregarListas(model);
                return View(model);
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, "consultar o atendimento");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdicionarPedido(int id, AtendimentoViewModel model)
        {
            try
            {
                logger.LogInformation("Adicionando pedido ao atendimento {AtendimentoId} com {ItensCount} itens", id, model.Itens.Count);

                var itens = model.Itens
                    .Where(item => item.Quantidade > 0)
                    .Select(item => new Pedidoitemcardapio
                    {
                        IdItemCardapio = item.IdItemCardapio,
                        Quantidade = item.Quantidade
                    })
                    .ToList();

                if (!itens.Any())
                {
                    ModelState.AddModelError(string.Empty, "Selecione pelo menos um item com quantidade maior que zero.");
                    return RecarregarDetails(id, model);
                }

                atendimentoService.AdicionarPedido(id, model.IdGarcom, itens);

                TempData["SuccessMessage"] = "Pedido registrado com sucesso.";
                logger.LogInformation("Pedido adicionado com sucesso ao atendimento {AtendimentoId}", id);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Erro de operação ao registrar pedido: {Message}", exception.Message);
                ModelState.AddModelError(string.Empty, exception.Message);
                return RecarregarDetails(id, model);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao registrar pedido no atendimento {AtendimentoId}.", id);
                ModelState.AddModelError(string.Empty, "Não foi possível registrar o pedido. Tente novamente.");
                return RecarregarDetails(id, model);
            }
        }

        [HttpGet]
        public IActionResult Finalizar(int id)
        {
            try
            {
                var atendimento = atendimentoService.Get(id);
                if (atendimento is null)
                {
                    TempData["ErrorMessage"] = "O atendimento não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(ToViewModel(atendimento));
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, "consultar o atendimento para finalizar");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Finalizar(int id, AtendimentoViewModel? model)
        {
            try
            {
                var atendimento = atendimentoService.Get(id);
                if (atendimento is null)
                {
                    TempData["ErrorMessage"] = "O atendimento não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = ToViewModel(atendimento);

                // Valida se o pagamento foi realizado
                if (viewModel.Total > 0 && viewModel.TotalPago < viewModel.Total)
                {
                    TempData["ErrorMessage"] = $"Não é possível finalizar o atendimento: o pagamento total ainda não foi realizado (Total: {viewModel.Total:C} | Pago: {viewModel.TotalPago:C}).";
                    return RedirectToAction(nameof(Finalizar), new { id });
                }

                atendimentoService.Finalizar(id);
                TempData["SuccessMessage"] = "Atendimento finalizado com sucesso. A mesa está disponível para novos atendimentos.";
                logger.LogInformation("Atendimento {AtendimentoId} finalizado com sucesso.", id);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException exception)
            {
                logger.LogWarning(exception, "Erro de operação ao finalizar atendimento {AtendimentoId}: {Message}", id, exception.Message);
                TempData["ErrorMessage"] = exception.Message;
                return RedirectToAction(nameof(Finalizar), new { id });
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao finalizar o atendimento {AtendimentoId}.", id);
                TempData["ErrorMessage"] = ObterMensagemDePersistencia(exception, "finalizar o atendimento");
                return RedirectToAction(nameof(Finalizar), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancelar(int id)
        {
            try
            {
                atendimentoService.Cancelar(id);
                TempData["SuccessMessage"] = "Atendimento cancelado com sucesso.";
            }
            catch (InvalidOperationException exception)
            {
                TempData["ErrorMessage"] = exception.Message;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao cancelar o atendimento {AtendimentoId}.", id);
                TempData["ErrorMessage"] = ObterMensagemDePersistencia(exception, "cancelar o atendimento");
            }

            return RedirectToAction(nameof(Index));
        }

        private IActionResult RecarregarDetails(int id, AtendimentoViewModel model)
        {
            var atendimento = atendimentoService.Get(id);

            if (atendimento is null)
                return RedirectToAction(nameof(Index));

            var dados = ToViewModel(atendimento);

            model.Id = dados.Id;
            model.Mesa = dados.Mesa;
            model.DataHoraInicio = dados.DataHoraInicio;
            model.DataHoraFim = dados.DataHoraFim;
            model.Status = dados.Status;
            model.Total = dados.Total;
            model.TotalPago = dados.TotalPago;
            model.Pedidos = dados.Pedidos;

            CarregarListas(model);

            return View(nameof(Details), model);
        }

        private void CarregarListas(AtendimentoViewModel model)
        {
            try
            {
                ViewBag.IdGarcom = new SelectList(funcionarioService.GetAll(), nameof(FuncionarioDTO.Id), nameof(FuncionarioDTO.Nome), model.IdGarcom);
                model.Itens = itemCardapioService.GetAll()
                    .Where(item => item.Ativo == 1 && item.Disponivel == "1")
                    .OrderBy(item => item.Nome)
                    .Select(item => new AtendimentoItemViewModel
                    {
                        IdItemCardapio = item.Id,
                        Nome = item.Nome,
                        Preco = item.Preco
                    })
                    .ToList();
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao carregar garçons e itens do atendimento {AtendimentoId}.", model.Id);
                ViewBag.IdGarcom = new SelectList(Array.Empty<FuncionarioDTO>());
                model.Itens = new List<AtendimentoItemViewModel>();
                ModelState.AddModelError(string.Empty, "Não foi possível carregar garçons e itens do cardápio. Verifique a conexão com o banco e tente novamente.");
            }
        }

        private ActionResult TratarErroDeLeitura(Exception exception, string operacao)
        {
            logger.LogError(exception, "Erro ao {Operacao}.", operacao);
            TempData["ErrorMessage"] = "Não foi possível concluir a consulta. Verifique a conexão com o banco de dados e tente novamente.";
            return RedirectToAction(nameof(Index));
        }

        private static string ObterMensagemDePersistencia(Exception exception, string operacao)
        {
            var causa = exception.GetBaseException();
            if (causa is MySql.Data.MySqlClient.MySqlException mySqlException)
            {
                return mySqlException.Number switch
                {
                    1451 => $"Não é possível {operacao} porque existem registros vinculados.",
                    1452 => $"Não foi possível {operacao} porque um dos dados relacionados não existe mais.",
                    _ => "Não foi possível acessar o banco de dados. Verifique se o MySQL está ativo e tente novamente."
                };
            }

            if (exception is DbUpdateException)
            {
                return $"Não foi possível {operacao}. Verifique os dados e tente novamente.";
            }

            return $"Ocorreu um erro inesperado ao {operacao}. Tente novamente mais tarde.";
        }

        private static AtendimentoViewModel ToViewModel(Atendimento atendimento)
        {
            // Calcula o total a partir dos pedidos
            var pedidosViewModels = atendimento.Pedidos.Select(pedido =>
            {
                var itens = pedido.Pedidoitemcardapios.Select(item => new AtendimentoItemViewModel
                {
                    IdItemCardapio = item.IdItemCardapio,
                    Nome = item.IdItemCardapioNavigation?.Nome ?? $"Item {item.IdItemCardapio}",
                    Preco = item.IdItemCardapioNavigation?.Preco,
                    Quantidade = item.Quantidade
                }).ToList();

                return new AtendimentoPedidoViewModel
                {
                    Id = (int)pedido.Id,
                    DataHoraSolicitacao = pedido.DataHoraSolicitacao,
                    Status = pedido.Status,
                    NomeGarcom = pedido.IdGarcomNavigation?.Nome ?? $"Garçom {pedido.IdGarcom}",
                    Total = itens.Sum(i => (i.Preco ?? 0) * i.Quantidade),
                    Itens = itens
                };
            }).ToList();

            var totalConta = pedidosViewModels.Sum(p => p.Total);

            return new AtendimentoViewModel
            {
                Id = (int)atendimento.Id,
                Mesa = atendimento.IdMesaNavigation?.Identificacao ?? $"Mesa {atendimento.IdMesa}",
                DataHoraInicio = atendimento.DataHoraInicio,
                DataHoraFim = atendimento.DataHoraFim,
                Status = atendimento.Status,
                Total = totalConta + atendimento.TotalServico - atendimento.TotalDesconto,
                TotalPago = atendimento.Pagamentos?.Sum(p => p.Valor) ?? 0m,
                Pedidos = pedidosViewModels
            };
        }
    }
}