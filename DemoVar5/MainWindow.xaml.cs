using DemoVar5.Database;
using DemoVar5.Dialogs;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoVar5
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            if (CurrentUser.user.roleId == 4)
            {
                RoleText.Text="Гость";
            }
            else
            {
                RoleText.Text= $"{CurrentUser.user.fullName} ({CurrentUser.user.Role.name})";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var login = new SignIn();
            login.Show();
            Close();
        }
    }
}
