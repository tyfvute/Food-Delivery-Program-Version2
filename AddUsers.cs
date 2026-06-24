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
    public partial class AddUsers : Form // Убедитесь, что имя класса совпадает с вашим файлом
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddUsers()
        {
            InitializeComponent();
        }
        // Кнопка "Добавить" (зелёная) — сохранение в базу Access
        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            // 1. Проверяем заполнение полей
            if (string.IsNullOrEmpty(txtLogin.Text) ||
                string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtRole.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля ввода!");
                return;
            }

            // 2. SQL-запрос на добавление. Колонки uLogin, uPassword, uRole взяты из вашей таблицы Users
            string query = "INSERT INTO Users (uLogin, uPassword, uRole) VALUES (@login, @pass, @role);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры в SQL-запрос
                    command.Parameters.AddWithValue("@login", txtLogin.Text);
                    command.Parameters.AddWithValue("@pass", txtPassword.Text);
                    command.Parameters.AddWithValue("@role", txtRole.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Выполняем запись в Access

                        MessageBox.Show("Новый пользователь успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
        private void btnCancelUser_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLogin.Text) || !string.IsNullOrEmpty(txtPassword.Text))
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
                this.Close();
            }
        }
    }
}