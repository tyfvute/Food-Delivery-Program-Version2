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
    public partial class AddOrders : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddOrders()
        {
            InitializeComponent();
        }

        // 1. Автозаполнение выпадающих списков Клиентов и Курьеров из базы данных
        private void AddOrders_Load(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();

                    // А. Загружаем клиентов
                    string clientQuery = "SELECT ID_Клиента, Имя_Клиента FROM Клиенты;";
                    using (OleDbCommand cmdClient = new OleDbCommand(clientQuery, connection))
                    {
                        OleDbDataAdapter adapter = new OleDbDataAdapter(cmdClient);
                        DataTable dtClients = new DataTable();
                        adapter.Fill(dtClients);

                        cmbClient.DataSource = dtClients;
                        cmbClient.DisplayMember = "Имя_Клиента"; // Что видит админ
                        cmbClient.ValueMember = "ID_Клиента";    // ID улетает в базу
                    }

                    // Б. Загружаем курьеров
                    string delivererQuery = "SELECT ID_Курьера, Имя_Курьера FROM Курьеры;";
                    using (OleDbCommand cmdDeliverer = new OleDbCommand(delivererQuery, connection))
                    {
                        OleDbDataAdapter adapter = new OleDbDataAdapter(cmdDeliverer);
                        DataTable dtDeliverers = new DataTable();
                        adapter.Fill(dtDeliverers);

                        cmbDeliverer.DataSource = dtDeliverers;
                        cmbDeliverer.DisplayMember = "Имя_Курьера"; // Что видит админ
                        cmbDeliverer.ValueMember = "ID_Курьера";    // ID улетает в базу
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка автоматической загрузки списков: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2. Кнопка "Добавить" (зелёная) — сохранение нового заказа в Access
        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            // Проверяем заполнение текстовых полей статуса и оплаты
            if (string.IsNullOrEmpty(txtStatus.Text) || string.IsNullOrEmpty(txtPayment.Text))
            {
                MessageBox.Show("Пожалуйста, заполните поля Статус и Способ оплаты!");
                return;
            }

            // Получаем числовые ID из выпадающих списков
            int clientId = Convert.ToInt32(cmbClient.SelectedValue);
            int delivererId = Convert.ToInt32(cmbDeliverer.SelectedValue);

            // КРИТИЧЕСКИЙ НЮАНС: Для Access даты передаются строго через тип DateTime. 
            // Свойства .Value у элементов DateTimePicker возвращают чистый и правильный формат, понятный Access.
            DateTime orderDate = dtpOrderDate.Value;
            DateTime deliveryDate = dtpDeliveryDate.Value;

            // SQL-запрос на добавление. Имена колонок взяты точно из вашего DataGridView
            string query = "INSERT INTO Заказы (ID_Клиента, ID_Курьера, Дата_Заказа, Дата_Доставки, Статус_Заказа, Способ_Оплаты) " +
                           "VALUES (@clientId, @delivererId, @orderDate, @deliveryDate, @status, @payment);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры (для Access важен точный порядок добавления параметров)
                    command.Parameters.AddWithValue("@clientId", clientId);
                    command.Parameters.AddWithValue("@delivererId", delivererId);

                    // Передаем параметры именно как объекты даты OleDbType.Date, чтобы Access принял их без ошибок
                    command.Parameters.Add("@orderDate", OleDbType.Date).Value = orderDate;
                    command.Parameters.Add("@deliveryDate", OleDbType.Date).Value = deliveryDate;

                    command.Parameters.AddWithValue("@status", txtStatus.Text);
                    command.Parameters.AddWithValue("@payment", txtPayment.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Пишем строку в Access

                        MessageBox.Show("Новый заказ успешно зарегистрирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Сигнал главной форме обновить DataGridView таблицу
                        this.Close(); // Закрываем форму добавления
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении заказа в БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 3. Кнопка "Закрыть" (красная) — проверка на случайный клик
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtStatus.Text) || !string.IsNullOrEmpty(txtPayment.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Вы заполнили поля. Заказ не сохранится. Вы точно хотите закрыть окно?",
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