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
using Test931.DBModel;

namespace Test931.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void enter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(login.Text) || string.IsNullOrEmpty(password.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка входа",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                var userObj = ConnectionClass.Test931Entities.Logins
                    .FirstOrDefault(x => x.Login == login.Text.Trim() && x.Password == password.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    CurrentUser.User = userObj;

                    NavigationService.Navigate(new ProductsPage());
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка подключения к бд: {ex.Message} ", "Уведомление",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void registration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }
    }
}
