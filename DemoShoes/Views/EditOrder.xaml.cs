using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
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

namespace DemoShoes.Views
{
    /// <summary>
    /// Логика взаимодействия для EditOrder.xaml
    /// </summary>
    public partial class EditOrder : Window
    {
        int mode;               //Режим открытия
        Model.T_Order order;      //Переданный заказ

        public EditOrder()
        {
            InitializeComponent();
        }

        public EditOrder(int mode, Model.T_Order order)
        {
            InitializeComponent();
            //Перенесли параметры
            this.mode = mode;
            this.order = order;

            //Настройка списков
            List<Model.T_Status> statuses = App.DB.T_Status.ToList(); //Все данные из таблицы БД
            cb_Status.ItemsSource = statuses;
            cb_Status.DisplayMemberPath = "Status";
            cb_Status.SelectedValuePath = "IDStatus";
            cb_Status.SelectedIndex = 0;

            List<Model.T_AddressPoint> points = App.DB.T_AddressPoint.ToList(); //Все данные из таблицы БД
            cb_Address.ItemsSource = points;
            cb_Address.DisplayMemberPath = "AddressPoint";
            cb_Address.SelectedValuePath = "IDAddressPoint";
            cb_Address.SelectedIndex = 0;

            //Подучить всех авторизованных клиентов
            List<Model.T_User> users = App.DB.T_User.Where(u => u.IDRole == 3).ToList();
            cb_Client.ItemsSource = users;
            cb_Client.DisplayMemberPath = "UserName";
            cb_Client.SelectedValuePath = "IDUser";
            cb_Client.SelectedIndex = 0;

            //Отображение данных о заказе
            if (mode == 1)       //Добавление заказа
            {
                title.Text = "Добавление заказа";
                cb_Status.SelectedIndex = 1; 
                cb_Status.IsEnabled = false;
            }
            else            //Редактирование заказа
            {
                title.Text = "Редактирование заказа";
                tb_Code.IsEnabled = false;
                tb_Code.Text = order.Code.ToString();
                cb_Status.SelectedValue = order.IDStatus;
                cb_Address.SelectedValue = order.IDAddressPoint;
                tb_OrderDate.SelectedDate = order.OrderDate;
                tb_DeliveryDate.SelectedDate = order.DeliveryDate;
                var client = users.FirstOrDefault(u => u.IDUser == order.IDUser);
                if (client != null)
                {
                    cb_Client.SelectedItem = client;
                }

            }
        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btn_Fixed_Click(object sender, RoutedEventArgs e)
        {
            // Проверка ввода кода заказа
            if (string.IsNullOrWhiteSpace(tb_Code.Text))
            {
                MessageBox.Show("Введите код заказа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int code;
            if (!int.TryParse(tb_Code.Text, out code))
            {
                MessageBox.Show("Код заказа должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка выбора даты заказа
            if (tb_OrderDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка выбора даты доставки
            if (tb_DeliveryDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату доставки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка, что дата доставки не раньше даты заказа
            if (tb_DeliveryDate.SelectedDate < tb_OrderDate.SelectedDate)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка выбора пункта выдачи
            if (cb_Address.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка выбора клиента
            if (cb_Client.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (mode == 1)     //Добавление заказа
            {
                // Проверка уникальности кода
                Model.T_Order searchOrder = App.DB.T_Order.Where(c => c.Code == code).FirstOrDefault();
                if (searchOrder != null)
                {
                    MessageBox.Show("Такой код заказа уже существует.", "Добавление заказа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                order = new Model.T_Order();      //Создали пустой объект
                order.Code = code;
                App.DB.T_Order.Add(order);    //Добавить новый заказ в виртуальную таблицу
            }

            //Общее для добавления и редактирования
            order.OrderDate = (DateTime)tb_OrderDate.SelectedDate;
            order.DeliveryDate = (DateTime)tb_DeliveryDate.SelectedDate;
            order.IDAddressPoint = (int)cb_Address.SelectedValue;
            order.IDUser = (int)cb_Client.SelectedValue;
            order.IDStatus = (int)cb_Status.SelectedValue;

            //Обязательное для всех - обновить БД
            try
            {
                App.DB.SaveChanges();       //обновить БД
                MessageBox.Show("Заказ успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}