using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Client.Scripts.Task4
{
    public class CharactersView : MonoBehaviour
    {
        [SerializeField] private List<Transform> _characterTransforms = new();
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _updateInterval = 0.25f;

        private readonly List<Character> _characters = new();

        private float _timer;

        private void Awake()
        {
            if (_text == null)
                _text = GetComponent<TMP_Text>();

            CacheCharacters();
        }

        private void OnValidate()
        {
            if (_updateInterval < 0f)
                _updateInterval = 0f;
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer < _updateInterval)
                return;

            _timer = 0f;
            UpdateView();
        }

        public void RefreshCharacters()
        {
            CacheCharacters();
            UpdateView();
        }

        private void CacheCharacters()
        {
            _characters.Clear();

            foreach (Transform characterTransform in _characterTransforms)
            {
                if (characterTransform == null)
                    continue;

                if (characterTransform.TryGetComponent(out Character character))
                    _characters.Add(character);
            }
        }

        private void UpdateView()
        {
            if (_text == null)
                return;

            float totalValue = 0f;
            int charactersCount = 0;

            foreach (Character character in _characters)
            {
                if (character == null)
                    continue;

                totalValue += character.Value;
                charactersCount++;
            }

            float averageValue = charactersCount > 0
                ? totalValue / charactersCount
                : 0f;

            _text.text = $"Characters: {charactersCount} Avg value: {averageValue:F2}";
        }
    }
}