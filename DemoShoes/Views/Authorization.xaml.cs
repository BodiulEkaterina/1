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

namespace DemoShoes.Views
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        public Authorization()
        {
            InitializeComponent();

            try
            {
                App.DB = new Model.DBShoes();
                MessageBox.Show("Подключение к БД состоялось успешно", "Соединение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show("Подключение к БД НЕ состоялось", "Соединение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            App.Current.Shutdown();
        }

        private void btn_Guest_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            this.Hide();
            Views.Catalog catalog = new Catalog();
            catalog.ShowDialog();
            this.Show();
        }

        private void btn_Log_Click(object sender, RoutedEventArgs e)
        {
            string login = tb_Login.Text;
            string password = tb_Password.Text;

            App.CurrentUser = App.DB.T_User.Where(u => u.Login == login && u.Password == password).FirstOrDefault();
            if (App.CurrentUser != null)
            {
                MessageBox.Show("Добрый день! " + App.CurrentUser.UserName + ". Ваша роль: " + App.CurrentUser.T_Role.Role, "Доступ", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Hide();
                Views.Catalog catalog = new Catalog();
                catalog.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Пользователь не найден!", "Доступ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
