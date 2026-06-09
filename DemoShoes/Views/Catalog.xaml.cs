using DemoShoes.Model;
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
    /// Логика взаимодействия для Catalog.xaml
    /// </summary>
    public partial class Catalog : Window
    {
        public Catalog()
        {
            InitializeComponent();
            sp_Filter.Visibility = Visibility.Collapsed;
            btn_Add.Visibility = btn_Del.Visibility = btn_Order.Visibility = Visibility.Collapsed;

            if (App.CurrentUser != null)
            {
                tb_Name.Text = App.CurrentUser.UserName;

                switch (App.CurrentUser.IDRole)
                {
                    case 1: //администратор
                        sp_Filter.Visibility = Visibility.Visible;
                        btn_Add.Visibility = btn_Del.Visibility = btn_Order.Visibility = Visibility.Visible;
                        break;

                    case 2: //менеджер
                        sp_Filter.Visibility = btn_Order.Visibility = Visibility.Visible;
                        btn_Add.Visibility = btn_Del.Visibility = Visibility.Collapsed;
                        break;
                }
                // combobox поставщиков
                List<Model.T_Supplier> supplier = App.DB.T_Supplier.ToList();
                Model.T_Supplier allsupplier = new Model.T_Supplier();

                allsupplier.IDSupplier = 0;
                allsupplier.Supplier = "Все поставщики";
                supplier.Insert(0, allsupplier);

                cb_Supplier.ItemsSource = supplier;
                cb_Supplier.DisplayMemberPath = "Supplier";
                cb_Supplier.SelectedValuePath = "IDSupplier";
                cb_Supplier.SelectedIndex = 0;
            }

            ShowTovar();
        }

        private void ShowTovar()
        {
            List<Model.T_Tovar> tovar = App.DB.T_Tovar.ToList();

            if (App.CurrentUser != null)
            {
                string search = tb_Search.Text; //поиск через ввод данных
                if (search.Length > 0)
                {
                    tovar = tovar.Where(tov => tov.T_Category.Category.Contains(search)
                        || tov.T_TovarName.TovarName.Contains(search)
                        || tov.Description.Contains(search)
                        || tov.T_Manufacturer.Manufacturer.Contains(search)
                        || tov.T_Supplier.Supplier.Contains(search)).ToList();
                }

                if ((int)cb_Supplier.SelectedValue > 0) //поиск по поставщику
                {
                    tovar = tovar.Where(tov => tov.IDSupplier == (int)cb_Supplier.SelectedValue).ToList();
                }

                if (rb_Asc.IsChecked == true)
                {
                    tovar = tovar.OrderBy(tov => tov.CountStock).ToList();
                }
                else
                {
                    tovar = tovar.OrderByDescending(tov => tov.CountStock).ToList();
                }
            }

            lb_Tovar.ItemsSource = tovar;
        }

        private void btn_Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void lb_Tovar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (App.CurrentUser != null && App.CurrentUser.IDRole == 1)
            {
                Model.T_Tovar product = (Model.T_Tovar)lb_Tovar.SelectedItem;
                if (product != null)
                {
                    EditTovar editProduct = new EditTovar(2, product);
                    this.Hide();
                    if (editProduct.ShowDialog() == true)
                    {
                        ShowTovar();
                    }
                    this.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Выберите редактируемый товар");
                }
            }
        }        

        private void btn_Add_Click(object sender, RoutedEventArgs e)
        {
            EditTovar editTovar = new EditTovar(1, null);
            this.Hide();
            if (editTovar.ShowDialog() == true)
            {
                ShowTovar();
            }
            this.ShowDialog();
        }

        private void btn_Del_Click(object sender, RoutedEventArgs e)
        {
            //Выбранный товар
            Model.T_Tovar product = (Model.T_Tovar)lb_Tovar.SelectedValue;
            if (product != null)       //Есть выбранный товар
            {
                //Поиск данного товара в составе заказа
                List<Model.T_OrderTovar> orderProducts = App.DB.T_OrderTovar.ToList();  //Все товары в заказах
                //Фильтровать все товары на поиск удаляемого товара
                List<Model.T_OrderTovar> search = orderProducts.Where(orderPr => orderPr.IDTovar == product.IDTovar).ToList();
                if (search.Count > 0)    //Нашелся товара в заказах
                {
                    MessageBox.Show("Нельзя удалить товар, который есть в заказах", "Удаление", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else
                {
                    //Удалить из виртуальной таблицы выбранный товар
                    App.DB.T_Tovar.Remove(product);
                    try
                    {
                        App.DB.SaveChanges();   //Фиксация изменений в БД
                        MessageBox.Show("Товар удален", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                        ShowTovar();          //Отобразить изменения
                    }
                    catch
                    {
                        MessageBox.Show("При удалении данных возникла ошибка", "Удаление", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Товар для удаления не выбран", "Удаление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btn_Order_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            Order order = new Order();
            order.ShowDialog();
            this.ShowDialog();
        }

        private void tb_Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            ShowTovar();
        }

        private void cb_Supplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowTovar();
        }

        private void rb_Asc_Checked(object sender, RoutedEventArgs e)
        {
            ShowTovar();
        }

        private void rb_Desc_Checked(object sender, RoutedEventArgs e)
        {
            ShowTovar();
        }
    }
}
