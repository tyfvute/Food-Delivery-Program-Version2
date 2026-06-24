using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace FoodDeliveryVersion2
{
    public partial class AddMenu : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddMenu()
        {
            InitializeComponent();
        }

        // 1. Код, который сработает автоматически при открытии окна
        private void AddMenu_Load(object sender, EventArgs e)
        {
            // Берем ID и Название из таблицы Рестораны, чтобы наполнить выпадающий список
            string restQuery = "SELECT ID_Ресторана, Название_Ресторана FROM Рестораны;";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(restQuery, connection))
                {
                    try
                    {
                        connection.Open();
                        OleDbDataAdapter adapter = new OleDbDataAdapter(command);
                        System.Data.DataTable dt = new System.Data.DataTable();
                        adapter.Fill(dt);

                        // Привязываем данные к вашему ComboBox
                        cmbRestaurant.DataSource = dt;
                        cmbRestaurant.DisplayMember = "Название_Ресторана"; // Что видит админ на экране
                        cmbRestaurant.ValueMember = "ID_Ресторана";        // Что скрыто улетит в базу как число
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка автоматической загрузки ресторанов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 2. Кнопка "Добавить" (зелёная) — сохранение нового блюда в базу
        private void btnSaveMenu_Click(object sender, EventArgs e)
        {
            // Проверяем, что текстовые поля не пустые
            if (string.IsNullOrEmpty(txtDishName.Text) || string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(txtCategory.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля ввода!");
                return;
            }

            // Проверяем, что в поле цены ввели именно число, а не буквы
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Поле 'Цена' должно содержать только числовые значения!");
                return;
            }

            // Получаем числовой ID выбранного из списка ресторана
            int restaurantId = Convert.ToInt32(cmbRestaurant.SelectedValue);

            // SQL-запрос на добавление. Имена колонок взяты точно из вашей структуры DataGridView меню.
            string query = "INSERT INTO Меню (Названия_Блюда, ID_Ресторана, Цена, Категория) VALUES (@dish, @restId, @price, @cat);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры из формы в БД Access
                    command.Parameters.AddWithValue("@dish", txtDishName.Text);
                    command.Parameters.AddWithValue("@restId", restaurantId);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@cat", txtCategory.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Выполняем запись

                        MessageBox.Show("Новое блюдо успешно добавлено в меню!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Сигнализируем главной форме обновить сетку DataGridView
                        this.Close(); // Закрываем окошко
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении блюда в базу данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 3. Кнопка "Закрыть" (красная) — с проверкой на случайные нажатия
        private void btnCancelMenu_Click(object sender, EventArgs e)
        {
            // Если админ уже начал что-то писать в названии блюда — предупреждаем перед выходом
            if (!string.IsNullOrEmpty(txtDishName.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Вы заполнили поля. Данные не сохранятся. Вы точно хотите закрыть форму?",
                    "Внимание",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close(); // Если поля пустые, закрываем окно без вопросов
            }
        }
    }
}