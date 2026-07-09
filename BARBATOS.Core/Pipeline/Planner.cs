using System;
using System.Collections.Generic;
using BARBATOS.Core.Security;

namespace BARBATOS.Core.Pipeline
{
    /// <summary>
    /// Représente une étape unitaire d'un plan d'exécution.
    /// </summary>
    public class ExecutionStep
    {
        public int Order { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public Dictionary<string, string> Params { get; set; } = new Dictionary<string, string>();
        public SecurityLevel RiskLevel { get; set; } = SecurityLevel.Level0_Public;
    }

    /// <summary>
    /// Représente un plan d'exécution complet construit par le Planner.
    /// </summary>
    public class ExecutionPlan
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public List<ExecutionStep> Steps { get; set; } = new List<ExecutionStep>();
        public bool IsValid { get; set; } = true;
    }

    /// <summary>
    /// Planner.cs : construction de plans d'exécution complexes à partir de l'intention identifiée.
    /// </summary>
    public class Planner
    {
        public ExecutionPlan BuildPlan(UserIntention intention)
        {
            Console.WriteLine($"[Planner] Construction du plan pour l'intention : '{intention.IntentName}'");
            var plan = new ExecutionPlan();

            switch (intention.IntentName)
            {
                case "Workshop.Print":
                    // Plan séquentiel : 1) Préchauffer 2) Charger fichier 3) Lancer impression
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 1,
                        ActionType = "Workshop.Preheat",
                        RiskLevel = SecurityLevel.Level2_Write,
                        Params = new Dictionary<string, string> { { "printer", intention.Parameters.GetValueOrDefault("printer", "Ender3") } }
                    });
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 2,
                        ActionType = "Workshop.StartPrint",
                        RiskLevel = SecurityLevel.Level3_Critical,
                        Params = new Dictionary<string, string> { { "printer", intention.Parameters.GetValueOrDefault("printer", "Ender3") } }
                    });
                    break;

                case "Workshop.CameraStream":
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 1,
                        ActionType = "Workshop.CaptureFrame",
                        RiskLevel = SecurityLevel.Level1_Read,
                        Params = new Dictionary<string, string> { { "camera_id", "MC510" } }
                    });
                    break;

                case "System.SecurityToggle":
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 1,
                        ActionType = "System.ToggleSafeMode",
                        RiskLevel = SecurityLevel.Level4_UAC
                    });
                    break;

                case "Voice.Speak":
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 1,
                        ActionType = "Voice.Speak",
                        RiskLevel = SecurityLevel.Level0_Public,
                        Params = new Dictionary<string, string> { { "text", intention.RawText } }
                    });
                    break;

                default:
                    plan.Steps.Add(new ExecutionStep
                    {
                        Order = 1,
                        ActionType = "System.FallbackQuery",
                        RiskLevel = SecurityLevel.Level0_Public,
                        Params = new Dictionary<string, string> { { "query", intention.RawText } }
                    });
                    break;
            }

            Console.WriteLine($"[Planner] Plan généré avec {plan.Steps.Count} étape(s).");
            return plan;
        }
    }
}
