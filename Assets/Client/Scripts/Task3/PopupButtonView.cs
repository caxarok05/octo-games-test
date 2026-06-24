using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Task3
{
    public class PopupButtonView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _text;

        public event Action Clicked;

        private void Awake()
        {
            _button.onClick.AddListener(OnClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClicked);
        }

        public void SetText(string text)
        {
            _text.text = text;
        }

        private void OnClicked()
        {
            Clicked?.Invoke();
        }
    }
}