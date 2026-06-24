using System;

namespace Client.Scripts.Task5
{
    public interface IGameplayEntity
    {
        event Action ActivityChanged;

        bool IsValid { get; }
        bool IsGameplayActive { get; }
    }
}