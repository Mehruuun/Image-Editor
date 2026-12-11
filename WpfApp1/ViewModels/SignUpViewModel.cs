using System;
using System.Linq;
using System.Windows.Input;
using WpfApp1.Interfaces;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.ViewModels
{
    public class SignUpViewModel
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";

        public ICommand CreateAccCommand { get; }
        public ICommand GoToSignInCommand { get; }

        public event EventHandler? SignInRequested;
        public event Action<string>? MessageRequested;

        public SignUpViewModel()
        {
            CreateAccCommand = new RelayCommand(CreateAcc);
            GoToSignInCommand = new RelayCommand(_ => SignInRequested?.Invoke(this, EventArgs.Empty));
        }

        private void CreateAcc(object parameter)
        {
            var name = (UserName ?? "").Trim();
            if (name.Length == 0 || string.IsNullOrWhiteSpace(Password))
            {
                MessageRequested?.Invoke("نام کاربری و رمز عبور را وارد کنید");
                return;
            }
            if (Password != ConfirmPassword)
            {
                MessageRequested?.Invoke("رمز عبور مطابقت ندارد");
                return;
            }

            try
            {
                using var context = new AppDbContext();
                if (context.Users.Any(u => u.username == name))
                {
                    MessageRequested?.Invoke("این نام کاربری قبلاً ثبت شده است");
                    return;
                }
                context.Users.Add(new UserInfo { username = name, password = PasswordHasher.Hash(Password) });
                context.SaveChanges();
                SignInRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke($"خطا در ثبت‌نام: {ex.Message}");
            }
        }
    }
}
