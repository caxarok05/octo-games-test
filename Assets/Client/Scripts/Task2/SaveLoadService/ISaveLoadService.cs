namespace Client.Scripts.Task2
{
    public interface ISaveLoadService
    {
        bool Save<T>(string saveId, T data) where T : class;

        bool TryLoad<T>(string saveId, out T data) where T : class;

        T LoadOrDefault<T>(string saveId, T defaultValue) where T : class;

        bool Exists(string saveId);

        bool Delete(string saveId);
    }
}