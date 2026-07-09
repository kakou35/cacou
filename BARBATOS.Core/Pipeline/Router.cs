using System;
using System.Collections.Generic;

namespace BARBATOS.Core.Pipeline
{
    /// <summary>
    /// Représente l'intention identifiée par le routeur.
    /// </summary>
    public class UserIntention
    {
        public string IntentName { get; set; } = "Unknown";
        public double Score { get; set; } = 0.0;
        public string RawText { get; set; } = string.Empty;
        public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// Router.cs : analyse l'intention de l'utilisateur et calcule un score.
    /// </summary>
    public class Router
    {
        public UserIntention Route(string userCommand)
        {
            Console.WriteLine($"[Router] Analyse de la commande : \"{userCommand}\"");
            var intention = new UserIntention { RawText = userCommand };

            string lower = userCommand.ToLower();

            if (lower.Contains("imprime") || lower.Contains("printer") || lower.Contains("gcode") || lower.Contains("impression"))
            {
                intention.IntentName = "Workshop.Print";
                intention.Score = 0.95;
                intention.Parameters["action"] = "start_print";
                if (lower.Contains("ender")) intention.Parameters["printer"] = "Ender3";
                else if (lower.Contains("flsun")) intention.Parameters["printer"] = "FlsunT1";
            }
            else if (lower.Contains("caméra") || lower.Contains("camera") || lower.Contains("photo") || lower.Contains("flux"))
            {
                intention.IntentName = "Workshop.CameraStream";
                intention.Score = 0.90;
                intention.Parameters["camera_id"] = "MC510";
            }
            else if (lower.Contains("sécurité") || lower.Contains("safe mode") || lower.Contains("sécurise"))
            {
                intention.IntentName = "System.SecurityToggle";
                intention.Score = 0.85;
            }
            else if (lower.Contains("parle") || lower.Contains("dis") || lower.Contains("voix") || lower.Contains("tts"))
            {
                intention.IntentName = "Voice.Speak";
                intention.Score = 0.80;
                intention.Parameters["text_to_speak"] = userCommand;
            }
            else
            {
                intention.IntentName = "System.GeneralQuery";
                intention.Score = 0.50;
            }

            Console.WriteLine($"[Router] Intention identifiée : '{intention.IntentName}' avec un score de {intention.Score}.");
            return intention;
        }
    }
}
