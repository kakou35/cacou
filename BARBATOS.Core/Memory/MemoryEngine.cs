using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BARBATOS.Core.Memory
{
    /// <summary>
    /// Moteur de mémoire persistante basé sur SQLite logé dans %APPDATA%/BARBATOS.
    /// </summary>
    public class MemoryEngine
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public MemoryEngine()
        {
            // Déterminer le dossier APPDATA/BARBATOS
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string barbatosDir = Path.Combine(appData, "BARBATOS");

            if (!Directory.Exists(barbatosDir))
            {
                Directory.CreateDirectory(barbatosDir);
            }

            _dbPath = Path.Combine(barbatosDir, "barbatos_memory.db");
            _connectionString = $"Data Source={_dbPath};";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Table pour loguer les événements/interactions et sessions
                string createLogsTable = @"
                    CREATE TABLE IF NOT EXISTS MemoryLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Type TEXT,
                        Content TEXT,
                        Importance INTEGER
                    );";

                using (var command = new SqliteCommand(createLogsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Table pour l'historique d'atelier (ex: impressions)
                string createWorkshopLogsTable = @"
                    CREATE TABLE IF NOT EXISTS WorkshopLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
                        DeviceName TEXT,
                        Action TEXT,
                        Details TEXT
                    );";

                using (var command = new SqliteCommand(createWorkshopLogsTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Ajoute une entrée de mémoire persistante.
        /// </summary>
        public void StoreMemory(string type, string content, int importance)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = "INSERT INTO MemoryLogs (Type, Content, Importance) VALUES (@type, @content, @importance);";
                using (var command = new SqliteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@type", type);
                    command.Parameters.AddWithValue("@content", content);
                    command.Parameters.AddWithValue("@importance", importance);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Enregistre une interaction d'atelier dans la base de données.
        /// </summary>
        public void StoreWorkshopLog(string deviceName, string action, string details)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = "INSERT INTO WorkshopLogs (DeviceName, Action, Details) VALUES (@device, @action, @details);";
                using (var command = new SqliteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@device", deviceName);
                    command.Parameters.AddWithValue("@action", action);
                    command.Parameters.AddWithValue("@details", details);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
