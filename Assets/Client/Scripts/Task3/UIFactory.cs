using UnityEngine;

namespace Client.Scripts.Task3
{
    public class UIFactory
    {
        private readonly PopupButtonView _popupButtonPrefab;

        public UIFactory(PopupButtonView popupButtonPrefab)
        {
            _popupButtonPrefab = popupButtonPrefab;
        }

        public PopupButtonView CreatePopupButton(PopupButtonData data, Transform parent)
        {
            // In a real project prefab can be received from PrefabRegistry, Addressables or other storage.
            PopupButtonView buttonView = Object.Instantiate(_popupButtonPrefab, parent);
            buttonView.SetText(data.Text);

            return buttonView;
        }
    }
    
    
}