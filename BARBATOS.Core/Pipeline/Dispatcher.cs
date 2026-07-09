using System;
using System.Threading.Tasks;
using BARBATOS.Core.Security;
using BARBATOS.Core.Events;

namespace BARBATOS.Core.Pipeline
{
    /// <summary>
    /// Dispatcher.cs : exécution avec respect strict du SAFE MODE.
    /// </summary>
    public class Dispatcher
    {
        private readonly SecurityManager _securityManager;

        public Dispatcher(SecurityManager securityManager)
        {
            _securityManager = securityManager;
        }

        public async Task<bool> ExecutePlanAsync(ExecutionPlan plan)
        {
            Console.WriteLine($"[Dispatcher] Début d'exécution du plan : {plan.Id}");

            foreach (var step in plan.Steps)
            {
                // Validation de sécurité obligatoire avant toute exécution d'étape
                bool allowed = _securityManager.ValidateAction(step.ActionType, step.RiskLevel);

                if (!allowed)
                {
                    string alertMsg = $"[Dispatcher] Action '{step.ActionType}' REJETÉE par le Security Manager (SAFE MODE actif ou permissions insuffisantes).";
                    Console.WriteLine(alertMsg);
                    await EventBus.Instance.PublishAsync("SystemError", alertMsg);
                    return false;
                }

                // Simulation en Safe Mode pour les niveaux d'écriture / modifications
                if (_securityManager.IsSafeMode && step.RiskLevel >= SecurityLevel.Level2_Write)
                {
                    Console.WriteLine($"[Dispatcher - SAFE MODE] SIMULATION de l'action : {step.ActionType}");
                    await EventBus.Instance.PublishAsync("VoiceStateChanged", "Thinking");
                }
                else
                {
                    // Exécution réelle simulée pour la démo
                    Console.WriteLine($"[Dispatcher - EXECUTE MODE] EXÉCUTION RÉELLE de l'action : {step.ActionType}");
                    await EventBus.Instance.PublishAsync("VoiceStateChanged", "Speaking");
                }

                // Publier le succès de l'action
                await EventBus.Instance.PublishAsync("ActionExecuted", step.ActionType);
            }

            Console.WriteLine($"[Dispatcher] Fin d'exécution du plan : {plan.Id} avec succès.");
            return true;
        }
    }
}
