using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BARBATOS.Core.Events;

namespace BARBATOS.Core.Automation
{
    public class AutomationRule
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string TriggerEvent { get; set; } = string.Empty;
        public Func<object, bool> Condition { get; set; } = _ => true;
        public Func<object, Task> Action { get; set; } = _ => Task.CompletedTask;
    }

    /// <summary>
    /// AutomationEngine.cs : Moteur d'automatisation réagissant aux triggers et conditions.
    /// </summary>
    public class AutomationEngine
    {
        private readonly List<AutomationRule> _rules = new List<AutomationRule>();

        public AutomationEngine()
        {
            LoadPreCodedRules();
        }

        private void LoadPreCodedRules()
        {
            // Règle d'atelier pré-codée exemple : "Fin impression → photo/vision → notif"
            _rules.Add(new AutomationRule
            {
                Id = "Rule_PrintFinished_Notify",
                Name = "Fin impression → Capture photo & Diagnostic Vision",
                TriggerEvent = "PrintFinished",
                Condition = data => data != null,
                Action = async data =>
                {
                    Console.WriteLine("[AutomationEngine] Déclenchement de la règle: Fin impression détectée.");

                    // Simuler la capture photo et le diagnostic vision
                    Console.WriteLine("[AutomationEngine] Action: Capture d'une image de la caméra de l'atelier...");

                    // Notifier
                    string notification = $"[Notification BARBATOS] L'impression est terminée avec succès ! Aucune anomalie détectée.";
                    Console.WriteLine($"[AutomationEngine] Notif: {notification}");

                    await EventBus.Instance.PublishAsync("SystemNotification", notification);
                }
            });
        }

        /// <summary>
        /// Démarre l'écoute des règles d'automatisation sur le bus d'événements.
        /// </summary>
        public void Start()
        {
            Console.WriteLine("[AutomationEngine] Initialisation et démarrage du moteur d'automatisation...");
            foreach (var rule in _rules)
            {
                EventBus.Instance.Subscribe(rule.TriggerEvent, async data =>
                {
                    try
                    {
                        if (rule.Condition(data))
                        {
                            await rule.Action(data);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[AutomationEngine] Erreur lors de l'exécution de la règle '{rule.Name}': {ex.Message}");
                    }
                });
            }
        }
    }
}
