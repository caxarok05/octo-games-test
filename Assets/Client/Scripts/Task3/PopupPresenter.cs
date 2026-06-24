using System;
using System.Collections.Generic;

namespace Client.Scripts.Task3
{
    public class PopupPresenter : IDisposable
    {
        private const int MinButtonsAmount = 1;
        private const int MaxButtonsAmount = 5;

        private readonly PopupData _data;
        private readonly PopupView _view;
        private readonly PopupFactory _popupFactory;

        private readonly List<PopupButtonView> _buttonViews = new();
        private readonly List<Action> _buttonHandlers = new();

        public PopupPresenter(
            PopupData data,
            PopupView view,
            PopupFactory popupFactory)
        {
            _data = data;
            _view = view;
            _popupFactory = popupFactory;
        }

        public void Initialize()
        {
            ValidateData();
            ClearCreatedButtons();

            _view.SetTitle(_data.Title);
            _view.SetBody(_data.Body);

            CreateButtons();

            _view.SetButtons(_buttonViews);
            _view.Show();
        }

        public void Dispose()
        {
            ClearCreatedButtons();
            _view.Hide();
        }

        private void CreateButtons()
        {
            foreach (PopupButtonData buttonData in _data.Buttons)
            {
                PopupButtonView buttonView = _popupFactory.CreateButton(
                    buttonData,
                    _view.ButtonsContainer
                );

                Action handler = () => OnButtonClicked(buttonData);

                buttonView.Clicked += handler;

                _buttonViews.Add(buttonView);
                _buttonHandlers.Add(handler);
            }
        }

        private void ClearCreatedButtons()
        {
            for (int i = 0; i < _buttonViews.Count; i++)
                _buttonViews[i].Clicked -= _buttonHandlers[i];

            _view.ClearButtons();

            _buttonViews.Clear();
            _buttonHandlers.Clear();
        }

        private void OnButtonClicked(PopupButtonData buttonData)
        {
            buttonData.Callback?.Invoke();
            Dispose();
        }

        private void ValidateData()
        {
            if (_data == null)
                throw new ArgumentNullException(nameof(_data));

            if (_data.Buttons == null)
                throw new ArgumentException("Popup buttons cannot be null.");

            if (_data.Buttons.Count < MinButtonsAmount || _data.Buttons.Count > MaxButtonsAmount)
            {
                throw new ArgumentException(
                    $"Popup must contain from {MinButtonsAmount} to {MaxButtonsAmount} buttons."
                );
            }
        }
    }
}