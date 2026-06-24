using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodDeliveryVersion2
{
    public partial class AddClients : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddClients()
        {
            InitializeComponent();
        }

        // Кнопка "Добавить"
        private void btnSaveClient_Click(object sender, EventArgs e)
        {
            // Проверяем, что пользователь заполнил все три поля
            if (string.IsNullOrEmpty(txtClientName.Text) ||
                string.IsNullOrEmpty(txtClientPhone.Text) ||
                string.IsNullOrEmpty(txtClientAddress.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!");
                return;
            }

            // SQL-запрос на добавление строки в таблицу Клиенты
            string query = "INSERT INTO Клиенты (Имя_Клиента, Телефон_Клиента, Адрес_Клиента) VALUES (@name, @phone, @address);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Передаем безопасные параметры из текстовых полей в SQL-запрос
                    command.Parameters.AddWithValue("@name", txtClientName.Text);
                    command.Parameters.AddWithValue("@phone", txtClientPhone.Text);
                    command.Parameters.AddWithValue("@address", txtClientAddress.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Записываем данные в Access

                        MessageBox.Show("Новый клиент успешно добавлен!");

                        this.DialogResult = DialogResult.OK; // Даем сигнал главной форме обновиться
                        this.Close(); // Закрываем форму добавления
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении в БД: " + ex.Message);
                    }
                }
            }
        }

        // Кнопка "Закрыть" (красная)
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Если текстовые поля пустые — закрываем сразу. Если админ что-то уже ввёл — спрашиваем.
            if (!string.IsNullOrEmpty(txtClientName.Text) ||
                !string.IsNullOrEmpty(txtClientPhone.Text) ||
                !string.IsNullOrEmpty(txtClientAddress.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Вы ввели данные. Вы точно хотите закрыть окно без добавления клиента в базу?",
                    "Внимание",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Exclamation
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
