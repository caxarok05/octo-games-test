using System;

namespace Client.Scripts.Task2
{
    [Serializable]
    public class SettingsPersistentData
    {
        public float MusicVolume = 1f;
        public float SfxVolume = 1f;
        public bool IsFullscreen = true;
        public string Language = "en";
    }
}