using Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RestauranteWeb.Controllers;
using RestauranteWeb.Models;
using Service;
using Xunit;

namespace Service.Tests;

public class CrudControllerTests
{
    [Fact]
    public void FormaPagamentoController_deve_criar_editar_e_excluir()
    {
        using var context = CriarContexto();
        var controller = new FormaPagamentoController(new FormaPagamentoService(context));

        var createResult = controller.Create(new FormaPagamentoViewModel { Id = 1, Nome = "Dinheiro" });

        Assert.IsType<RedirectToActionResult>(createResult);
        Assert.Equal("Dinheiro", context.Formapagamentos.AsNoTracking().Single().Nome);
        context.ChangeTracker.Clear();

        var editPage = Assert.IsType<ViewResult>(controller.Edit(1));
        var editModel = Assert.IsType<FormaPagamentoViewModel>(editPage.Model);
        Assert.Equal(1u, editModel.Id);
        context.ChangeTracker.Clear();
        editModel.Nome = "Cartão";
        var editResult = controller.Edit(1, editModel);

        Assert.IsType<RedirectToActionResult>(editResult);
        Assert.Equal("Cartão", context.Formapagamentos.AsNoTracking().Single().Nome);
        context.ChangeTracker.Clear();

        var deletePage = Assert.IsType<ViewResult>(controller.Delete(1));
        var deleteModel = Assert.IsType<FormaPagamentoViewModel>(deletePage.Model);
        Assert.Equal(1u, deleteModel.Id);
        var deleteResult = controller.Delete(deleteModel);

        Assert.IsType<RedirectToActionResult>(deleteResult);
        Assert.Empty(context.Formapagamentos);
    }

    [Fact]
    public void FormaPagamentoController_deve_reexibir_formulario_quando_criacao_for_invalida()
    {
        using var context = CriarContexto();
        var controller = new FormaPagamentoController(new FormaPagamentoService(context));
        controller.ModelState.AddModelError(nameof(FormaPagamentoViewModel.Nome), "Nome inválido");

        var result = controller.Create(new FormaPagamentoViewModel { Id = 1, Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Empty(context.Formapagamentos);
    }

    [Fact]
    public void FormaPagamentoController_deve_reexibir_formulario_quando_edicao_for_invalida()
    {
        using var context = CriarContexto();
        context.Formapagamentos.Add(new Formapagamento { Id = 1, Nome = "Dinheiro" });
        context.SaveChanges();
        var controller = new FormaPagamentoController(new FormaPagamentoService(context));
        controller.ModelState.AddModelError(nameof(FormaPagamentoViewModel.Nome), "Nome inválido");

        var result = controller.Edit(1, new FormaPagamentoViewModel { Id = 1, Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Dinheiro", context.Formapagamentos.AsNoTracking().Single().Nome);
    }

    [Fact]
    public void GrupoCardapioController_deve_criar_e_editar()
    {
        using var context = CriarContexto();
        var controller = new GrupoCardapioController(new GrupoCardapioService(context));

        var createResult = controller.Create(new GrupocardapioViewModel { Id = 1, Nome = "Bebidas" });

        Assert.IsType<RedirectToActionResult>(createResult);
        Assert.Equal("Bebidas", context.Grupocardapios.AsNoTracking().Single().Nome);
        context.ChangeTracker.Clear();

        var editResult = controller.Edit(1, new GrupocardapioViewModel { Id = 1, Nome = "Pratos" });

        Assert.IsType<RedirectToActionResult>(editResult);
        Assert.Equal("Pratos", context.Grupocardapios.AsNoTracking().Single().Nome);
    }

    [Fact]
    public void GrupoCardapioController_deve_reexibir_formulario_quando_criacao_for_invalida()
    {
        using var context = CriarContexto();
        var controller = new GrupoCardapioController(new GrupoCardapioService(context));
        controller.ModelState.AddModelError(nameof(GrupocardapioViewModel.Nome), "Nome inválido");

        var result = controller.Create(new GrupocardapioViewModel { Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Empty(context.Grupocardapios);
    }

    [Fact]
    public void GrupoCardapioController_deve_reexibir_formulario_quando_edicao_for_invalida()
    {
        using var context = CriarContexto();
        context.Grupocardapios.Add(new Grupocardapio { Id = 1, Nome = "Bebidas" });
        context.SaveChanges();
        var controller = new GrupoCardapioController(new GrupoCardapioService(context));
        controller.ModelState.AddModelError(nameof(GrupocardapioViewModel.Nome), "Nome inválido");

        var result = controller.Edit(1, new GrupocardapioViewModel { Id = 1, Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Bebidas", context.Grupocardapios.Single().Nome);
    }

    [Fact]
    public void TipoRestauranteController_deve_criar_e_editar()
    {
        using var context = CriarContexto();
        var controller = new TipoRestauranteController(new TipoRestauranteService(context));

        var createResult = controller.Create(new TipoRestauranteViewModel { Id = 1, Nome = "Tradicional" });

        Assert.IsType<RedirectToActionResult>(createResult);
        Assert.Equal("Tradicional", context.Tiporestaurantes.AsNoTracking().Single().Nome);
        context.ChangeTracker.Clear();

        var editResult = controller.Edit(1, new TipoRestauranteViewModel { Id = 1, Nome = "Fast food" });

        Assert.IsType<RedirectToActionResult>(editResult);
        Assert.Equal("Fast food", context.Tiporestaurantes.AsNoTracking().Single().Nome);
    }

    [Fact]
    public void FuncionarioController_deve_impedir_exclusao_de_funcionario_vinculado_a_pedido()
    {
        using var context = CriarContexto();
        context.Tiporestaurantes.Add(new Tiporestaurante { Id = 1, Nome = "Tradicional" });
        context.Tipofuncionarios.Add(new Tipofuncionario { Id = 1, Nome = "Garçom" });
        context.Restaurantes.Add(new Restaurante
        {
            Id = 1,
            IdTipoRestaurante = 1,
            Nome = "Sakura",
            Cnpj = "12345678000199"
        });
        context.Funcionarios.Add(new Funcionario
        {
            Id = 1,
            Nome = "João",
            Cpf = "12345678901",
            IdRestaurante = 1,
            IdTipoFuncionario = 1
        });
        context.Mesas.Add(new Mesa { Id = 1, Identificacao = "A1", IdRestaurante = 1 });
        context.Atendimentos.Add(new Atendimento
        {
            Id = 1,
            IdMesa = 1,
            Status = "I",
            DataHoraInicio = DateTime.Now
        });
        context.Pedidos.Add(new Pedido
        {
            Id = 1,
            IdAtendimento = 1,
            IdGarcom = 1,
            DataHoraSolicitacao = DateTime.Now,
            DaaHoraAtendimento = DateTime.Now,
            Status = "S"
        });
        context.SaveChanges();
        var controller = new FuncionarioController(
            new FuncionarioService(context),
            new RestauranteService(context),
            new TipoFuncionarioService(context));

        var result = controller.Delete(new FuncionarioViewModel { Id = 1 });

        Assert.IsType<ViewResult>(result);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, error =>
            error.ErrorMessage == "Não é possível excluir este funcionário porque há pedidos vinculados a ele.");
        Assert.Single(context.Funcionarios);
        Assert.Single(context.Pedidos);
    }

    [Fact]
    public void TipoRestauranteController_deve_impedir_exclusao_de_tipo_vinculado_a_restaurante()
    {
        using var context = CriarContexto();
        context.Tiporestaurantes.Add(new Tiporestaurante { Id = 1, Nome = "Tradicional" });
        context.Restaurantes.Add(new Restaurante
        {
            Id = 1,
            IdTipoRestaurante = 1,
            Nome = "Sakura",
            Cnpj = "12345678000199"
        });
        context.SaveChanges();
        var controller = new TipoRestauranteController(new TipoRestauranteService(context));

        var result = controller.Delete(new TipoRestauranteViewModel { Id = 1, Nome = "Tradicional" });

        Assert.IsType<ViewResult>(result);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors, error =>
            error.ErrorMessage == "Não é possível excluir este tipo porque há restaurantes vinculados a ele.");
        Assert.Single(context.Tiporestaurantes);
        Assert.Single(context.Restaurantes);
    }

    [Fact]
    public void TipoRestauranteController_deve_reexibir_formulario_quando_criacao_for_invalida()
    {
        using var context = CriarContexto();
        var controller = new TipoRestauranteController(new TipoRestauranteService(context));
        controller.ModelState.AddModelError(nameof(TipoRestauranteViewModel.Nome), "Nome inválido");

        var result = controller.Create(new TipoRestauranteViewModel { Id = 1, Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Empty(context.Tiporestaurantes);
    }

    [Fact]
    public void TipoRestauranteController_deve_reexibir_formulario_quando_edicao_for_invalida()
    {
        using var context = CriarContexto();
        context.Tiporestaurantes.Add(new Tiporestaurante { Id = 1, Nome = "Tradicional" });
        context.SaveChanges();
        var controller = new TipoRestauranteController(new TipoRestauranteService(context));
        controller.ModelState.AddModelError(nameof(TipoRestauranteViewModel.Nome), "Nome inválido");

        var result = controller.Edit(1, new TipoRestauranteViewModel { Id = 1, Nome = "" });

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Tradicional", context.Tiporestaurantes.Single().Nome);
    }

    [Fact]
    public void Todas_as_telas_de_exclusao_devem_remover_o_registro_selecionado()
    {
        using var context = CriarContexto();
        context.Tiporestaurantes.Add(new Tiporestaurante { Id = 1, Nome = "Tradicional" });
        context.Tipofuncionarios.Add(new Tipofuncionario { Id = 1, Nome = "Garçom" });
        context.Restaurantes.Add(new Restaurante
        {
            Id = 1,
            IdTipoRestaurante = 1,
            Nome = "Sakura",
            Cnpj = "12345678000199"
        });
        context.Funcionarios.Add(new Funcionario
        {
            Id = 1,
            Nome = "João",
            Cpf = "12345678901",
            IdRestaurante = 1,
            IdTipoFuncionario = 1
        });
        context.Formapagamentos.Add(new Formapagamento { Id = 1, Nome = "Dinheiro" });
        context.Grupocardapios.Add(new Grupocardapio { Id = 1, Nome = "Bebidas" });
        context.Mesas.Add(new Mesa { Id = 1, Identificacao = "A1", IdRestaurante = 1 });
        context.Atendimentos.Add(new Atendimento
        {
            Id = 1,
            IdMesa = 1,
            Status = "I",
            DataHoraInicio = DateTime.Now
        });
        context.Itemcardapios.Add(new Itemcardapio
        {
            Id = 1,
            Nome = "Chá",
            Preco = 5,
            Ativo = 1,
            Disponivel = "1",
            IdRestaurante = 1,
            IdGrupoCardapio = 1
        });
        context.Pedidos.Add(new Pedido
        {
            Id = 1,
            IdAtendimento = 1,
            IdGarcom = 1,
            DataHoraSolicitacao = DateTime.Now,
            DaaHoraAtendimento = DateTime.Now,
            Status = "S"
        });
        context.Pedidoitemcardapios.Add(new Pedidoitemcardapio
        {
            IdPedido = 1,
            IdItemCardapio = 1,
            Quantidade = 1
        });
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var formaPagamentoController = new FormaPagamentoController(new FormaPagamentoService(context));
        var formaPagamentoPage = Assert.IsType<ViewResult>(formaPagamentoController.Delete(1));
        var formaPagamento = Assert.IsType<FormaPagamentoViewModel>(formaPagamentoPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(formaPagamentoController.Delete(formaPagamento));
        Assert.Empty(context.Formapagamentos.AsNoTracking());
        context.ChangeTracker.Clear();

        var pedidoController = PrepararController(new PedidoController(
            new PedidoService(context),
            new FuncionarioService(context),
            NullLogger<PedidoController>.Instance));
        var pedidoPage = Assert.IsType<ViewResult>(pedidoController.Delete(1));
        var pedido = Assert.IsType<PedidoViewModel>(pedidoPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(pedidoController.Delete(pedido));
        Assert.Empty(context.Pedidos.AsNoTracking());
        Assert.Empty(context.Pedidoitemcardapios.AsNoTracking());
        context.ChangeTracker.Clear();

        var itemController = PrepararController(new ItemCardapioController(
            new ItemCardapioService(context),
            new RestauranteService(context),
            new GrupoCardapioService(context),
            NullLogger<ItemCardapioController>.Instance));
        var itemPage = Assert.IsType<ViewResult>(itemController.Delete(1));
        var item = Assert.IsType<ItemCardapioViewModel>(itemPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(itemController.Delete(item));
        Assert.Empty(context.Itemcardapios.AsNoTracking());
        context.ChangeTracker.Clear();

        var grupoController = new GrupoCardapioController(new GrupoCardapioService(context));
        var grupoPage = Assert.IsType<ViewResult>(grupoController.Delete(1));
        var grupo = Assert.IsType<GrupocardapioViewModel>(grupoPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(grupoController.Delete(grupo));
        Assert.Empty(context.Grupocardapios.AsNoTracking());
        context.ChangeTracker.Clear();

        var funcionarioController = new FuncionarioController(
            new FuncionarioService(context),
            new RestauranteService(context),
            new TipoFuncionarioService(context));
        var funcionarioPage = Assert.IsType<ViewResult>(funcionarioController.Delete(1));
        var funcionario = Assert.IsType<FuncionarioViewModel>(funcionarioPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(funcionarioController.Delete(funcionario));
        Assert.Empty(context.Funcionarios.AsNoTracking());
        context.ChangeTracker.Clear();

        context.Atendimentos.Remove(context.Atendimentos.Single());
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var mesaController = PrepararController(new MesaController(
            new Core.Service.MesaService(context),
            new RestauranteService(context),
            NullLogger<MesaController>.Instance));
        var mesaPage = Assert.IsType<ViewResult>(mesaController.Delete(1));
        var mesa = Assert.IsType<MesaViewModel>(mesaPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(mesaController.Delete(mesa));
        Assert.Empty(context.Mesas.AsNoTracking());
        context.ChangeTracker.Clear();

        var restauranteController = PrepararController(new RestauranteController(
            new RestauranteService(context),
            new TipoRestauranteService(context),
            NullLogger<RestauranteController>.Instance));
        var restaurantePage = Assert.IsType<ViewResult>(restauranteController.Delete(1));
        var restaurante = Assert.IsType<RestauranteViewModel>(restaurantePage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(restauranteController.Delete(restaurante));
        Assert.Empty(context.Restaurantes.AsNoTracking());
        context.ChangeTracker.Clear();

        var tipoFuncionarioController = new TipoFuncionarioController(new TipoFuncionarioService(context));
        var tipoFuncionarioPage = Assert.IsType<ViewResult>(tipoFuncionarioController.Delete(1));
        var tipoFuncionario = Assert.IsType<TipoFuncionarioViewModel>(tipoFuncionarioPage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(tipoFuncionarioController.Delete(tipoFuncionario));
        Assert.Empty(context.Tipofuncionarios.AsNoTracking());
        context.ChangeTracker.Clear();

        var tipoRestauranteController = new TipoRestauranteController(new TipoRestauranteService(context));
        var tipoRestaurantePage = Assert.IsType<ViewResult>(tipoRestauranteController.Delete(1));
        var tipoRestaurante = Assert.IsType<TipoRestauranteViewModel>(tipoRestaurantePage.Model);
        context.ChangeTracker.Clear();
        Assert.IsType<RedirectToActionResult>(tipoRestauranteController.Delete(tipoRestaurante));
        Assert.Empty(context.Tiporestaurantes.AsNoTracking());
    }

    private static TController PrepararController<TController>(TController controller)
        where TController : Controller
    {
        controller.TempData = new TempDataDictionary(new DefaultHttpContext(), new InMemoryTempDataProvider());
        return controller;
    }

    private sealed class InMemoryTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }

    private static RestauranteContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<RestauranteContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new RestauranteContext(options);
    }
}
