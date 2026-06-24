using System;
using System.Collections.Generic;

namespace Client.Scripts.Task5
{
    public class GameplayEntityService : IGameplayEntityService
    {
        public event Action ActiveEntitiesChanged;

        private readonly HashSet<IGameplayEntity> _entities = new();

        public void Register(IGameplayEntity entity)
        {
            if (entity == null || entity.IsValid == false)
                return;

            if (_entities.Add(entity) == false)
                return;

            entity.ActivityChanged += OnEntityActivityChanged;
            ActiveEntitiesChanged?.Invoke();
        }

        public void Unregister(IGameplayEntity entity)
        {
            if (entity == null)
                return;

            if (!_entities.Remove(entity))
                return;

            entity.ActivityChanged -= OnEntityActivityChanged;
            ActiveEntitiesChanged?.Invoke();
        }

        public IReadOnlyCollection<IGameplayEntity> GetAllEntities()
        {
            RemoveInvalidEntities();

            List<IGameplayEntity> allEntities = new List<IGameplayEntity>();

            foreach (IGameplayEntity entity in _entities)
                allEntities.Add(entity);

            return allEntities;
        }

        public IReadOnlyCollection<IGameplayEntity> GetActiveEntities()
        {
            RemoveInvalidEntities();

            List<IGameplayEntity> activeEntities = new List<IGameplayEntity>();

            foreach (IGameplayEntity entity in _entities)
            {
                if (entity.IsGameplayActive)
                    activeEntities.Add(entity);
            }

            return activeEntities;
        }

        private void OnEntityActivityChanged()
        {
            RemoveInvalidEntities();
            ActiveEntitiesChanged?.Invoke();
        }

        private void RemoveInvalidEntities()
        {
            _entities.RemoveWhere(entity => entity == null || entity.IsValid == false);
        }
    }
}