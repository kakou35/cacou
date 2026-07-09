using System;
using BARBATOS.Shared.Grpc;

namespace BARBATOS.Desktop
{
    // Mock simple pour App
    public static class App
    {
        public static VoiceManagerMock? VoiceManager { get; set; } = new VoiceManagerMock();
        public static EventBusMock? EventBus { get; set; } = new EventBusMock();
        public static object? MainWindow { get; set; } = new object();
    }

    public class VoiceManagerMock
    {
        public void ToggleListening()
        {
            Console.WriteLine("[App.VoiceManager] Micro basculé (Mute/Unmute).");
        }
    }

    public class EventBusMock
    {
        public void Subscribe(string eventName, Action<object> callback)
        {
            Console.WriteLine($"[App.EventBus] Abonnement à l'événement UI : {eventName}");
        }
    }
}
