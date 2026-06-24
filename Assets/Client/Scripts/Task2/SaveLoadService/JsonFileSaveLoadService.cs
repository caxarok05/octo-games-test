using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Client.Scripts.Task2
{
    public class JsonFileSaveLoadService : ISaveLoadService
    {
        private const string SaveFolderName = "Saves";
        private const string FileExtension = ".json";

        private readonly string _saveFolderPath;

        public JsonFileSaveLoadService()
        {
            _saveFolderPath = Path.Combine(Application.persistentDataPath, SaveFolderName);
        }

        public bool Save<T>(T data) where T : PersistentData
        {
            if (data == null)
            {
                Debug.LogWarning("Save failed: data is null.");
                return false;
            }

            try
            {
                EnsureSaveFolderExists();

                string path = GetSavePath(data.SaveId);
                string tempPath = path + ".tmp";

                string json = JsonConvert.SerializeObject(data, Formatting.Indented);

                File.WriteAllText(tempPath, json);

                if (File.Exists(path))
                    File.Delete(path);

                File.Move(tempPath, path);

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save failed. SaveId: {data.SaveId}. Error: {exception.Message}");
                return false;
            }
        }

        public bool TryLoad<T>(out T data) where T : PersistentData, new()
        {
            data = null;

            T defaultData = new T();
            string saveId = defaultData.SaveId;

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

        public T LoadOrCreate<T>() where T : PersistentData, new()
        {
            return TryLoad(out T data)
                ? data
                : new T();
        }

        public bool Exists<T>() where T : PersistentData, new()
        {
            T defaultData = new T();
            string path = GetSavePath(defaultData.SaveId);

            return File.Exists(path);
        }

        public bool Delete<T>() where T : PersistentData, new()
        {
            T defaultData = new T();
            string saveId = defaultData.SaveId;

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
            if (!Directory.Exists(_saveFolderPath))
                Directory.CreateDirectory(_saveFolderPath);
        }

        private string GetSavePath(string saveId)
        {
            string safeFileName = GetSafeFileName(saveId);
            return Path.Combine(_saveFolderPath, safeFileName + FileExtension);
        }

        private string GetSafeFileName(string fileName)
        {
            foreach (char invalidChar in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(invalidChar, '_');
            }

            return fileName;
        }
    }
}