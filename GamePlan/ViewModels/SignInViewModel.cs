using System;
using System.Windows.Input;
using Microsoft.Maui.Graphics;
using GamePlan.Helpers;
using GamePlan.Services;

namespace GamePlan.ViewModels
{
    public class SignInViewModel : ViewModelBase
    {
        private readonly DBMokup _db;
        private string _userName = string.Empty;
        private string _userPassword = string.Empty;
        private string _loginMessage = string.Empty;
        private bool _signInMessageVisible;
        private Color _signInMessageColor = Colors.Transparent;
        private bool _entryAsPassword;
        private string _passwordIconCode;

        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                    (SignInCommand as Command)?.ChangeCanExecute();
                }
            }
        }

        public string UserPassword
        {
            get => _userPassword;
            set
            {
                if (_userPassword != value)
                {
                    _userPassword = value;
                    OnPropertyChanged();
                    (SignInCommand as Command)?.ChangeCanExecute();
                }
            }
        }

        public bool IsSignInButtonEnabled => !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(UserPassword);

        public string LoginMessage
        {
            get => _loginMessage;
            set { if (_loginMessage != value) { _loginMessage = value; OnPropertyChanged(); } }
        }

        public bool SignInMessageVisible
        {
            get => _signInMessageVisible;
            set { if (_signInMessageVisible != value) { _signInMessageVisible = value; OnPropertyChanged(); } }
        }

        public Color SignInMessageColor
        {
            get => _signInMessageColor;
            set { if (_signInMessageColor != value) { _signInMessageColor = value; OnPropertyChanged(); } }
        }

        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set { if (_entryAsPassword != value) { _entryAsPassword = value; OnPropertyChanged(); } }
        }

        public string PasswordIconCode
        {
            get => _passwordIconCode;
            set { if (_passwordIconCode != value) { _passwordIconCode = value; OnPropertyChanged(); } }
        }

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }

        public SignInViewModel()
        {
            _db = new DBMokup();
            _entryAsPassword = true;
            _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
            _signInMessageVisible = false;
            _loginMessage = string.Empty;

            ShowPasswordCommand = new Command(TogglePassword);
            SignInCommand = new Command(SignIn, CanSignIn);
        }

        private void TogglePassword()
        {
            EntryAsPassword = !EntryAsPassword;
            PasswordIconCode = EntryAsPassword ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;
        }

        private bool CanSignIn()
        {
            return !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(UserPassword);
        }

        private async void SignIn()
        {
            SignInMessageVisible = true;
            if (_db.IsExist(UserName, UserPassword))
            {
                LoginMessage = "התחברות הצליחה";
                SignInMessageColor = Colors.Green;
                App.Current.MainPage = new GamePlan.Views.MainPage(); 
            }
            else
            {
                LoginMessage = "שם משתמש או סיסמה שגויים";
                SignInMessageColor = Colors.Red;
            }
        }
    }
}
