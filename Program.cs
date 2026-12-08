using System.Globalization;
using Microsoft.AspNetCore.Localization;
using RimacAutomobill.Services;

namespace RimacAutomobill_V1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(opcoes =>
            {
                opcoes.IdleTimeout = TimeSpan.FromHours(2);
                opcoes.Cookie.HttpOnly = true;
                opcoes.Cookie.IsEssential = true;
            });

            builder.Services.AddSingleton(new RepositorioDados(Directory.GetCurrentDirectory()));
            builder.Services.AddSingleton<IGatewayPagamento, GatewayPagamentoSimulado>();
            builder.Services.AddScoped<AluguelService>();
            builder.Services.AddScoped<AdministracaoService>();

            var app = builder.Build();

            // Campos <input type="number"> enviam decimais com ponto; a cultura fixa evita ler 3500.50 como 350050.
            var cultura = new CultureInfo("en-US");
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture(cultura),
                SupportedCultures = new List<CultureInfo> { cultura },
                SupportedUICultures = new List<CultureInfo> { cultura }
            });

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
