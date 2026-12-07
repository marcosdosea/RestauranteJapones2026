using Core;
using Microsoft.EntityFrameworkCore;
using Service;
using Xunit;

namespace Service.Tests;

public class AtendimentoServiceTests
{
    [Fact]
    public void Iniciar_deve_criar_atendimento_iniciado_para_mesa_livre()
    {
        using var context = CriarContexto();
        context.Mesas.Add(new Mesa { Id = 1, Identificacao = "A1", IdRestaurante = 1 });
        context.SaveChanges();

        var atendimento = new AtendimentoService(context).Iniciar(1);

        Assert.Equal("I", atendimento.Status);
        Assert.Equal(1, atendimento.IdMesa);
        Assert.Single(context.Atendimentos);
    }

    [Fact]
    public void Iniciar_deve_rejeitar_mesa_com_atendimento_ativo()
    {
        using var context = CriarContexto();
        context.Mesas.Add(new Mesa { Id = 1, Identificacao = "A1", IdRestaurante = 1 });
        context.Atendimentos.Add(new Atendimento { IdMesa = 1, Status = "I", DataHoraInicio = DateTime.Now });
        context.SaveChanges();

        var exception = Assert.Throws<InvalidOperationException>(() => new AtendimentoService(context).Iniciar(1));

        Assert.Equal("A mesa já possui um atendimento iniciado.", exception.Message);
    }

    [Fact]
    public void AdicionarPedido_deve_agrupar_itens_repetidos_no_mesmo_pedido()
    {
        using var context = CriarContexto();
        context.Mesas.Add(new Mesa { Id = 1, Identificacao = "A1", IdRestaurante = 1 });
        context.Funcionarios.Add(new Funcionario { Id = 1, Nome = "João", Cpf = "123", IdRestaurante = 1, IdTipoFuncionario = 1 });
        context.Itemcardapios.Add(new Itemcardapio { Id = 1, Nome = "Sushi", Preco = 20, Ativo = 1, Disponivel = "1", IdRestaurante = 1, IdGrupoCardapio = 1 });
        var atendimento = new Atendimento { IdMesa = 1, Status = "I", DataHoraInicio = DateTime.Now };
        context.Atendimentos.Add(atendimento);
        context.SaveChanges();

        var pedidoId = new AtendimentoService(context).AdicionarPedido((int)atendimento.Id, 1, new[]
        {
            new Pedidoitemcardapio { IdItemCardapio = 1, Quantidade = 1 },
            new Pedidoitemcardapio { IdItemCardapio = 1, Quantidade = 2 }
        });

        var pedido = context.Pedidos.Include(item => item.Pedidoitemcardapios).Single(item => item.Id == (uint)pedidoId);
        Assert.Single(pedido.Pedidoitemcardapios);
        Assert.Equal(3, pedido.Pedidoitemcardapios.Single().Quantidade);
    }

    private static RestauranteContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<RestauranteContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new RestauranteContext(options);
    }
}
