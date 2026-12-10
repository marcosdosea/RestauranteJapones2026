using Core;
using Core.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers
{
    public class PagamentoController : Controller
    {
        private readonly IAtendimentoService atendimentoService;
        private readonly IPagamentoService pagamentoService;
        private readonly IFormaPagamentoService formaPagamentoService;
        private readonly ILogger<PagamentoController> logger;

        public PagamentoController(
            IAtendimentoService atendimentoService,
            IPagamentoService pagamentoService,
            IFormaPagamentoService formaPagamentoService,
            ILogger<PagamentoController> logger)
        {
            this.atendimentoService = atendimentoService;
            this.pagamentoService = pagamentoService;
            this.formaPagamentoService = formaPagamentoService;
            this.logger = logger;
        }

        // GET: Pagamento/Create?idAtendimento=5
        [HttpGet]
        public IActionResult Create(int idAtendimento)
        {
            var atendimento = BuscarAtendimentoIniciado(idAtendimento);
            if (atendimento is null)
                return RedirectToAction("Index", "Atendimento");

            var viewModel = new PagamentoViewModel { IdAtendimento = atendimento.Id };
            CarregarDados(viewModel, atendimento);

            if (viewModel.SaldoRestante <= 0)
            {
                TempData["ErrorMessage"] = "Este atendimento não possui saldo pendente.";
                return RedirectToAction("Details", "Atendimento", new { id = atendimento.Id });
            }

            viewModel.Valor = viewModel.SaldoRestante;
            return View(viewModel);
        }

        // POST: Pagamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PagamentoViewModel viewModel)
        {
            var atendimento = BuscarAtendimentoIniciado((int)viewModel.IdAtendimento);
            if (atendimento is null)
                return RedirectToAction("Index", "Atendimento");

            if (ModelState.IsValid)
            {
                try
                {
                    pagamentoService.Create(PagamentoMapper.ToEntity(viewModel));
                    TempData["SuccessMessage"] = "Pagamento registrado com sucesso.";
                    return RedirectToAction("Details", "Atendimento", new { id = viewModel.IdAtendimento });
                }
                catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro ao registrar pagamento no atendimento {AtendimentoId}.", viewModel.IdAtendimento);
                    ModelState.AddModelError(string.Empty, "Não foi possível registrar o pagamento. Tente novamente.");
                }
            }

            CarregarDados(viewModel, atendimento);
            return View(viewModel);
        }

        private Atendimento? BuscarAtendimentoIniciado(int idAtendimento)
        {
            var atendimento = atendimentoService.Get(idAtendimento);
            if (atendimento is null || atendimento.Status != "I")
            {
                TempData["ErrorMessage"] = "O atendimento não foi encontrado ou não está iniciado.";
                return null;
            }

            return atendimento;
        }

        private void CarregarDados(PagamentoViewModel viewModel, Atendimento atendimento)
        {
            viewModel.IdentificacaoMesa = atendimento.IdMesaNavigation?.Identificacao ?? $"Mesa {atendimento.IdMesa}";
            viewModel.TotalConta = atendimento.Pedidos
                .SelectMany(p => p.Pedidoitemcardapios)
                .Sum(i => i.Quantidade * (i.IdItemCardapioNavigation?.Preco ?? 0));
            viewModel.TotalServico = atendimento.TotalServico;
            viewModel.TotalDesconto = atendimento.TotalDesconto;
            viewModel.TotalPago = pagamentoService.GetTotalPago(atendimento.Id);
            viewModel.FormasPagamento = formaPagamentoService.GetAll()
                .Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Nome })
                .ToList();
        }
    }
}