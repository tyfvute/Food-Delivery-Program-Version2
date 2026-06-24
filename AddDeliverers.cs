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
    public partial class AddDeliverers : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddDeliverers()
        {
            InitializeComponent();
        }

        // Кнопка "Добавить" (зелёная) — сохранение курьера в базу
        private void btnSaveDeliverer_Click(object sender, EventArgs e)
        {
            // 1. Проверяем заполнение полей
            if (string.IsNullOrEmpty(txtDelivererName.Text) || string.IsNullOrEmpty(txtDelivererPhone.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля ввода!");
                return;
            }

            // 2. SQL-запрос на добавление. Колонки Имя_Курьера и Телефон_Курьера взяты из вашей DataGridView
            string query = "INSERT INTO Курьеры (Имя_Курьера, Телефон_Курьера) VALUES (@name, @phone);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры в SQL-запрос
                    command.Parameters.AddWithValue("@name", txtDelivererName.Text);
                    command.Parameters.AddWithValue("@phone", txtDelivererPhone.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Выполняем запись в Access

                        MessageBox.Show("Новый курьер успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Передаем сигнал главной форме обновиться
                        this.Close(); // Закрываем окошко
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Кнопка "Закрыть" (красная) — с защитой от случайного закрытия
        private void btnCancelDeliverer_Click(object sender, EventArgs e)
        {
            // Если админ уже начал заполнять поля — выдаем предупреждение
            if (!string.IsNullOrEmpty(txtDelivererName.Text) || !string.IsNullOrEmpty(txtDelivererPhone.Text))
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
                this.Close(); // Если поля пустые, закрываем без вопросов
            }
        }
    }
}