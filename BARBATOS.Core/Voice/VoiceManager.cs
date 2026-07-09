using System;
using System.Threading.Tasks;
using BARBATOS.Core.Events;

namespace BARBATOS.Core.Voice
{
    /// <summary>
    /// Simulation du moteur de Wake Word basé sur Porcupine.
    /// </summary>
    public class WakeWordEngine
    {
        private bool _isListening = false;

        public void Start()
        {
            _isListening = true;
            Console.WriteLine("[WakeWordEngine] Démarrage de l'écoute du Wake Word 'BARBATOS' (Seuil de sensibilité: 0.7)...");
        }

        public void Stop()
        {
            _isListening = false;
            Console.WriteLine("[WakeWordEngine] Arrêt de l'écoute du Wake Word.");
        }

        /// <summary>
        /// Simule la détection du Wake Word par le matériel ou l'arrière-plan.
        /// </summary>
        public async Task SimulateDetectionAsync()
        {
            if (!_isListening) return;
            Console.WriteLine("[WakeWordEngine] >>> WAKE WORD 'BARBATOS' DÉTECTÉ <<<");
            await EventBus.Instance.PublishAsync("VoiceStateChanged", "Listening");
        }
    }

    /// <summary>
    /// Interface/Moteur pour la reconnaissance vocale STT via faster-whisper.
    /// </summary>
    public class SttEngine
    {
        public Task<string> TranscribeAudioAsync(byte[] pcmData)
        {
            Console.WriteLine("[SttEngine] Transcription via faster-whisper local (modèle medium FR)...");
            // Simulation d'une transcription réussie
            return Task.FromResult("lance l'impression sur Ender 3");
        }
    }

    /// <summary>
    /// Interface/Moteur pour la synthèse vocale TTS via Piper.
    /// </summary>
    public class TtsEngine
    {
        public Task<bool> SpeakAsync(string text)
        {
            Console.WriteLine($"[TtsEngine] Synthèse Piper (fr_FR-siwis-medium): \"{text}\"");
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// VoiceManager.cs : Gère le pipeline vocal complet (Wake Word, STT, TTS, et confirmations).
    /// </summary>
    public class VoiceManager
    {
        private readonly WakeWordEngine _wakeWordEngine;
        private readonly SttEngine _sttEngine;
        private readonly TtsEngine _ttsEngine;
        private bool _isMuted = false;

        public bool IsListening { get; private set; } = false;

        public VoiceManager()
        {
            _wakeWordEngine = new WakeWordEngine();
            _sttEngine = new SttEngine();
            _ttsEngine = new TtsEngine();
        }

        public void StartVoiceSystem()
        {
            _wakeWordEngine.Start();
        }

        public void StopVoiceSystem()
        {
            _wakeWordEngine.Stop();
        }

        public async Task ToggleListeningAsync()
        {
            _isMuted = !_isMuted;
            IsListening = !_isMuted;
            string state = _isMuted ? "Idle" : "Listening";
            Console.WriteLine($"[VoiceManager] Statut micro changé. Muet: {_isMuted}. État: {state}");
            await EventBus.Instance.PublishAsync("VoiceStateChanged", state);
        }

        public async Task SpeakAsync(string text)
        {
            await EventBus.Instance.PublishAsync("VoiceStateChanged", "Speaking");
            await _ttsEngine.SpeakAsync(text);
            await EventBus.Instance.PublishAsync("VoiceStateChanged", "Idle");
        }

        /// <summary>
        /// Demande une confirmation vocale pour les actions critiques (ex: démarrage laser, chauffe).
        /// </summary>
        public async Task<bool> RequestVoiceConfirmationAsync(string actionDescription)
        {
            Console.WriteLine($"[VoiceManager] Demande de confirmation vocale requise pour : \"{actionDescription}\"");
            await SpeakAsync($"Confirmez-vous l'action : {actionDescription} ? Dites 'je confirme' ou 'annule'.");

            // Simulation d'une confirmation vocale reçue après 1 seconde
            await Task.Delay(1000);
            Console.WriteLine("[VoiceManager] Détection vocale : 'Je confirme'.");
            return true;
        }
    }
}
