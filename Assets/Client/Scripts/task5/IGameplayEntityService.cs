using System;
using System.Collections.Generic;

namespace Client.Scripts.task5
{
    public interface IGameplayEntityService
    {
        event Action ActiveEntitiesChanged;

        void Register(IGameplayEntity entity);
        void Unregister(IGameplayEntity entity);

        IReadOnlyCollection<IGameplayEntity> GetAllEntities();
        IReadOnlyCollection<IGameplayEntity> GetActiveEntities();
    }
}