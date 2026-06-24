using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Client.Scripts.Task2
{
    public class JsonFileSaveLoadService : ISaveLoadService
    {
        private readonly SaveLoadConfig _config;

        public JsonFileSaveLoadService(SaveLoadConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public bool Save<T>(string saveId, T data) where T : class
        {
            if (string.IsNullOrWhiteSpace(saveId))
            {
                Debug.LogWarning("Save failed: save id is null or empty.");
                return false;
            }

            if (data == null)
            {
                Debug.LogWarning($"Save failed: data is null. SaveId: {saveId}");
                return false;
            }

            string path = GetSavePath(saveId);
            string tempPath = path + ".tmp";
            string backupPath = path + ".bak";

            try
            {
                EnsureSaveFolderExists();

                string json = JsonConvert.SerializeObject(data, Formatting.Indented);

                File.WriteAllText(tempPath, json);

                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, backupPath, true);
                }
                else
                {
                    File.Move(tempPath, path);
                }

                DeleteFileIfExists(backupPath);

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save failed. SaveId: {saveId}. Error: {exception.Message}");
                return false;
            }
            finally
            {
                DeleteFileIfExists(tempPath);
            }
        }

        public bool TryLoad<T>(string saveId, out T data) where T : class
        {
            data = null;

            if (string.IsNullOrWhiteSpace(saveId))
            {
                Debug.LogWarning("Load failed: save id is null or empty.");
                return false;
            }

            try
            {
                string path = GetSavePath(saveId);

                if (!File.Exists(path))
                    return false;

                string json = File.ReadAllText(path);

                if (string.IsNullOrWhiteSpace(json))
                    return false;

                data = JsonConvert.DeserializeObject<T>(json);

                return data != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Load failed. SaveId: {saveId}. Error: {exception.Message}");
                data = null;
                return false;
            }
        }

        public T LoadOrDefault<T>(string saveId, T defaultValue) where T : class
        {
            return TryLoad(saveId, out T data)
                ? data
                : defaultValue;
        }

        public bool Exists(string saveId)
        {
            if (string.IsNullOrWhiteSpace(saveId))
                return false;

            return File.Exists(GetSavePath(saveId));
        }

        public bool Delete(string saveId)
        {
            if (string.IsNullOrWhiteSpace(saveId))
                return false;

            try
            {
                string path = GetSavePath(saveId);

                if (!File.Exists(path))
                    return false;

                File.Delete(path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Delete failed. SaveId: {saveId}. Error: {exception.Message}");
                return false;
            }
        }

        private void EnsureSaveFolderExists()
        {
            if (!Directory.Exists(_config.SaveFolderPath))
                Directory.CreateDirectory(_config.SaveFolderPath);
        }

        private string GetSavePath(string saveId)
        {
            string safeFileName = GetSafeFileName(saveId);
            return Path.Combine(_config.SaveFolderPath, safeFileName + _config.FileExtension);
        }

        private string GetSafeFileName(string fileName)
        {
            foreach (char invalidChar in Path.GetInvalidFileNameChars())
                fileName = fileName.Replace(invalidChar, '_');

            return fileName;
        }

        private void DeleteFileIfExists(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to delete file: {path}. Error: {exception.Message}");
            }
        }
    }
}