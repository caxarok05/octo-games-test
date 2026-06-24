using System;
using System.Collections.Generic;
using System.Linq;

namespace Client.Scripts.task5
{
    public class GameplayEntityService : IGameplayEntityService
    {
        public event Action ActiveEntitiesChanged;

        private readonly HashSet<IGameplayEntity> _entities = new();

        public void Register(IGameplayEntity entity)
        {
            if (entity == null || entity.IsValid == false)
                return;

            if (_entities.Add(entity))
                ActiveEntitiesChanged?.Invoke();
        }

        public void Unregister(IGameplayEntity entity)
        {
            if (entity == null)
                return;

            if (_entities.Remove(entity))
                ActiveEntitiesChanged?.Invoke();
        }

        public IReadOnlyCollection<IGameplayEntity> GetAllEntities()
        {
            RemoveInvalidEntities();

            return _entities.ToArray();
        }

        public IReadOnlyCollection<IGameplayEntity> GetActiveEntities()
        {
            RemoveInvalidEntities();

            return _entities
                .Where(entity => entity.IsGameplayActive)
                .ToArray();
        }

        private void RemoveInvalidEntities()
        {
            int removedCount = _entities.RemoveWhere(entity => entity == null || entity.IsValid == false);

            if (removedCount > 0)
                ActiveEntitiesChanged?.Invoke();
        }
    }
}