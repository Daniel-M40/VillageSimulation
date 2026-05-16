using System;
using UI_Toolkit.Enum;

namespace UI_Toolkit
{
    public interface IUnityUI
    {
        //Event fired when we want to open a new UI screen
        public event Action<EGameUIState> OnContinue;

        //Event fired when we exit from the UI
        public event Action<EGameUIState> OnExit;
        public void ExitBtnClicked();

        public void Show();

        public void Hide();
    }
}