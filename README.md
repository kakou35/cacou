# BARBATOS - Solution Visual Studio 2022

Bienvenue dans la solution Visual Studio 2022 de **BARBATOS**, un système d'intelligence artificielle personnel modulaire et de contrôle d'atelier numérique, conçu sous .NET 8.

## 1. Architecture Globale de la Solution

L'architecture s'organise autour de 4 projets principaux :

1. **BARBATOS.Core** : Le cerveau principal contenant :
   - `Router.cs` : Analyse d'intention et calcul de scoring.
   - `Planner.cs` : Planification d'actions complexes.
   - `Dispatcher.cs` : Exécution avec respect strict du **SAFE MODE**.
   - `SecurityManager.cs` : Gestion de la sécurité et des niveaux de risque (0 à 4).
   - `MemoryEngine.cs` : Persistance SQLite locale.
   - `EventBus.cs` : Système d'événements central.
   - `VoiceManager.cs` : Pipelines et états voix (Wake Word, STT faster-whisper, TTS Piper).
   - `WorkshopManager.cs` : Client REST d'impressions (OctoPrint, Moonraker) et Vision (YOLOv8).
   - `AutomationEngine.cs` : Moteur d'automatisation avec triggers et actions réactives.

2. **BARBATOS.Shared** : Les contrats d'interfaces gRPC protobuf et modèles communs compilés automatiquement via `Grpc.Tools`.

3. **BARBATOS.Service** : Windows Worker Service d'arrière-plan hébergeant le serveur gRPC, exécutant le Core de BARBATOS et assurant l'écoute vocale 24/7.

4. **BARBATOS.Desktop** : Interface utilisateur principale WinUI 3 (avec mockups pour compatibilité de compilation multiplateforme) disposant :
   - D'un **HUD principal sombre** futuriste (MainWindow).
   - D'un **MiniMode widget Always-on-top** en orbe (MiniOrbWindow) avec changements d'états visuels (IDLE, LISTENING, THINKING, SPEAKING, WORKING, ERROR), un menu radial à 6 boutons et un indicateur circulaire de progression d'impression.

## 2. Diagrammes d'Architecture et d'Interfaces

L'ensemble des diagrammes d'architecture et visuels d'interfaces ont été intégrés en tant qu'Assets de l'application dans le dossier `/Assets` :

- **Architecture Technique Globale** : `Assets/04_Architecture_Vector.svg`
- **HUD Interface Principale** : `Assets/05_Interface_HUD_Mockup.webp`
- **Widget Orb MiniMode** : `Assets/06_MiniMode_Orb_Mockup.webp`

## 3. Configuration de l'Application

Les fichiers d'exemples de configuration se trouvent dans le répertoire `BARBATOS_config_templates` de la solution et doivent être copiés dans `%APPDATA%\BARBATOS\` au premier lancement :
- `settings.json` : Préférences globales de l'Orbe, configurations gRPC et seuil vocal.
- `automations.json` : Règles d'automatisation d'atelier prédéfinies.
