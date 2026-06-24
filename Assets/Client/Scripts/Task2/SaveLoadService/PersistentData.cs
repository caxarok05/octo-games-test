namespace Client.Scripts.Task2
{
    public abstract class PersistentData
    {
        public abstract string SaveId { get; }
        public abstract int Version { get; }
    }
}