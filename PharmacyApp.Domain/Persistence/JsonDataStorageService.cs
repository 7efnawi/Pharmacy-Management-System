using System;
using System.IO;
using System.Text.Json;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.Persistence
{
    /// <summary>
    /// Persists PharmacyDataSnapshot to UTF-8 JSON using explicit FileStream open/read/write/flush/close operations
    /// and atomic temp-file replacement to prevent partial-write corruption.
    /// </summary>
    public class JsonDataStorageService : IDataStorageService
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public void Save(string filePath, PharmacyDataSnapshot snapshot)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));
            if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            snapshot.SavedAtUtc = DateTime.UtcNow;
            var tempPath = filePath + ".tmp";

            try
            {
                using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, snapshot, SerializerOptions);
                    stream.Flush();
                }

                File.Move(tempPath, filePath, overwrite: true);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
            }
        }

        public PharmacyDataSnapshot Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("File path is required.", nameof(filePath));
            if (!File.Exists(filePath)) throw new FileNotFoundException("Data file not found.", filePath);

            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var snapshot = JsonSerializer.Deserialize<PharmacyDataSnapshot>(stream, SerializerOptions);
                if (snapshot is null)
                {
                    throw new InvalidDataException("Data file deserialized to an empty snapshot.");
                }

                return snapshot;
            }
            catch (JsonException ex)
            {
                TryBackupCorruptFile(filePath);
                throw new InvalidDataException($"Corrupt JSON data file: {ex.Message}", ex);
            }
            catch (InvalidDataException)
            {
                TryBackupCorruptFile(filePath);
                throw;
            }
        }

        private static void TryBackupCorruptFile(string filePath)
        {
            try
            {
                File.Copy(filePath, filePath + ".corrupt.bak", overwrite: true);
            }
            catch
            {
                // Best-effort backup; never mask the original InvalidDataException.
            }
        }
    }
}
