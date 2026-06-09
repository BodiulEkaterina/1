using DemoShoes.Model;
using Microsoft.Win32;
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
using System.Xml.Linq;

namespace DemoShoes.Views
{
    /// <summary>
    /// Логика взаимодействия для EditTovar.xaml
    /// </summary>
    public partial class EditTovar : Window
    {
        int mode;
        Model.T_Tovar tovar;

        public EditTovar()
        {
            InitializeComponent();
        }

        public EditTovar(int mode, Model.T_Tovar tovar)
        {
            InitializeComponent();
            this.mode = mode;
            this.tovar = tovar;

            //наименование
            List<Model.T_TovarName> tovarName = App.DB.T_TovarName.ToList();
            cb_TovarName.ItemsSource = tovarName;
            cb_TovarName.DisplayMemberPath = "TovarName";
            cb_TovarName.SelectedValuePath = "IDTovarName";
            cb_TovarName.SelectedIndex = 0;

            //категория
            List<Model.T_Category> category = App.DB.T_Category.ToList();
            cb_Category.ItemsSource = category;
            cb_Category.DisplayMemberPath = "Category";
            cb_Category.SelectedValuePath = "IDCategory";
            cb_Category.SelectedIndex = 0;

            //производитель
            List<Model.T_Manufacturer> manufacturer = App.DB.T_Manufacturer.ToList();
            cb_Manufacture.ItemsSource = manufacturer;
            cb_Manufacture.DisplayMemberPath = "Manufacturer";
            cb_Manufacture.SelectedValuePath = "IDManufacturer";
            cb_Manufacture.SelectedIndex = 0;

            //поставщик
            List<Model.T_Supplier> postavschik = App.DB.T_Supplier.ToList();
            cb_Supplier.ItemsSource = postavschik;
            cb_Supplier.DisplayMemberPath = "Supplier";
            cb_Supplier.SelectedValuePath = "IDSupplier";
            cb_Supplier.SelectedIndex = 0;

            //единица измерения
            List<Model.T_Unit> unit = App.DB.T_Unit.ToList();
            cb_Unit.ItemsSource = unit;
            cb_Unit.DisplayMemberPath = "Unit";
            cb_Unit.SelectedValuePath = "IDUnit";
            cb_Unit.SelectedIndex = 0;

            if (mode == 1)
            {
                tb_Caption.Text = "Добавление товара";
                btn_Photo.Content = "Добавить фото";
                tb_ID.Visibility = Visibility.Collapsed;
                tb_ID_Text.Visibility = Visibility.Collapsed;

                cb_Supplier.SelectedIndex = 0;
                cb_Category.SelectedIndex = 0;
                cb_Manufacture.SelectedIndex = 0;
                cb_TovarName.SelectedIndex = 0;
                cb_Unit.SelectedIndex = 0;
            }
            else // mode != 1 (редактирование)
            {
                tb_Caption.Text = "Редактирование товара";
                btn_Photo.Content = "Изменить фото";
                tb_ID.IsEnabled = false;
                tb_ID_Text.IsEnabled = false;

                // Загрузить фото из папки images
                try
                {
                    string imagesPath = Environment.CurrentDirectory + @"/images/";
                    string photoPath = "";

                    if (string.IsNullOrEmpty(tovar.Photo))
                    {
                        photoPath = imagesPath + "picture.png";
                    }
                    else
                    {
                        photoPath = imagesPath + tovar.Photo;
                    }

                    if (System.IO.File.Exists(photoPath))
                    {
                        image_Photo.Source = new BitmapImage(new Uri(photoPath));
                    }
                    else
                    {
                        // Заглушка, если файла нет
                        image_Photo.Source = new BitmapImage(new Uri(imagesPath + "picture.png"));
                    }
                }
                catch (Exception)
                {
                    // Если ошибка, ставим заглушку
                    string imagesPath = Environment.CurrentDirectory + @"/images/";
                    image_Photo.Source = new BitmapImage(new Uri(imagesPath + "picture.png"));
                }

                // Передача данных в интерфейсе
                tb_ID.Text = tovar.IDTovar.ToString();
                tb_Price.Text = tovar.Price.ToString();
                tb_Discount.Text = tovar.Discount.ToString();
                tb_Description.Text = tovar.Description.ToString();
                tb_CountStock.Text = tovar.CountStock.ToString();

                cb_TovarName.SelectedValue = tovar.IDTovarName;
                cb_Unit.SelectedValue = tovar.IDUnit;
                cb_Supplier.SelectedValue = tovar.IDSupplier;
                cb_Manufacture.SelectedValue = tovar.IDManufacturer;
                cb_Category.SelectedValue = tovar.IDCategory;
            }
        }

        private string CreateArticle()
        {
            Random random = new Random();
            string art = "";        //Сначала пустая
            for (int i = 0; i < 6; i++) //Сгенерировать 6 случайных символов
            {
                int d = random.Next(0, 2);  //0 для буквы, 1 для цифры
                //Случайный символ или цифра добавляется к строке артикля
                art += (d == 0) ? (char)random.Next('A', 'Z' + 1) : (char)random.Next('0', '9' + 1);
            }
            return art;
        }

        private void btn_Back_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;  //Без сохранения
            this.Close();
        }

        private void btn_Photo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image files (*.jpg)|*.jpg|All Files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                image_Photo.Source = new BitmapImage(new Uri(dlg.FileName));
            }
        }

        private void btn_Fixed_Click(object sender, RoutedEventArgs e)
        {
            // Контроль над количеством и ценой
            int count = 0;
            double price = 0;

            try
            {
                count = int.Parse(tb_CountStock.Text);
                if (count < 0) throw new Exception("Вы ввели отрицательное количество");
            }
            catch (FormatException)
            {
                MessageBox.Show("Вы ввели не число в поле 'Количество'", "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                price = double.Parse(tb_Price.Text);
                if (price < 0) throw new Exception("Вы ввели отрицательную цену");
            }
            catch (FormatException)
            {
                MessageBox.Show("Вы ввели не число в поле 'Цена'", "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка скидки
            int discount = 0;
            if (!string.IsNullOrEmpty(tb_Discount.Text))
            {
                try
                {
                    discount = int.Parse(tb_Discount.Text);
                    if (discount < 0 || discount > 100) throw new Exception("Скидка должна быть от 0 до 100");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Вы ввели не число в поле 'Скидка'", "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Контроль ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            // Обработка фото
            string photoFileName = null;

            if (image_Photo.Source != null && image_Photo.Source is BitmapImage bitmapImage)
            {
                string fullPath = bitmapImage.UriSource?.OriginalString;
                if (!string.IsNullOrEmpty(fullPath))
                {
                    // Проверяем, это новое фото или существующее
                    string imagesPath = Environment.CurrentDirectory + @"/images/";

                    // Если это не файл из папки images (пользователь выбрал новое фото)
                    if (!fullPath.Contains("/images/"))
                    {
                        // Генерируем уникальное имя файла
                        photoFileName = Guid.NewGuid().ToString() + ".jpg";
                        string targetPath = imagesPath + photoFileName;

                        try
                        {
                            // Создаём папку images если её нет
                            if (!System.IO.Directory.Exists(imagesPath))
                            {
                                System.IO.Directory.CreateDirectory(imagesPath);
                            }

                            // Копируем файл
                            System.IO.File.Copy(fullPath, targetPath, true);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка копирования фото: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            photoFileName = null;
                        }
                    }
                    else
                    {
                        // Фото уже из папки images, извлекаем только имя файла
                        photoFileName = System.IO.Path.GetFileName(fullPath);
                    }
                }
            }

            if (mode == 1) // Добавление
            {
                // СОЗДАЁМ НОВЫЙ ОБЪЕКТ, если его нет
                if (tovar == null)
                {
                    tovar = new Model.T_Tovar();
                }

                // Заполняем поля
                tovar.Article = CreateArticle();
                tovar.Description = tb_Description.Text;
                tovar.IDTovarName = (int)cb_TovarName.SelectedValue;
                tovar.IDCategory = (int)cb_Category.SelectedValue;
                tovar.IDSupplier = (int)cb_Supplier.SelectedValue;
                tovar.IDManufacturer = (int)cb_Manufacture.SelectedValue;
                tovar.IDUnit = (int)cb_Unit.SelectedValue;
                tovar.Price = (decimal)price;
                tovar.Discount = discount;
                tovar.CountStock = count;

                // Сохраняем имя файла фото (только имя, без пути)
                tovar.Photo = photoFileName ?? "picture.png";

                App.DB.T_Tovar.Add(tovar);
                try
                {
                    App.DB.SaveChanges();
                    MessageBox.Show("Товар успешно добавлен!", "Добавление", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления: {ex.Message}", "Добавление", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else // Редактирование
            {
                // Проверяем, что tovar не null
                if (tovar == null)
                {
                    MessageBox.Show("Ошибка: товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Заполняем поля (Article НЕ меняем!)
                tovar.Description = tb_Description.Text;
                tovar.IDTovarName = (int)cb_TovarName.SelectedValue;
                tovar.IDCategory = (int)cb_Category.SelectedValue;
                tovar.IDSupplier = (int)cb_Supplier.SelectedValue;
                tovar.IDManufacturer = (int)cb_Manufacture.SelectedValue;
                tovar.IDUnit = (int)cb_Unit.SelectedValue;
                tovar.Price = (decimal)price;
                tovar.Discount = discount;
                tovar.CountStock = count;

                // Обновляем фото, только если выбрано новое
                if (photoFileName != null)
                {
                    tovar.Photo = photoFileName;
                }

                try
                {
                    App.DB.SaveChanges();
                    MessageBox.Show("Товар успешно обновлен!", "Обновление", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}", "Обновление", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
