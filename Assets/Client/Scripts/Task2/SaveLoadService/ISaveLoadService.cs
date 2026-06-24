namespace Client.Scripts.Task2
{
    public interface ISaveLoadService
    {
        bool Save<T>(T data) where T : PersistentData;

        bool TryLoad<T>(out T data) where T : PersistentData, new();

        T LoadOrCreate<T>() where T : PersistentData, new();

        bool Exists<T>() where T : PersistentData, new();

        bool Delete<T>() where T : PersistentData, new();
    }
}