using System;
using System.Collections.Generic;

namespace Client.Scripts.Task2
{
    [Serializable]
    public class MainPersistentData : PersistentData
    {
        public const string SAVE_ID = "MainData";
        public const int VERSION = 1;

        public override string SaveId => SAVE_ID;
        public override int Version => VERSION;

        public int PlayerLevel = 1;
        public string CurrentSceneId = "StartScene";
        public string CurrentChapterId = "Chapter_01";
    }
}