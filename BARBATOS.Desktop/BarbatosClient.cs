using System;
using System.IO;
using System.Threading.Tasks;
using Grpc.Net.Client;
using BARBATOS.Shared.Grpc;

namespace BARBATOS.Desktop
{
    /// <summary>
    /// Point de connexion unique entre l'UI et le service gRPC pour respecter l'absence de logique métier dans l'UI.
    /// </summary>
    public class BarbatosClient
    {
        private static readonly Lazy<BarbatosClient> _instance = new Lazy<BarbatosClient>(() => new BarbatosClient());
        public static BarbatosClient Instance => _instance.Value;

        private readonly GrpcChannel _channel;
        public CommandService.CommandServiceClient CommandClient { get; }
        public EventService.EventServiceClient EventClient { get; }
        public VoiceControlService.VoiceControlServiceClient VoiceClient { get; }
        public WorkshopService.WorkshopServiceClient WorkshopClient { get; }

        private BarbatosClient()
        {
            // Par défaut, connexion au serveur local hébergé par BARBATOS.Service
            _channel = GrpcChannel.ForAddress("http://localhost:5000");
            CommandClient = new CommandService.CommandServiceClient(_channel);
            EventClient = new EventService.EventServiceClient(_channel);
            VoiceClient = new VoiceControlService.VoiceControlServiceClient(_channel);
            WorkshopClient = new WorkshopService.WorkshopServiceClient(_channel);
        }

        public async Task<string> SendCommandAsync(string commandText)
        {
            try
            {
                var response = await CommandClient.SendCommandAsync(new CommandRequest { TextCommand = commandText });
                return response.Reply;
            }
            catch (Exception ex)
            {
                return $"[gRPC Connection Error] {ex.Message}";
            }
        }
    }
}
