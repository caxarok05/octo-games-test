using System;

namespace Client.Scripts.Task2
{
    [Serializable]
    public class MainPersistentData
    {
        public int PlayerLevel = 1;
        public string CurrentSceneId = "StartScene";
        public string CurrentChapterId = "Chapter_01";
    }
}