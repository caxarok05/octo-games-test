using System;
using System.Collections.Generic;

namespace Client.Scripts.Task3
{
    public class PopupPresenter
    {
        private const int MinButtonsAmount = 1;
        private const int MaxButtonsAmount = 5;

        private readonly DataExample _data;
        private readonly PopupView _view;
        private readonly UIFactory _uiFactory;

        private readonly List<PopupButtonView> _buttonViews = new();
        private readonly List<Action> _buttonHandlers = new();

        public PopupPresenter(
            DataExample data,
            PopupView view,
            UIFactory uiFactory)
        {
            _data = data;
            _view = view;
            _uiFactory = uiFactory;
        }

        public void Initialize()
        {
            ValidateData();

            _view.SetTitle(_data.Title);
            _view.SetBody(_data.Body);

            CreateButtons();

            _view.SetButtons(_buttonViews);
            _view.Show();
        }

        public void Dispose()
        {
            for (int i = 0; i < _buttonViews.Count; i++)
                _buttonViews[i].Clicked -= _buttonHandlers[i];

            _view.ClearButtons();
            _view.Hide();

            _buttonViews.Clear();
            _buttonHandlers.Clear();
        }

        private void CreateButtons()
        {
            foreach (PopupButtonData buttonData in _data.Buttons)
            {
                PopupButtonView buttonView = _uiFactory.CreatePopupButton(
                    buttonData,
                    _view.ButtonsContainer
                );

                Action handler = () => OnButtonClicked(buttonData);

                buttonView.Clicked += handler;

                _buttonViews.Add(buttonView);
                _buttonHandlers.Add(handler);
            }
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