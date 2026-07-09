using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace BARBATOS.Core.Events
{
    /// <summary>
    /// Système nerveux de BARBATOS pour la communication événementielle.
    /// </summary>
    public class EventBus
    {
        private static readonly Lazy<EventBus> _instance = new Lazy<EventBus>(() => new EventBus());
        public static EventBus Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, ConcurrentBag<Func<object, Task>>> _subscriptions =
            new ConcurrentDictionary<string, ConcurrentBag<Func<object, Task>>>();

        private EventBus() { }

        /// <summary>
        /// S'abonner à un événement spécifique.
        /// </summary>
        public void Subscribe(string eventType, Func<object, Task> callback)
        {
            var bag = _subscriptions.GetOrAdd(eventType, _ => new ConcurrentBag<Func<object, Task>>());
            bag.Add(callback);
        }

        /// <summary>
        /// S'abonner de manière synchrone en enveloppant le callback.
        /// </summary>
        public void Subscribe(string eventType, Action<object> callback)
        {
            Subscribe(eventType, data =>
            {
                callback(data);
                return Task.CompletedTask;
            });
        }

        /// <summary>
        /// Publier un événement pour tous les abonnés de manière asynchrone.
        /// </summary>
        public async Task PublishAsync(string eventType, object payload)
        {
            if (_subscriptions.TryGetValue(eventType, out var callbacks))
            {
                foreach (var callback in callbacks)
                {
                    try
                    {
                        await callback(payload);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[EventBus Error] Erreur lors de l'exécution du callback pour '{eventType}': {ex.Message}");
                    }
                }
            }
        }
    }
}
