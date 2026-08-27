using System;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    /// <summary>
    /// Interaction logic for SignIn.xaml
    /// </summary>
    public partial class SignIn : Window
    {
        public SignIn()
        {
            InitializeComponent();
            var viewModel = new SignInViewModel();
            DataContext = viewModel;
            viewModel.SuccLog += viewModel_login;
            UsernameBox.TextChanged += (s,e) =>
            UsernamePlaceholder.Visibility = string.IsNullOrEmpty(UsernameBox.Text) ? Visibility.Visible : Visibility.Collapsed;

        }
        public void viewModel_login(object sender, EventArgs e)
        {

            ImageEditor image = new ImageEditor();
            image.Show();
            this.Close();
        }


        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is SignInViewModel vm)
            {
                vm.Password = ((Telerik.Windows.Controls.RadPasswordBox)sender).Password;
            }
        }
    }
}
