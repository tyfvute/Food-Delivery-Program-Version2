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
    public partial class LoginForm : Form
    {
        // Глобальная ячейка памяти, откуда другие формы (клиенты, меню и т.д.) 
        // будут узнавать, кто залогинился — Админ или обычный Пользователь
        public static string UserRole { get; set; }

        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public LoginForm()
        {
            InitializeComponent();
        }

        // Кнопка "Войти"
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Проверка на пустые поля ввода
            if (string.IsNullOrEmpty(txtLogUser.Text) || string.IsNullOrEmpty(txtLogPass.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                // Запрос выбирает поле uRole для пользователя с верным логином и паролем
                string query = "SELECT uRole FROM Users WHERE uLogin = @user AND uPassword = @pass;";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@user", txtLogUser.Text);
                    command.Parameters.AddWithValue("@pass", txtLogPass.Text);

                    try
                    {
                        connection.Open();

                        // Выполняем запрос. ExecuteScalar возвращает значение первой колонки (нашу роль)
                        object result = command.ExecuteScalar();

                        if (result != null) // Если пользователь найден
                        {
                            string userRole = result.ToString();
                            LoginForm.UserRole = userRole; // Сохраняем роль для остальных форм
                            MessageBox.Show($"Вы успешно вошли как: {userRole}");

                            MainForm main = new MainForm();

                            // Подписываемся на закрытие MainForm прямо здесь!
                            main.FormClosed += (s, args) => {
                                this.Close(); // Когда закроется главное меню, закроется и скрытый логин
                            };

                            main.Show();
                            this.Hide(); // Скрываем форму авторизации
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при подключении к БД: " + ex.Message);
                    }
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.Show();
            this.Hide();
        }
    }
}
