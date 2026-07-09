using System;
using System.IO;
using System.Threading.Tasks;

namespace BARBATOS.Core.Workshop
{
    /// <summary>
    /// Client REST de simulation pour l'API OctoPrint.
    /// </summary>
    public class OctoPrintClient
    {
        private readonly string _endpoint;
        private readonly string _apiKey;

        public OctoPrintClient(string endpoint, string apiKey)
        {
            _endpoint = endpoint;
            _apiKey = apiKey;
        }

        public Task<bool> SendPrintJobAsync(string filepath)
        {
            Console.WriteLine($"[OctoPrintClient] Envoi du GCODE '{filepath}' à l'adresse {_endpoint} avec l'API Key de longueur {_apiKey.Length}...");
            return Task.FromResult(true);
        }

        public Task<double> GetProgressAsync()
        {
            // Simule 67% pour l'Ender 3
            return Task.FromResult(67.0);
        }
    }

    /// <summary>
    /// Client REST/WebSocket de simulation pour Moonraker/Klipper.
    /// </summary>
    public class MoonrakerClient
    {
        private readonly string _endpoint;

        public MoonrakerClient(string endpoint)
        {
            _endpoint = endpoint;
        }

        public Task<bool> StartPrintAsync(string filename)
        {
            Console.WriteLine($"[MoonrakerClient] Démarrage de l'impression '{filename}' sur Moonraker à {_endpoint}...");
            return Task.FromResult(true);
        }

        public Task<double> GetProgressAsync()
        {
            // Simule 85% pour la Flsun T1
            return Task.FromResult(85.0);
        }
    }

    /// <summary>
    /// Interface et simulation de détection de spaghetti/fin d'impression via YOLOv8.
    /// </summary>
    public class VisionAnalyzer
    {
        public Task<(bool SpaghettiDetected, bool PrintFinished, float Confidence)> AnalyzeFrameAsync(byte[] frameBytes)
        {
            Console.WriteLine("[VisionAnalyzer] Analyse de la frame vidéo via l'interface YOLOv8 local...");
            return Task.FromResult((SpaghettiDetected: false, PrintFinished: false, Confidence: 0.92f));
        }
    }

    /// <summary>
    /// WorkshopManager.cs : Gère l'ensemble de l'atelier numérique (imprimantes, lasers, vision).
    /// </summary>
    public class WorkshopManager
    {
        private readonly OctoPrintClient _octoPrintClient;
        private readonly MoonrakerClient _moonrakerClient;
        private readonly VisionAnalyzer _visionAnalyzer;

        public WorkshopManager()
        {
            // Résolution dynamique de l'API Key à partir du fichier settings.json ou repli sécurisé
            string apiKey = ResolveOctoPrintApiKey();
            _octoPrintClient = new OctoPrintClient("http://192.168.1.100/api", apiKey);
            _moonrakerClient = new MoonrakerClient("http://192.168.1.101");
            _visionAnalyzer = new VisionAnalyzer();
        }

        private string ResolveOctoPrintApiKey()
        {
            try
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string settingsPath = Path.Combine(appData, "BARBATOS", "settings.json");

                if (File.Exists(settingsPath))
                {
                    string content = File.ReadAllText(settingsPath);
                    // Parsing JSON simple sans dépendance externe lourde
                    if (content.Contains("\"octoprintKey\""))
                    {
                        int index = content.IndexOf("\"octoprintKey\"");
                        int colonIndex = content.IndexOf(":", index);
                        int startQuote = content.IndexOf("\"", colonIndex);
                        int endQuote = content.IndexOf("\"", startQuote + 1);
                        if (startQuote != -1 && endQuote != -1)
                        {
                            return content.Substring(startQuote + 1, endQuote - startQuote - 1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WorkshopManager] Impossible de lire settings.json pour l'API Key, utilisation du repli : {ex.Message}");
            }

            return "OCTOKEY_FALLBACK_SECURE_123";
        }

        public async Task<double> GetPrinterProgressAsync(string printerName)
        {
            if (printerName.Equals("Ender3", StringComparison.OrdinalIgnoreCase))
            {
                return await _octoPrintClient.GetProgressAsync();
            }
            else if (printerName.Equals("FlsunT1", StringComparison.OrdinalIgnoreCase))
            {
                return await _moonrakerClient.GetProgressAsync();
            }
            return 0.0;
        }

        public async Task<(bool Spaghetti, bool Finished)> RunVisionDiagnosticsAsync(byte[] cameraFrame)
        {
            var result = await _visionAnalyzer.AnalyzeFrameAsync(cameraFrame);
            Console.WriteLine($"[WorkshopManager] Résultat Vision: Spaghetti={result.SpaghettiDetected}, Fini={result.PrintFinished} (Conf={result.Confidence})");
            return (result.SpaghettiDetected, result.PrintFinished);
        }
    }
}
