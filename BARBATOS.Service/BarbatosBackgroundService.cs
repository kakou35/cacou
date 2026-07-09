using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using BARBATOS.Core.Events;
using BARBATOS.Core.Automation;

namespace BARBATOS.Service
{
    public class BarbatosBackgroundService : BackgroundService
    {
        private readonly ILogger<BarbatosBackgroundService> _logger;
        private readonly AutomationEngine _automationEngine;

        public BarbatosBackgroundService(ILogger<BarbatosBackgroundService> logger)
        {
            _logger = logger;
            _automationEngine = new AutomationEngine();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BARBATOS Background Service démarre.");

            // Démarrer l'écoute d'automation
            _automationEngine.Start();

            // S'abonner aux événements du Core pour journalisation
            EventBus.Instance.Subscribe("ActionExecuted", payload =>
            {
                _logger.LogInformation($"[Event Log] Action exécutée avec succès : {payload}");
            });

            EventBus.Instance.Subscribe("SystemNotification", payload =>
            {
                _logger.LogWarning($"[Notification] {payload}");
            });

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("BARBATOS Service en cours d'exécution, écoute vocale active 24/7...");

                // Simuler de temps en temps un événement de fin d'impression pour le moteur d'automation
                await Task.Delay(15000, stoppingToken);
                _logger.LogInformation("[Simulation] Déclenchement de l'événement de fin d'impression 'PrintFinished'.");
                await EventBus.Instance.PublishAsync("PrintFinished", "Ender3");
            }

            _logger.LogInformation("BARBATOS Background Service s'arrête.");
        }
    }
}
