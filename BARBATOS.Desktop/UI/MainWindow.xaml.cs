using System;
using System.Threading.Tasks;

namespace BARBATOS.Desktop.UI
{
    public partial class MainWindow : Page
    {
        public MainWindow()
        {
            InitializeComponent();
            _ = LoadWorkshopStatusAsync();
        }

        private async Task LoadWorkshopStatusAsync()
        {
            try
            {
                var response = await BarbatosClient.Instance.WorkshopClient.GetPrintersStatusAsync(new Shared.Grpc.Empty());
                foreach (var printer in response.Printers)
                {
                    if (printer.Name == "Ender3")
                    {
                        ((TextBlock)TxtPrinterEnder).Text = $"{printer.Name} : {printer.Status} (Nozzle: {printer.NozzleTemp}°C, Bed: {printer.BedTemp}°C)";
                        ((ProgressBar)ProgressEnder).Value = printer.Progress;
                    }
                    else if (printer.Name == "FlsunT1")
                    {
                        ((TextBlock)TxtPrinterFlsun).Text = $"{printer.Name} : {printer.Status} (Nozzle: {printer.NozzleTemp}°C, Bed: {printer.BedTemp}°C)";
                    }
                }
            }
            catch (Exception ex)
            {
                ((TextBlock)TxtChatLogs).Text += $"\n[gRPC Error] Impossible de récupérer l'état de l'atelier : {ex.Message}";
            }
        }

        public async void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            await SendUserCommandAsync();
        }

        public async void InputChat_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            // Simuler la touche entrée
            if (e.Key == 13)
            {
                await SendUserCommandAsync();
            }
        }

        private async Task SendUserCommandAsync()
        {
            string command = ((TextBox)InputChat).Text.Trim();
            if (string.IsNullOrEmpty(command)) return;

            ((TextBlock)TxtChatLogs).Text += $"\n\nUtilisateur : {command}";
            ((TextBox)InputChat).Text = string.Empty;

            try
            {
                string reply = await BarbatosClient.Instance.SendCommandAsync(command);
                ((TextBlock)TxtChatLogs).Text += $"\nBARBATOS : {reply}";
            }
            catch (Exception ex)
            {
                ((TextBlock)TxtChatLogs).Text += $"\nBARBATOS [Erreur] : {ex.Message}";
            }
        }

        public void BtnMiniMode_Click(object sender, RoutedEventArgs e)
        {
            ((TextBlock)TxtChatLogs).Text += "\n[HUD] Passage en mode mini orb...";
        }
    }
}
