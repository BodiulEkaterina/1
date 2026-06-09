using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace DemoShoes
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        //Объявление глобального объекта подключения к БД
        public static Model.DBShoes DB { get; set; }

        //Объявление глобального объекта - пользователя
        public static Model.T_User CurrentUser { get; set; }
    }
}
