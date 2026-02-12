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
    public partial class Goods : Window
    {
        public Goods()
        {
            InitializeComponent();
        }

        public Goods(string connectString)
        {
            InitializeComponent();
            this.ConnectString = connectString;
        }

        public string ConnectString { get; set; }

        public void LoadGoods()
        {
            try
            {
                string queryString = @"SELECT g.good_id, g.good_name, g.[type], gt.good_type_name as type_name 
                                       FROM Goods g 
                                       LEFT JOIN GoodTypes gt ON g.[type] = gt.good_type_id 
                                       ORDER BY g.good_id;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgGoods.ItemsSource = dt.DefaultView;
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
            LoadGoods();
            LoadGoodTypes();
        }

        private void dgGoods_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgGoods.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgGoods.SelectedItem;
                    idTextBox.Text = row["good_id"].ToString();
                    nameTextBox.Text = row["good_name"].ToString();

                    if (row["type"] != null && int.TryParse(row["type"].ToString(), out int typeId))
                    {
                        typeComboBox.SelectedValue = typeId;
                    }
                    else
                    {
                        typeComboBox.SelectedValue = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора данных! {ex.Message}");
            }
        }

        private void LoadGoodTypes()
        {
            try
            {
                string queryString = "SELECT good_type_id, good_type_name FROM GoodTypes ORDER BY good_type_name;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    typeComboBox.ItemsSource = dt.DefaultView;
                    typeComboBox.DisplayMemberPath = "good_type_name";
                    typeComboBox.SelectedValuePath = "good_type_id";
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов товаров! {ex.Message}");
            }
        }

        private void ClearFields()
        {
            idTextBox.Text = "";
            nameTextBox.Text = "";
            typeComboBox.SelectedIndex = -1;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите добавить новый товар?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(nameTextBox.Text) || typeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                string insertQuery = @"INSERT INTO Goods (good_name, [type]) 
                                      VALUES (@name, @type);";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand insert = new SqlCommand(insertQuery, con))
                {
                    insert.Parameters.AddWithValue("@name", nameTextBox.Text);
                    insert.Parameters.AddWithValue("@type", Convert.ToInt32(typeComboBox.SelectedValue));

                    con.Open();
                    insert.ExecuteNonQuery();
                    MessageBox.Show("Товар успешно добавлен!");
                }

                LoadGoods();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления данных! {ex.Message}");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите отредактировать данные товара?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                typeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар для редактирования и заполните все поля!");
                return;
            }

            try
            {
                string updateQuery = @"UPDATE Goods 
                                      SET good_name = @name, 
                                          [type] = @type 
                                      WHERE good_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand update = new SqlCommand(updateQuery, con))
                {
                    update.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));
                    update.Parameters.AddWithValue("@name", nameTextBox.Text);
                    update.Parameters.AddWithValue("@type", Convert.ToInt32(typeComboBox.SelectedValue));

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные товара успешно обновлены!");
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден!");
                    }
                }

                LoadGoods();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных! {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить товар?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text))
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            try
            {
                string deleteQuery = @"DELETE FROM Goods WHERE good_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand delete = new SqlCommand(deleteQuery, con))
                {
                    delete.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));

                    con.Open();
                    int rowsAffected = delete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Товар успешно удален!");
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден!");
                    }
                }

                LoadGoods();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления данных! {ex.Message}");
            }
        }
    }
}
