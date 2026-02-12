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
    public partial class Payments : Window
    {
        public Payments()
        {
            InitializeComponent();
        }

        public Payments(string connectString)
        {
            InitializeComponent();
            this.ConnectString = connectString;
        }

        public String ConnectString { get; set; }

        public void LoadPayments()
        {
            try
            {
                string queryString = @"
                    SELECT 
                        p.payment_id,
                        fm.member_name,
                        g.good_name,
                        p.amount,
                        p.unit_price,
                        p.date
                    FROM Payments p
                    LEFT JOIN FamilyMembers fm ON p.family_member = fm.member_id
                    LEFT JOIN Goods g ON p.good = g.good_id
                    ORDER BY p.date DESC, p.payment_id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgPayments.ItemsSource = dt.DefaultView;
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
            LoadFamilyMembersComboBox();
            LoadGoodsComboBox();
            LoadPayments();
            dateDatePicker.SelectedDate = DateTime.Now;
        }

        private void LoadFamilyMembersComboBox()
        {
            try
            {
                string queryString = "SELECT member_id, member_name FROM FamilyMembers ORDER BY member_name;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    familyMemberComboBox.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки членов семьи! {ex.Message}");
            }
        }

        private void LoadGoodsComboBox()
        {
            try
            {
                string queryString = @"SELECT g.good_id, g.good_name 
                                      FROM Goods g 
                                      ORDER BY g.good_name;";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand command = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    goodsComboBox.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров! {ex.Message}");
            }
        }

        private void dgPayments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgPayments.SelectedItem != null)
                {
                    DataRowView row = (DataRowView)dgPayments.SelectedItem;
                    idTextBox.Text = row["payment_id"].ToString();

                    // Устанавливаем выбранного члена семьи
                    string memberName = row["member_name"].ToString();
                    foreach (DataRowView item in familyMemberComboBox.Items)
                    {
                        if (item["member_name"].ToString() == memberName)
                        {
                            familyMemberComboBox.SelectedItem = item;
                            break;
                        }
                    }

                    // Устанавливаем выбранный товар
                    string goodName = row["good_name"].ToString();
                    foreach (DataRowView item in goodsComboBox.Items)
                    {
                        if (item["good_name"].ToString() == goodName)
                        {
                            goodsComboBox.SelectedItem = item;
                            break;
                        }
                    }

                    amountTextBox.Text = row["amount"].ToString();
                    unitPriceTextBox.Text = row["unit_price"].ToString();

                    // Рассчитываем общую сумму
                    CalculateTotalPrice();

                    if (DateTime.TryParse(row["date"].ToString(), out DateTime date))
                    {
                        dateDatePicker.SelectedDate = date;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора данных! {ex.Message}");
            }
        }

        private void CalculateTotalPrice()
        {
            try
            {
                if (int.TryParse(amountTextBox.Text, out int amount) &&
                    int.TryParse(unitPriceTextBox.Text, out int unitPrice))
                {
                    int total = amount * unitPrice;
                    totalPriceTextBox.Text = total.ToString();
                }
                else
                {
                    totalPriceTextBox.Text = "0";
                }
            }
            catch
            {
                totalPriceTextBox.Text = "0";
            }
        }

        private void amountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotalPrice();
        }

        private void unitPriceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotalPrice();
        }

        private void ClearFields()
        {
            idTextBox.Text = "";
            familyMemberComboBox.SelectedIndex = -1;
            goodsComboBox.SelectedIndex = -1;
            amountTextBox.Text = "";
            unitPriceTextBox.Text = "";
            totalPriceTextBox.Text = "";
            dateDatePicker.SelectedDate = DateTime.Now;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите добавить новый платеж?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (familyMemberComboBox.SelectedItem == null ||
                goodsComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(amountTextBox.Text) ||
                string.IsNullOrWhiteSpace(unitPriceTextBox.Text) ||
                dateDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!int.TryParse(amountTextBox.Text, out int amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное количество (целое положительное число)!");
                return;
            }

            if (!int.TryParse(unitPriceTextBox.Text, out int unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Введите корректную цену (неотрицательное число)!");
                return;
            }

            try
            {
                string insertQuery = @"
                    INSERT INTO Payments 
                    (family_member, good, amount, unit_price, date) 
                    VALUES 
                    (@family_member, @good, @amount, @unit_price, @date);";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand insert = new SqlCommand(insertQuery, con))
                {
                    DataRowView selectedMember = (DataRowView)familyMemberComboBox.SelectedItem;
                    DataRowView selectedGood = (DataRowView)goodsComboBox.SelectedItem;

                    insert.Parameters.AddWithValue("@family_member", selectedMember["member_id"]);
                    insert.Parameters.AddWithValue("@good", selectedGood["good_id"]);
                    insert.Parameters.AddWithValue("@amount", amount);
                    insert.Parameters.AddWithValue("@unit_price", unitPrice);
                    insert.Parameters.AddWithValue("@date", dateDatePicker.SelectedDate.Value);

                    con.Open();
                    insert.ExecuteNonQuery();
                    MessageBox.Show("Платеж успешно добавлен!");
                }

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления данных! {ex.Message}");
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите отредактировать платеж?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text) ||
                familyMemberComboBox.SelectedItem == null ||
                goodsComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(amountTextBox.Text) ||
                string.IsNullOrWhiteSpace(unitPriceTextBox.Text) ||
                dateDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите платеж для редактирования и заполните все поля!");
                return;
            }

            if (!int.TryParse(amountTextBox.Text, out int amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное количество (целое положительное число)!");
                return;
            }

            if (!int.TryParse(unitPriceTextBox.Text, out int unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Введите корректную цену (неотрицательное число)!");
                return;
            }

            try
            {
                string updateQuery = @"
                    UPDATE Payments 
                    SET family_member = @family_member, 
                        good = @good, 
                        amount = @amount, 
                        unit_price = @unit_price, 
                        date = @date 
                    WHERE payment_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand update = new SqlCommand(updateQuery, con))
                {
                    DataRowView selectedMember = (DataRowView)familyMemberComboBox.SelectedItem;
                    DataRowView selectedGood = (DataRowView)goodsComboBox.SelectedItem;

                    update.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));
                    update.Parameters.AddWithValue("@family_member", selectedMember["member_id"]);
                    update.Parameters.AddWithValue("@good", selectedGood["good_id"]);
                    update.Parameters.AddWithValue("@amount", amount);
                    update.Parameters.AddWithValue("@unit_price", unitPrice);
                    update.Parameters.AddWithValue("@date", dateDatePicker.SelectedDate.Value);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Платеж успешно обновлен!");
                    }
                    else
                    {
                        MessageBox.Show("Платеж не найден!");
                    }
                }

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных! {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить платеж?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (string.IsNullOrWhiteSpace(idTextBox.Text))
            {
                MessageBox.Show("Выберите платеж для удаления!");
                return;
            }

            try
            {
                string deleteQuery = "DELETE FROM Payments WHERE payment_id = @id;";

                using (SqlConnection con = new SqlConnection(ConnectString))
                using (SqlCommand delete = new SqlCommand(deleteQuery, con))
                {
                    delete.Parameters.AddWithValue("@id", Convert.ToInt32(idTextBox.Text));

                    con.Open();
                    int rowsAffected = delete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Платеж успешно удален!");
                    }
                    else
                    {
                        MessageBox.Show("Платеж не найден!");
                    }
                }

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления данных! {ex.Message}");
            }
        }
    }
}