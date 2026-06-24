using System.IO;
using UnityEngine;

namespace Client.Scripts.Task2
{
    public class SaveLoadConfig
    {
        public string RootFolderPath { get; }
        public string SaveFolderName { get; }
        public string FileExtension { get; }

        public SaveLoadConfig(
            string rootFolderPath = null,
            string saveFolderName = "Saves",
            string fileExtension = ".json")
        {
            RootFolderPath = string.IsNullOrWhiteSpace(rootFolderPath)
                ? Application.persistentDataPath
                : rootFolderPath;

            SaveFolderName = saveFolderName;
            FileExtension = fileExtension.StartsWith(".")
                ? fileExtension
                : "." + fileExtension;
        }

        public string SaveFolderPath => Path.Combine(RootFolderPath, SaveFolderName);
    }
}