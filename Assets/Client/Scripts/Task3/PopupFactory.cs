using UnityEngine;

namespace Client.Scripts.Task3
{
    public class PopupFactory
    {
        private readonly PopupView _popupPrefab;
        private readonly PopupButtonView _buttonPrefab;

        public PopupFactory(PopupView popupPrefab, PopupButtonView buttonPrefab)
        {
            _popupPrefab = popupPrefab;
            _buttonPrefab = buttonPrefab;
        }

        public PopupPresenter CreatePopup(PopupData data, Transform parent)
        {
            PopupView popupView = Object.Instantiate(_popupPrefab, parent);

            return new PopupPresenter(
                data,
                popupView,
                this
            );
        }

        public PopupButtonView CreateButton(PopupButtonData data, Transform parent)
        {
            PopupButtonView buttonView = Object.Instantiate(_buttonPrefab, parent);
            buttonView.SetText(data.Text);

            return buttonView;
        }
    }
}