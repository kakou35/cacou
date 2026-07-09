using System;

namespace BARBATOS.Core.Security
{
    /// <summary>
    /// Niveaux de risque définis dans la spécification BARBATOS (de 0 à 4).
    /// </summary>
    public enum SecurityLevel
    {
        Level0_Public = 0,      // Consultation publique, aucun risque
        Level1_Read = 1,        // Lecture d'informations locales
        Level2_Write = 2,       // Modification légère/Écriture
        Level3_Critical = 3,    // Actions d'atelier critiques, modifications physiques
        Level4_UAC = 4          // Élévation de privilèges requise (Admin, Windows Services)
    }

    /// <summary>
    /// Gestionnaire de sécurité validant les intentions et actions selon le SecurityLevel et le SAFE MODE.
    /// </summary>
    public class SecurityManager
    {
        private static readonly Lazy<SecurityManager> _instance = new Lazy<SecurityManager>(() => new SecurityManager());
        public static SecurityManager Instance => _instance.Value;

        // Le SAFE MODE est activé par défaut conformément aux spécifications
        public bool IsSafeMode { get; set; } = true;

        private SecurityManager() { }

        /// <summary>
        /// Valide si une action donnée de niveau spécifié est autorisée.
        /// </summary>
        /// <param name="actionName">Nom descriptif de l'action.</param>
        /// <param name="level">Niveau de risque requis.</param>
        /// <returns>True si l'action est validée et autorisée, False sinon.</returns>
        public bool ValidateAction(string actionName, SecurityLevel level)
        {
            Console.WriteLine($"[SecurityManager] Validation requise pour '{actionName}' (Niveau {level}).");

            // Règle absolue du SAFE MODE : simule/limite les actions à haut risque
            if (IsSafeMode)
            {
                if (level >= SecurityLevel.Level3_Critical)
                {
                    Console.WriteLine($"[SecurityManager - SAFE MODE ACTIVE] Action '{actionName}' BLOQUÉE ou SIMULÉE pour des raisons de sécurité.");
                    return false;
                }
            }

            // Validation de base pour le niveau 4 en environnement réel (UAC simulé)
            if (level == SecurityLevel.Level4_UAC)
            {
                Console.WriteLine($"[SecurityManager] Validation Niveau 4 requise pour '{actionName}'. Requiert une confirmation manuelle ou élévation.");
                // Dans le Core réel, une confirmation UAC ou un jeton d'autorisation serait nécessaire
            }

            Console.WriteLine($"[SecurityManager] Action '{actionName}' VALIDÉE avec succès.");
            return true;
        }
    }
}
