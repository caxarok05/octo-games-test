using System;
using UnityEngine;

namespace Client.Scripts.task5
{
    public class GameplayEntity : MonoBehaviour, IGameplayEntity
    {
        public event Action ActivityChanged;

        [SerializeField] private bool _isGameplayActive = true;

        public bool IsValid => this != null;

        public bool IsGameplayActive => IsValid && _isGameplayActive && isActiveAndEnabled;

        public void SetGameplayActive(bool value)
        {
            if (_isGameplayActive == value)
                return;

            _isGameplayActive = value;
            ActivityChanged?.Invoke();
        }
    }
}