using System;

namespace Client.Scripts.Task2
{
    [Serializable]
    public class SettingsPersistentData : PersistentData
    {
        public const string SAVE_ID = "SettingsData";
        public const int VERSION = 1;

        public override string SaveId => SAVE_ID;
        public override int Version => VERSION;

        public float MusicVolume = 1f;
        public float SfxVolume = 1f;
        public bool IsFullscreen = true;
        public string Language = "en";
    }
}