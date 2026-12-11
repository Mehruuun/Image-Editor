using System;
using System.Linq;
using System.Windows.Input;
using WpfApp1.Interfaces;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    internal class SignInViewModel
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";

        public ICommand LoginCommand { get; }
        public ICommand GoToSignUpCommand { get; }

        public event EventHandler? LoginSucceeded;
        public event EventHandler? SignUpRequested;
        public event Action<string>? MessageRequested;

        public SignInViewModel()
        {
            LoginCommand = new RelayCommand(Login);
            GoToSignUpCommand = new RelayCommand(_ => SignUpRequested?.Invoke(this, EventArgs.Empty));
        }

        private void Login(object parameter)
        {
            try
            {
                using var context = new AppDbContext();
                var name = (UserName ?? "").Trim();
                var user = context.Users.FirstOrDefault(u => u.username == name);
                if (user != null && PasswordHasher.Verify(Password ?? "", user.password))
                    LoginSucceeded?.Invoke(this, EventArgs.Empty);
                else
                    MessageRequested?.Invoke("نام کاربری یا رمز عبور اشتباه است");
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke($"خطا در ورود: {ex.Message}");
            }
        }
    }
}
