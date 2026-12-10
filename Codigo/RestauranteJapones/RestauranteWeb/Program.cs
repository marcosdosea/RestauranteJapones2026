using Core;
using Core.Service;
using Microsoft.EntityFrameworkCore;
using Service;

namespace RestauranteWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            
            builder.Services.AddDbContext<RestauranteContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("RestauranteConnection") ?? throw new InvalidOperationException("Conexão com o banco de dados não foi possível. Favor entrar em contato com o Administrador.")));

            builder.Services.AddTransient<ITipoRestauranteService, TipoRestauranteService>();
            builder.Services.AddTransient<IRestauranteService, RestauranteService>();
            builder.Services.AddTransient<IFormaPagamentoService, FormaPagamentoService>();
            builder.Services.AddTransient<IGrupoCardapioService, GrupoCardapioService>();
            builder.Services.AddTransient<IItemCardapioService, ItemCardapioService>();
            builder.Services.AddTransient<ITipoFuncionario, TipoFuncionarioService>();
            builder.Services.AddTransient<IFuncionarioService, FuncionarioService>();
            builder.Services.AddTransient<IMesaService, MesaService>();
            builder.Services.AddTransient<IPedidoService, PedidoService>();
            builder.Services.AddTransient<IAtendimentoService, AtendimentoService>();
            builder.Services.AddTransient<IPagamentoService, PagamentoService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
