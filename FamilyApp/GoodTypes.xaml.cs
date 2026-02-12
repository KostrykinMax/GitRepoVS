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
    public partial class GoodTypes : Window
    {
        public GoodTypes()
        {
            InitializeComponent();
        }

        public GoodTypes(string connectString)
        {
            InitializeComponent();
            this.ConnectString = connectString;
        }

        public string ConnectString { get; set; }

        public void LoadGoodTypes()
        {
            try
            {
                string queryString = @"SELECT * FROM GoodTypes ORDER BY good_type_id;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgGoodTypes.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных! {ex.Message}");
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGoodTypes();
        }

        private void dgGoodTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgGoodTypes.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgGoodTypes.SelectedItem;
                    idTextBox.Text = row["good_type_id"].ToString();
                    nameTextBox.Text = row["good_type_name"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора данных! {ex.Message}");
            }
        }

        private void ClearFields()
        {
            idTextBox.Text = "";
            nameTextBox.Text = "";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите добавить новый тип товара?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                string insertQuery = @"INSERT INTO GoodTypes (good_type_name) 
                                      VALUES (@name);";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand insert = new SqlCommand(insertQuery, con))
                {
                    insert.Parameters.AddWithValue("@name", nameTextBox.Text);

                    con.Open();
                    insert.ExecuteNonQuery();
                    MessageBox.Show("Тип товара успешно добавлен!");
                }

                LoadGoodTypes();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления данных! {ex.Message}");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите отредактировать данные типа товара?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Выберите тип товара для редактирования и заполните все поля!");
                return;
            }

            try
            {
                string updateQuery = @"UPDATE GoodTypes 
                                      SET good_type_name = @name 
                                      WHERE good_type_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand update = new SqlCommand(updateQuery, con))
                {
                    update.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));
                    update.Parameters.AddWithValue("@name", nameTextBox.Text);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные типа товара успешно обновлены!");
                    }
                    else
                    {
                        MessageBox.Show("Тип товара не найден!");
                    }
                }

                LoadGoodTypes();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных! {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить тип товара?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text))
            {
                MessageBox.Show("Выберите тип товара для удаления!");
                return;
            }

            try
            {
                string deleteQuery = @"DELETE FROM GoodTypes WHERE good_type_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand delete = new SqlCommand(deleteQuery, con))
                {
                    delete.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));

                    con.Open();
                    int rowsAffected = delete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Тип товара успешно удален!");
                    }
                    else
                    {
                        MessageBox.Show("Тип товара не найден!");
                    }
                }

                LoadGoodTypes();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления данных! {ex.Message}");
            }
        }
    }
}