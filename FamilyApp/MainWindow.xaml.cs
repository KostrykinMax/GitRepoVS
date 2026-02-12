using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FamilyApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string ConnectString = "Integrated Security=false;User Id=" + log.Text +
                ";Password=" + pas.Text + ";Initial Catalog=" +
                bd.Text + ";server=" + serv.Text;

            SqlConnection con = new SqlConnection(ConnectString);

            Exception error = null;
            try
            {
                con.Open();
            }
            catch (Exception ex)
            {
                error = ex;
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (error == null)
                {
                    menu menu = new menu(ConnectString); menu.Show();
                }
                con.Close();
            }
        }

    }
}
