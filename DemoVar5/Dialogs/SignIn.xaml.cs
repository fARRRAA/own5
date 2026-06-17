using DemoVar5.Database;
using DemoVar5.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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

namespace DemoVar5.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для SignIn.xaml
    /// </summary>
    public partial class SignIn : Window
    {
        public SignIn()
        {
            InitializeComponent();
            LoginText.Text = "admin@mail.ru";
            PasswordText.Password = "admin";
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginText.Text;
            var password = PasswordText.Password;
            try
            {
                var user = ConnectionDb.db.User.FirstOrDefault(x => x.login == login && x.password == password);
                if (user == null)
                {
                    MessageBox.Show("неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                CurrentUser.user = user;
                var mw = new MainWindow();

                if (user.roleId == 1)
                {
                    mw.MainFrame.NavigationService.Navigate(new AdminPage());
                }
                if (user.roleId == 2)
                {
                    mw.MainFrame.NavigationService.Navigate(new ManagerPage());
                }
                if (user.roleId == 3)
                {
                    mw.MainFrame.NavigationService.Navigate(new ClientPage());
                }
                mw.Show();
                this.Close();
            }
            catch
            {

                MessageBox.Show("ошибка получения данныз попробуйте еще раз", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            var user = new User() { roleId = 4 };
            CurrentUser.user = user;
            var mw = new MainWindow();
            mw.MainFrame.NavigationService.Navigate(new GuestPage());
            
            mw.Show();
        }
    }
}
