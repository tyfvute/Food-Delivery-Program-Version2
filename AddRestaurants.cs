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
    public partial class AddRestaurants : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddRestaurants()
        {
            InitializeComponent();
        }

        // Кнопка "Добавить" (зелёная) — сохранение нового ресторана в базу
        private void btnSaveRest_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, что пользователь заполнил все три поля
            if (string.IsNullOrEmpty(txtRestName.Text) ||
                string.IsNullOrEmpty(txtRestPhone.Text) ||
                string.IsNullOrEmpty(txtRestAddress.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля ввода!");
                return;
            }

            // 2. SQL-запрос на добавление строки в таблицу Рестораны
            // Имена колонок (Название_Ресторана, Адрес_Ресторана, Телефон_Ресторана) взяты строго из вашего DataGridView
            string query = "INSERT INTO Рестораны (Название_Ресторана, Адрес_Ресторана, Телефон_Ресторана) VALUES (@name, @address, @phone);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры из текстовых полей в SQL-запрос
                    command.Parameters.AddWithValue("@name", txtRestName.Text);
                    command.Parameters.AddWithValue("@address", txtRestAddress.Text);
                    command.Parameters.AddWithValue("@phone", txtRestPhone.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Записываем данные в базу Access

                        MessageBox.Show("Новый ресторан успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Сигнализируем главной форме, что нужно обновить таблицу
                        this.Close(); // Закрываем окошко добавления
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении в БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Кнопка "Закрыть" (красная) — с проверкой на случайное закрытие
        private void btnCancelRest_Click(object sender, EventArgs e)
        {
            // Если админ уже что-то ввёл — предупреждаем перед выходом, чтобы не потерять текст
            if (!string.IsNullOrEmpty(txtRestName.Text) ||
                !string.IsNullOrEmpty(txtRestPhone.Text) ||
                !string.IsNullOrEmpty(txtRestAddress.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Вы ввели данные. Они не сохранятся. Вы точно хотите закрыть форму?",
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
                this.Close(); // Если поля были пустые, закрываем без вопросов
            }
        }
    }
}
