using System;
using System.Threading.Tasks;
using Grpc.Core;
using BARBATOS.Shared.Grpc;
using BARBATOS.Core.Events;
using BARBATOS.Core.Pipeline;
using BARBATOS.Core.Security;
using BARBATOS.Core.Voice;
using BARBATOS.Core.Workshop;

namespace BARBATOS.Service.Services
{
    public class BarbatosCommandServiceImpl : CommandService.CommandServiceBase
    {
        private readonly Router _router = new Router();
        private readonly Planner _planner = new Planner();
        private readonly Dispatcher _dispatcher = new Dispatcher(SecurityManager.Instance);

        public override async Task<CommandResponse> SendCommand(CommandRequest request, ServerCallContext context)
        {
            Console.WriteLine($"[gRPC CommandService] Commande reçue : {request.TextCommand}");

            // Étape 1 : Router
            var intention = _router.Route(request.TextCommand);

            // Étape 2 : Planner
            var plan = _planner.BuildPlan(intention);

            // Étape 3 : Dispatcher (Exécution avec SAFE MODE)
            bool success = await _dispatcher.ExecutePlanAsync(plan);

            return new CommandResponse
            {
                Success = success,
                Reply = success ? "La commande a été exécutée avec succès." : "L'exécution a été bloquée par le système de sécurité.",
                ActionTaken = intention.IntentName
            };
        }
    }

    public class BarbatosEventServiceImpl : EventService.EventServiceBase
    {
        public override async Task SubscribeEvents(Empty request, IServerStreamWriter<EventMessage> responseStream, ServerCallContext context)
        {
            Console.WriteLine("[gRPC EventService] Nouvelle souscription aux événements de l'EventBus...");

            var tcs = new TaskCompletionSource<bool>();

            // On s'abonne aux principaux événements du bus interne de BARBATOS.Core
            EventBus.Instance.Subscribe("VoiceStateChanged", payload => {
                try
                {
                    var msg = new EventMessage { EventType = "VoiceStateChanged", Payload = payload.ToString(), Priority = "HIGH", Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
                    responseStream.WriteAsync(msg).Wait();
                }
                catch { tcs.TrySetResult(false); }
            });

            EventBus.Instance.Subscribe("PrintProgress", payload => {
                try
                {
                    var msg = new EventMessage { EventType = "PrintProgress", Payload = payload.ToString(), Priority = "NORMAL", Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
                    responseStream.WriteAsync(msg).Wait();
                }
                catch { tcs.TrySetResult(false); }
            });

            EventBus.Instance.Subscribe("SystemError", payload => {
                try
                {
                    var msg = new EventMessage { EventType = "SystemError", Payload = payload.ToString(), Priority = "CRITICAL", Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
                    responseStream.WriteAsync(msg).Wait();
                }
                catch { tcs.TrySetResult(false); }
            });

            context.CancellationToken.Register(() => tcs.TrySetResult(true));
            await tcs.Task;
        }

        public override async Task<Empty> PublishEvent(EventMessage request, ServerCallContext context)
        {
            await EventBus.Instance.PublishAsync(request.EventType, request.Payload);
            return new Empty();
        }
    }

    public class BarbatosVoiceControlServiceImpl : VoiceControlService.VoiceControlServiceBase
    {
        private readonly VoiceManager _voiceManager = new VoiceManager();

        public BarbatosVoiceControlServiceImpl()
        {
            _voiceManager.StartVoiceSystem();
        }

        public override async Task<VoiceStateResponse> ToggleListening(Empty request, ServerCallContext context)
        {
            await _voiceManager.ToggleListeningAsync();
            return new VoiceStateResponse
            {
                CurrentState = _voiceManager.IsListening ? "LISTENING" : "IDLE",
                IsListening = _voiceManager.IsListening
            };
        }

        public override Task<VoiceStateResponse> SetVoiceState(VoiceStateRequest request, ServerCallContext context)
        {
            return Task.FromResult(new VoiceStateResponse
            {
                CurrentState = request.State,
                IsListening = request.State == "LISTENING"
            });
        }

        public override async Task<SpeakResponse> SpeakText(SpeakRequest request, ServerCallContext context)
        {
            await _voiceManager.SpeakAsync(request.Text);
            return new SpeakResponse { Success = true };
        }
    }

    public class BarbatosWorkshopServiceImpl : WorkshopService.WorkshopServiceBase
    {
        private readonly WorkshopManager _workshopManager = new WorkshopManager();

        public override Task<PrintersStatusResponse> GetPrintersStatus(Empty request, ServerCallContext context)
        {
            var response = new PrintersStatusResponse();
            response.Printers.Add(new PrinterState
            {
                Name = "Ender3",
                Status = "Printing",
                Progress = 67.0f,
                NozzleTemp = 205.0f,
                BedTemp = 60.0f
            });
            response.Printers.Add(new PrinterState
            {
                Name = "FlsunT1",
                Status = "Idle",
                Progress = 0.0f,
                NozzleTemp = 23.0f,
                BedTemp = 21.0f
            });
            return Task.FromResult(response);
        }

        public override async Task GetCameraStream(CameraStreamRequest request, IServerStreamWriter<CameraFrame> responseStream, ServerCallContext context)
        {
            Console.WriteLine($"[gRPC WorkshopService] Début du flux vidéo pour la caméra {request.CameraId}");

            for (int i = 0; i < 5 && !context.CancellationToken.IsCancellationRequested; i++)
            {
                byte[] fakeFrame = new byte[] { 0x00, 0x01, 0x02 };
                await responseStream.WriteAsync(new CameraFrame
                {
                    FrameBytes = Google.Protobuf.ByteString.CopyFrom(fakeFrame),
                    Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                });
                await Task.Delay(1000);
            }
        }

        public override async Task<YoloAnalysisResponse> TriggerYoloAnalysis(Empty request, ServerCallContext context)
        {
            byte[] fakeFrame = new byte[] { 0x00, 0x01, 0x02 };
            var result = await _workshopManager.RunVisionDiagnosticsAsync(fakeFrame);
            return new YoloAnalysisResponse
            {
                SpaghettiDetected = result.Spaghetti,
                PrintFinished = result.Finished,
                Confidence = 0.95f,
                RawJson = "{\"status\": \"ok\", \"objects\": []}"
            };
        }
    }
}
