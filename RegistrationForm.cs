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
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRegUser.Text) || string.IsNullOrEmpty(txtRegPass.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                // Используем точные названия колонок из вашего скриншота
                string query = "INSERT INTO Users (uLogin, uPassword, uRole) VALUES (@user, @pass, @role)";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user", txtRegUser.Text);
                    command.Parameters.AddWithValue("@pass", txtRegPass.Text);
                    command.Parameters.AddWithValue("@role", "User"); // Назначаем стандартную роль

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Пользователь успешно зарегистрирован!");

                        txtRegUser.Clear();
                        txtRegPass.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при регистрации: " + ex.Message);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
