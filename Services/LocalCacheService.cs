using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace Front_essetrack.Services
{
    public class LocalCacheService
    {
        private static LocalCacheService _instance;
        public static LocalCacheService Instance => _instance ?? (_instance = new LocalCacheService());

        private readonly string _dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "essetrack_cache.db");
        private SQLiteConnection _connection;

        private readonly string[] _entities = new[] { "Jobs", "Assets", "Districts", "Areas", "Surfaces", "AssetTypes", "NCR", "Reports" };

        private LocalCacheService()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            bool dbExists = File.Exists(_dbPath);
            _connection = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
            _connection.Open();

            using (var cmd = new SQLiteCommand(_connection))
            {
                foreach (var entity in _entities)
                {
                    cmd.CommandText = $@"CREATE TABLE IF NOT EXISTS {entity} (
                        Id TEXT PRIMARY KEY,
                        Data TEXT,
                        LastModified DATETIME
                    );";
                    cmd.ExecuteNonQuery();
                }

                // Table pour la file d'attente de synchronisation
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS SyncQueue (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EntityType TEXT,
                    EntityId TEXT,
                    Operation TEXT,
                    Data TEXT,
                    Timestamp DATETIME
                );";
                cmd.ExecuteNonQuery();
            }
        }

        // CRUD local
        public void UpsertEntity(string entityType, string id, string jsonData)
        {
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = $@"INSERT OR REPLACE INTO {entityType} (Id, Data, LastModified) VALUES (@id, @data, @now);";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@data", jsonData);
                cmd.Parameters.AddWithValue("@now", DateTime.UtcNow);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEntity(string entityType, string id)
        {
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = $@"DELETE FROM {entityType} WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<string> GetAllEntities(string entityType)
        {
            var list = new List<string>();
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = $@"SELECT Data FROM {entityType};";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }
            }
            return list;
        }

        // File d'attente de synchronisation
        public void AddToSyncQueue(string entityType, string entityId, string operation, string jsonData)
        {
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = @"INSERT INTO SyncQueue (EntityType, EntityId, Operation, Data, Timestamp) VALUES (@type, @id, @op, @data, @ts);";
                cmd.Parameters.AddWithValue("@type", entityType);
                cmd.Parameters.AddWithValue("@id", entityId);
                cmd.Parameters.AddWithValue("@op", operation);
                cmd.Parameters.AddWithValue("@data", jsonData);
                cmd.Parameters.AddWithValue("@ts", DateTime.UtcNow);
                cmd.ExecuteNonQuery();
            }
        }

        public List<SyncQueueItem> GetSyncQueue()
        {
            var list = new List<SyncQueueItem>();
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = "SELECT Id, EntityType, EntityId, Operation, Data FROM SyncQueue ORDER BY Timestamp ASC;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SyncQueueItem
                        {
                            QueueId = reader.GetInt32(0),
                            EntityType = reader.GetString(1),
                            EntityId = reader.GetString(2),
                            Operation = reader.GetString(3),
                            Data = reader.GetString(4)
                        });
                    }
                }
            }
            return list;
        }

        public void RemoveFromSyncQueue(int queueId)
        {
            using (var cmd = new SQLiteCommand(_connection))
            {
                cmd.CommandText = "DELETE FROM SyncQueue WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", queueId);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public class SyncQueueItem
    {
        public int QueueId { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string Operation { get; set; } // "add", "update", "delete"
        public string Data { get; set; } // JSON
    }
} 