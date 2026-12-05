using Core;
using Core.DTO;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers
{
    public class PedidoController : Controller
    {
        private readonly IPedidoService pedidoService;
        private readonly IFuncionarioService funcionarioService;
        private readonly ILogger<PedidoController> logger;

        public PedidoController(
            IPedidoService pedidoService,
            IFuncionarioService funcionarioService,
            ILogger<PedidoController> logger)
        {
            this.pedidoService = pedidoService;
            this.funcionarioService = funcionarioService;
            this.logger = logger;
        }

        public ActionResult Index()
        {
            try
            {
                return View(PedidoMapper.ToViewModel(pedidoService.GetAll()));
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao listar os pedidos.");
                TempData["ErrorMessage"] = "Não foi possível consultar os pedidos. Verifique a conexão com o banco de dados e tente novamente.";
                return View(new List<PedidoViewModel>());
            }
        }

        public ActionResult Details(int id)
        {
            try
            {
                var pedido = pedidoService.Get(id);
                if (pedido is null)
                {
                    TempData["ErrorMessage"] = "O pedido solicitado não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(PedidoMapper.ToViewModel(pedido));
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, nameof(Details));
            }
        }

        public ActionResult Create()
        {
            CarregarListas();
            var agora = DateTime.Now;
            return View(new PedidoViewModel
            {
                DataHoraSolicitacao = agora,
                DaaHoraAtendimento = agora,
                Status = "S"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PedidoViewModel pedidoViewModel)
        {
            if (!ModelState.IsValid || !AtendimentoAceitaPedido(pedidoViewModel))
            {
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }

            try
            {
                pedidoService.Create(PedidoMapper.ToEntity(pedidoViewModel));
                TempData["SuccessMessage"] = "Pedido cadastrado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(nameof(PedidoViewModel.IdAtendimento), exception.Message);
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }
            catch (Exception exception)
            {
                AdicionarErroDePersistencia(exception, "cadastrar", pedidoViewModel);
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var pedido = pedidoService.Get(id);
                if (pedido is null)
                {
                    TempData["ErrorMessage"] = "O pedido que você deseja editar não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                CarregarListas(pedido.IdAtendimento, pedido.IdGarcom);
                return View(PedidoMapper.ToViewModel(pedido));
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, nameof(Edit));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, PedidoViewModel pedidoViewModel)
        {
            if (!ModelState.IsValid || !AtendimentoAceitaPedido(pedidoViewModel))
            {
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }

            try
            {
                var pedido = PedidoMapper.ToEntity(pedidoViewModel);
                pedido.Id = (uint)id;
                pedidoService.Update(pedido);
                TempData["SuccessMessage"] = "Pedido alterado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(nameof(PedidoViewModel.IdAtendimento), exception.Message);
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }
            catch (Exception exception)
            {
                AdicionarErroDePersistencia(exception, "alterar", pedidoViewModel);
                CarregarListas(pedidoViewModel.IdAtendimento, pedidoViewModel.IdGarcom);
                return View(pedidoViewModel);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var pedido = pedidoService.Get(id);
                if (pedido is null)
                {
                    TempData["ErrorMessage"] = "O pedido que você deseja excluir não foi encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(PedidoMapper.ToViewModel(pedido));
            }
            catch (Exception exception)
            {
                return TratarErroDeLeitura(exception, nameof(Delete));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(PedidoViewModel pedidoViewModel)
        {
            try
            {
                pedidoService.Delete(pedidoViewModel.Id);
                TempData["SuccessMessage"] = "Pedido excluído com sucesso.";
            }
            catch (Exception exception)
            {
                AdicionarErroDePersistencia(exception, "excluir", pedidoViewModel);
                return View(pedidoViewModel);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AtendimentoAceitaPedido(PedidoViewModel pedidoViewModel)
        {
            if (pedidoService.AtendimentoPodeReceberPedidos((int)pedidoViewModel.IdAtendimento))
            {
                return true;
            }

            ModelState.AddModelError(
                nameof(PedidoViewModel.IdAtendimento),
                "O pedido só pode ser cadastrado para um atendimento iniciado.");
            return false;
        }

        private void CarregarListas(uint? atendimentoSelecionado = null, uint? garcomSelecionado = null)
        {
            try
            {
                var idAtual = atendimentoSelecionado is > 0 ? (int?)atendimentoSelecionado.Value : null;
                var atendimentos = pedidoService.GetAtendimentosDisponiveis(idAtual)
                    .Select(atendimento => new
                    {
                        atendimento.Id,
                        Descricao = DescreverAtendimento(atendimento)
                    });

                ViewBag.IdAtendimento = new SelectList(atendimentos, "Id", "Descricao", atendimentoSelecionado);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao carregar os atendimentos.");
                ViewBag.IdAtendimento = new SelectList(Array.Empty<Atendimento>());
                ModelState.AddModelError(string.Empty, "Não foi possível carregar os atendimentos iniciados. Tente novamente mais tarde.");
            }

            try
            {
                ViewBag.IdGarcom = new SelectList(
                    funcionarioService.GetAll(),
                    nameof(FuncionarioDTO.Id),
                    nameof(FuncionarioDTO.Nome),
                    garcomSelecionado);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Erro ao carregar os garçons.");
                ViewBag.IdGarcom = new SelectList(Array.Empty<FuncionarioDTO>());
                ModelState.AddModelError(string.Empty, "Não foi possível carregar os garçons. Tente novamente mais tarde.");
            }
        }

        private static string DescreverAtendimento(Atendimento atendimento)
        {
            var mesa = atendimento.IdMesaNavigation?.Identificacao;
            var mesaTexto = string.IsNullOrWhiteSpace(mesa)
                ? $"Mesa {atendimento.IdMesa}"
                : $"Mesa {mesa}";

            return $"{mesaTexto} - início {atendimento.DataHoraInicio:dd/MM/yyyy HH:mm}";
        }

        private ActionResult TratarErroDeLeitura(Exception exception, string actionName)
        {
            logger.LogError(exception, "Erro ao executar a operação {ActionName} de pedido.", actionName);
            TempData["ErrorMessage"] = "Não foi possível consultar os pedidos. Verifique a conexão com o banco de dados e tente novamente.";
            return RedirectToAction(nameof(Index));
        }

        private void AdicionarErroDePersistencia(Exception exception, string operacao, PedidoViewModel pedidoViewModel)
        {
            logger.LogError(exception, "Erro ao {Operacao} o pedido {PedidoId}.", operacao, pedidoViewModel.Id);
            ModelState.AddModelError(string.Empty, ObterMensagemDePersistencia(exception, operacao));
        }

        private static string ObterMensagemDePersistencia(Exception exception, string operacao)
        {
            var causa = exception.GetBaseException();
            if (causa is MySql.Data.MySqlClient.MySqlException mySqlException)
            {
                return mySqlException.Number switch
                {
                    1451 => "Não é possível excluir este pedido porque existem itens vinculados a ele.",
                    1452 => "O atendimento ou o garçom selecionado não existe mais.",
                    _ => "Não foi possível acessar o banco de dados. Verifique se o MySQL está ativo e tente novamente."
                };
            }

            if (exception is DbUpdateException)
            {
                return operacao == "excluir"
                    ? "Não foi possível excluir este pedido porque existem itens vinculados a ele."
                    : $"Não foi possível {operacao} o pedido. Verifique os dados informados e tente novamente.";
            }

            return $"Ocorreu um erro inesperado ao {operacao} o pedido. Tente novamente mais tarde.";
        }
    }
}
