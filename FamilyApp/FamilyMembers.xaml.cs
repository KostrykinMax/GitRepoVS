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
    public partial class FamilyMembers : Window
    {
        public FamilyMembers()
        {
            InitializeComponent();
        }

        public FamilyMembers(string connectString)
        {
            InitializeComponent();
            this.ConnectString = connectString;
        }

        public String ConnectString { get; set; }

        public void LoadFamilyMembers()
        {
            try
            {
                string queryString = @"SELECT * FROM FamilyMembers ORDER BY member_id;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgFamily.ItemsSource = dt.DefaultView;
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
            LoadFamilyMembers();
        }

        private void dgFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgFamily.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgFamily.SelectedItem;
                    idTextBox.Text = row["member_id"].ToString();
                    statusTextBox.Text = row["status"].ToString();
                    nameTextBox.Text = row["member_name"].ToString();

                    if (DateTime.TryParse(row["birthday"].ToString(), out DateTime birthday))
                    {
                        birthdayDatePicker.SelectedDate = birthday;
                    }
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
            statusTextBox.Text = "";
            nameTextBox.Text = "";
            birthdayDatePicker.SelectedDate = null;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите добавить нового члена семьи?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(statusTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                birthdayDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                string insertQuery = @"INSERT INTO FamilyMembers 
                              (status, member_name, birthday) 
                              VALUES 
                              (@status, @name, @birthday);";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand insert = new SqlCommand(insertQuery, con))
                {
                    insert.Parameters.AddWithValue("@status", statusTextBox.Text);
                    insert.Parameters.AddWithValue("@name", nameTextBox.Text);
                    insert.Parameters.AddWithValue("@birthday", birthdayDatePicker.SelectedDate.Value);

                    con.Open();
                    insert.ExecuteNonQuery();
                    MessageBox.Show("Член семьи успешно добавлен!");
                }

                LoadFamilyMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления данных! {ex.Message}");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите отредактировать данные члена семьи?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text) ||
                string.IsNullOrWhiteSpace(statusTextBox.Text) ||
                string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                birthdayDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите члена семьи для редактирования и заполните все поля!");
                return;
            }

            try
            {
                string updateQuery = @"UPDATE FamilyMembers 
                               SET status = @status, 
                                   member_name = @name, 
                                   birthday = @birthday 
                               WHERE member_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand update = new SqlCommand(updateQuery, con))
                {
                    update.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));
                    update.Parameters.AddWithValue("@status", statusTextBox.Text);
                    update.Parameters.AddWithValue("@name", nameTextBox.Text);
                    update.Parameters.AddWithValue("@birthday", birthdayDatePicker.SelectedDate.Value);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные члена семьи успешно обновлены!");
                    }
                    else
                    {
                        MessageBox.Show("Член семьи не найден!");
                    }
                }

                LoadFamilyMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных! {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить члена семьи?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text))
            {
                MessageBox.Show("Выберите члена семьи для удаления!");
                return;
            }

            try
            {
                string deleteQuery = @"DELETE FROM FamilyMembers WHERE member_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand delete = new SqlCommand(deleteQuery, con))
                {
                    delete.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));

                    con.Open();
                    int rowsAffected = delete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Член семьи успешно удален!");
                    }
                    else
                    {
                        MessageBox.Show("Член семьи не найден!");
                    }
                }

                LoadFamilyMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления данных! {ex.Message}");
            }
        }
    }
}