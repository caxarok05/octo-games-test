using System;
using UnityEngine;

namespace Client.Scripts.Task5
{
    public class GameplayEntity : MonoBehaviour, IGameplayEntity
    {
        public event Action ActivityChanged;

        [SerializeField] private bool _isGameplayActive = true;

        public bool IsValid => this != null;

        public bool IsGameplayActive => IsValid && _isGameplayActive && isActiveAndEnabled;

        private void OnEnable()
        {
            ActivityChanged?.Invoke();
        }

        private void OnDisable()
        {
            ActivityChanged?.Invoke();
        }

        private void OnDestroy()
        {
            ActivityChanged?.Invoke();
        }

        public void SetGameplayActive(bool value)
        {
            if (_isGameplayActive == value)
                return;

            _isGameplayActive = value;
            ActivityChanged?.Invoke();
        }
    }
}