using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Client.Scripts.Task4
{
    public class CharactersView : MonoBehaviour
    {
        private const int MinUpdateFrameInterval = 1;

        [SerializeField] private List<Transform> _characterTransforms = new();
        [SerializeField] private TMP_Text _text;
        [SerializeField] private int _updateFrameInterval = 10;

        private readonly List<Character> _characters = new();

        private int _framesToNextUpdate;

        private void Awake()
        {
            if (_text == null)
                _text = GetComponent<TMP_Text>();

            if (_text == null)
            {
                Debug.LogError($"{nameof(CharactersView)} requires {nameof(TMP_Text)} component.", this);
                enabled = false;
                return;
            }

            SetDefaultText();
            CacheCharacters();
            UpdateView();
        }

        private void OnValidate()
        {
            if (_updateFrameInterval < MinUpdateFrameInterval)
                _updateFrameInterval = MinUpdateFrameInterval;
        }

        private void Update()
        {
            _framesToNextUpdate++;

            if (_framesToNextUpdate < _updateFrameInterval)
                return;

            _framesToNextUpdate = 0;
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

            for (int i = _characterTransforms.Count - 1; i >= 0; i--)
            {
                Transform characterTransform = _characterTransforms[i];

                if (characterTransform == null)
                {
                    _characterTransforms.RemoveAt(i);
                    continue;
                }

                if (characterTransform.TryGetComponent(out Character character))
                    _characters.Add(character);
            }
        }

        private void UpdateView()
        {
            float totalValue = 0f;
            int charactersCount = 0;

            for (int i = _characters.Count - 1; i >= 0; i--)
            {
                Character character = _characters[i];

                if (character == null)
                {
                    _characters.RemoveAt(i);
                    continue;
                }

                totalValue += character.Value;
                charactersCount++;
            }

            float averageValue = charactersCount > 0
                ? totalValue / charactersCount
                : 0f;

            _text.text = FormatText(charactersCount, averageValue);
        }

        private void SetDefaultText()
        {
            _text.text = FormatText(0, 0f);
        }

        private string FormatText(int charactersCount, float averageValue)
        {
            return $"Characters: {charactersCount} Avg value: {averageValue:F2}";
        }
    }
}