using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AplikasiPenjualan.Data
{
    public static class JsonDatabase
    {
        private static readonly SemaphoreSlim FileLock = new(1, 1);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        // Lokasi penyimpanan data permanen
        public static string GetStorageDirectory()
        {
            string basePath = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

            return Path.Combine(
                basePath,
                "AplikasiPenjualan",
                "Storage");
        }

        // Lokasi penyimpanan backup
        public static string GetBackupDirectory()
        {
            return Path.Combine(
                GetStorageDirectory(),
                "Backups");
        }

        // Membuat folder penyimpanan
        public static void Initialize()
        {
            Directory.CreateDirectory(GetStorageDirectory());
            Directory.CreateDirectory(GetBackupDirectory());
        }

        // Validasi nama file JSON
        private static string GetFilePath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException(
                    "Nama file tidak boleh kosong.",
                    nameof(fileName));
            }

            if (Path.GetFileName(fileName) != fileName ||
                !fileName.EndsWith(
                    ".json",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Nama file harus berupa nama file JSON yang valid.",
                    nameof(fileName));
            }

            Initialize();

            return Path.Combine(GetStorageDirectory(), fileName);
        }

        // Membaca data JSON dalam bentuk List
        public static async Task<List<T>> ReadListAsync<T>(
            string fileName,
            CancellationToken cancellationToken = default)
        {
            string filePath = GetFilePath(fileName);

            await FileLock.WaitAsync(cancellationToken);

            try
            {
                if (!File.Exists(filePath))
                {
                    await File.WriteAllTextAsync(
                        filePath,
                        "[]",
                        cancellationToken);

                    return new List<T>();
                }

                await using FileStream stream = new(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read);

                List<T>? data =
                    await JsonSerializer.DeserializeAsync<List<T>>(
                        stream,
                        JsonOptions,
                        cancellationToken);

                return data ?? new List<T>();
            }
            finally
            {
                FileLock.Release();
            }
        }

        // Menyimpan data JSON
        public static async Task WriteListAsync<T>(
            string fileName,
            List<T> data,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(data);

            string filePath = GetFilePath(fileName);

            await FileLock.WaitAsync(cancellationToken);

            string tempPath = filePath + "." +
                Guid.NewGuid().ToString("N") + ".tmp";

            try
            {
                // Tulis data baru ke file sementara
                await using (FileStream stream = new(
                    tempPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None))
                {
                    await JsonSerializer.SerializeAsync(
                        stream,
                        data,
                        JsonOptions,
                        cancellationToken);

                    await stream.FlushAsync(cancellationToken);
                    stream.Flush(true);
                }

                cancellationToken.ThrowIfCancellationRequested();

                // Backup data lama sebelum diganti
                if (File.Exists(filePath))
                {
                    string timestamp = DateTime.Now.ToString(
                        "yyyyMMdd_HHmmss_fff");

                    string backupPath = Path.Combine(
                        GetBackupDirectory(),
                        Path.GetFileNameWithoutExtension(fileName)
                        + "_" + timestamp + ".json");

                    File.Copy(filePath, backupPath, false);
                }

                // Ganti file lama dengan file baru
                File.Move(tempPath, filePath, true);
            }
            finally
            {
                // Bersihkan file sementara jika masih ada
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }

                FileLock.Release();
            }
        }
    }
}
