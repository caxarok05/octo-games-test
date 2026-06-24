using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Client.Scripts.Task3
{
    public class PopupView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _bodyText;
        [SerializeField] private Transform _buttonsContainer;

        private readonly List<PopupButtonView> _buttons = new();

        public Transform ButtonsContainer => _buttonsContainer;

        public void SetTitle(string title)
        {
            _titleText.text = title;
        }

        public void SetBody(string body)
        {
            _bodyText.text = body;
        }

        public void SetButtons(IEnumerable<PopupButtonView> buttons)
        {
            _buttons.Clear();

            foreach (PopupButtonView button in buttons)
                _buttons.Add(button);
        }

        public void ClearButtons()
        {
            foreach (PopupButtonView button in _buttons)
            {
                if (button != null)
                    Destroy(button.gameObject);
            }

            _buttons.Clear();
        }

        public void Show()
        {
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }

        public void Hide()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }
    }
}