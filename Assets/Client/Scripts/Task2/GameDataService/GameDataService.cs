using UnityEngine;

namespace Client.Scripts.Task2
{
    public class GameDataService //IInitializable interface from di-container will be here
    {
        private readonly ISaveLoadService _saveLoadService;

        public bool IsFirstLoad { get; private set; }

        public RuntimeData Runtime { get; private set; }

        public MainPersistentData Main { get; private set; }

        public SettingsPersistentData Settings { get; private set; }

        public GameDataService(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }

        public void Initialize()
        {
            Debug.Log("Initializing game data...");

            Runtime = new RuntimeData();

            bool hasMain = _saveLoadService.TryLoad(out MainPersistentData mainData);
            bool hasSettings = _saveLoadService.TryLoad(out SettingsPersistentData settingsData);

            Main = hasMain ? mainData : new MainPersistentData();
            Settings = hasSettings ? settingsData : new SettingsPersistentData();

            IsFirstLoad = !hasMain && !hasSettings;
        }

        public bool SaveAll()
        {
            bool mainSaved = SaveMainData();
            bool settingsSaved = SaveSettingsData();

            return mainSaved && settingsSaved;
        }

        public bool SaveMainData()
        {
            return _saveLoadService.Save(Main);
        }

        public bool SaveSettingsData()
        {
            return _saveLoadService.Save(Settings);
        }

        public bool DeleteAll()
        {
            bool mainDeleted = _saveLoadService.Delete<MainPersistentData>();
            bool settingsDeleted = _saveLoadService.Delete<SettingsPersistentData>();

            return mainDeleted || settingsDeleted;
        }
    }
}