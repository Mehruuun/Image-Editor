using System.Windows;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    public partial class SignIn : Window
    {
        public SignIn()
        {
            InitializeComponent();
            var vm = new SignInViewModel();
            DataContext = vm;
            vm.MessageRequested += message => MessageBox.Show(this, message);
            vm.LoginSucceeded += (s, e) => Open(new ImageEditor());
            vm.SignUpRequested += (s, e) => Open(new SignUp());
            UsernameBox.TextChanged += (s, e) =>
                UsernamePlaceholder.Visibility = string.IsNullOrEmpty(UsernameBox.Text) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Open(Window next)
        {
            next.Show();
            Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignInViewModel vm)
                vm.Password = ((Telerik.Windows.Controls.RadPasswordBox)sender).Password;
        }
    }
}
