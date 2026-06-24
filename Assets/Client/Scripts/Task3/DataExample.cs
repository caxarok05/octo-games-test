using System;
using System.Collections.Generic;

namespace Client.Scripts.Task3
{
    public class DataExample
    {
        public string Title { get; }
        public string Body { get; }
        public IReadOnlyList<PopupButtonData> Buttons { get; }

        public DataExample(string title, string body, IReadOnlyList<PopupButtonData> buttons)
        {
            Title = title;
            Body = body;
            Buttons = buttons;
        }
    }

    public class PopupButtonData
    {
        public string Text { get; }
        public Action Callback { get; }

        public PopupButtonData(string text, Action callback)
        {
            Text = text;
            Callback = callback;
        }
    }
}