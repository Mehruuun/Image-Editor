using System.Windows;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    public partial class SignUp : Window
    {
        public SignUp()
        {
            InitializeComponent();
            var vm = new SignUpViewModel();
            DataContext = vm;
            vm.MessageRequested += message => MessageBox.Show(this, message);
            vm.SignInRequested += (s, e) =>
            {
                new SignIn().Show();
                Close();
            };
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignUpViewModel vm)
                vm.Password = ((Telerik.Windows.Controls.RadPasswordBox)sender).Password;
        }

        private void ConfirmPass_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignUpViewModel vm)
                vm.ConfirmPassword = ((Telerik.Windows.Controls.RadPasswordBox)sender).Password;
        }
    }
}
