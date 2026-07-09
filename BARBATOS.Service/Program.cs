using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BARBATOS.Service.Services;

namespace BARBATOS.Service
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Ajouter les services gRPC
            builder.Services.AddGrpc();

            // Ajouter le service de fond Worker pour l'écoute 24/7 et automatisations
            builder.Services.AddHostedService<BarbatosBackgroundService>();

            var app = builder.Build();

            // Configurer le pipeline HTTP de l'application avec les classes divisées par contrat
            app.MapGrpcService<BarbatosCommandServiceImpl>();
            app.MapGrpcService<BarbatosEventServiceImpl>();
            app.MapGrpcService<BarbatosVoiceControlServiceImpl>();
            app.MapGrpcService<BarbatosWorkshopServiceImpl>();

            app.MapGet("/", () => "La communication avec le service gRPC BARBATOS doit se faire via un client gRPC.");

            app.Run();
        }
    }
}
