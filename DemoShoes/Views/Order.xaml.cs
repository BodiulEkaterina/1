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
using System.Windows.Shapes;

namespace DemoShoes.Views
{
    /// <summary>
    /// Логика взаимодействия для Order.xaml
    /// </summary>
    public partial class Order : Window
    {
        public Order()
        {
            InitializeComponent();
            //Доступность элементов интерфейса от роли
            btn_Add_Order.Visibility = btn_Delete_Order.Visibility = Visibility.Visible;
            if (App.CurrentUser.IDRole == 2)     //Менеджер
            {
                btn_Add_Order.Visibility = btn_Delete_Order.Visibility = Visibility.Collapsed;
            }
            GetShowOrders();
        }

        /// Получить из БД и отобразить в таблице данные о всех заказах
        public void GetShowOrders()
        {
            //Получить все заказы из БД
            List<Model.T_Order> orders = App.DB.T_Order.ToList();
            //Перенести данные в таблицу интерфейса 
            lb_Orders.ItemsSource = orders;
        }

        /// Выбор заказа для редактирования
        private void lb_Orders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (App.CurrentUser != null && App.CurrentUser.IDRole == 1)  //Редактирование возможно только для администратора
            {
                //Выбранный заказ из списка
                Model.T_Order order = (Model.T_Order)lb_Orders.SelectedItem;
                if (order != null)  //Точно выбрали?
                {
                    //Передаем на редактирвоание этот заказ
                    EditOrder editOrder = new EditOrder(2, order);  //2-редактирование
                    this.Hide();
                    if (editOrder.ShowDialog() == true)     //Успешное редактирование
                    {
                        GetShowOrders();
                    }
                    this.ShowDialog();
                }
            }
        }

        /// Перейти в окно добавления заказа
        private void btn_Add_Order_Click(object sender, RoutedEventArgs e)
        {
            EditOrder editOrder = new EditOrder(1, null);  //1-добавление пустого
            this.Hide();
            if (editOrder.ShowDialog() == true)     //Успешное добавление
            {
                GetShowOrders();
            }
            this.ShowDialog();
        }

        /// Удалить выбранный заказ
        private void btn_Delete_Order_Click(object sender, RoutedEventArgs e)
        {
            //Получить ссылку на удаляемый объект
            Model.T_Order order = (Model.T_Order)lb_Orders.SelectedItem;
            if (order != null)       //Заказ выбран?
            {
                //Получить список всех записей, в которые входит ID удаляемого заказа
                List<Model.T_OrderTovar> orderProducts = App.DB.T_OrderTovar.Where(op => op.IDOrder == order.IDOrder).ToList();
                if (orderProducts != null) //Список не пустой?
                {
                    //Сразу удалить все записи, в которых присутствует выбранный заказ
                    App.DB.T_OrderTovar.RemoveRange(orderProducts);
                    //Разрушить ссылку на связанную таьлицу для этого закааза
                    order.T_OrderTovar = null;
                }
                App.DB.T_Order.Remove(order);     //Удалить объект из виртиуальной таблиицы
                //Обязательное для всех - обновить БД
                try
                {
                    App.DB.SaveChanges();       //обновить БД
                    MessageBox.Show("Удаление успешно", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Удаление с ошибкой " + ex, "Удаление", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Не выбран заказ для удаления ", "Удаление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
