using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace FamilyApp
{
    /// <summary>
    /// Логика взаимодействия для menu.xaml
    /// </summary>
    public partial class menu : Window
    {
        public menu(string ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
        }
        public String ConnectString;

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            FamilyMembers FamilyMembers = new FamilyMembers(ConnectString); FamilyMembers.Show();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            Payments Payments = new Payments(ConnectString); Payments.Show();
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            Goods Goods = new Goods(ConnectString); Goods.Show();
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            GoodTypes GoodTypes = new GoodTypes(ConnectString); GoodTypes.Show();
        }
    }
}
