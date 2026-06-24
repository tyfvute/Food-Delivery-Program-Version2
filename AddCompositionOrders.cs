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
    public partial class AddCompositionOrders : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public AddCompositionOrders()
        {
            InitializeComponent();
        }
        // 1. Автозаполнение выпадающих списков при открытии окна добавления
        private void AddCompositionOrders_Load(object sender, EventArgs e)
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();

                    // А. Загружаем номера существующих заказов
                    string orderQuery = "SELECT ID_Заказа FROM Заказы;";
                    using (OleDbCommand cmdOrder = new OleDbCommand(orderQuery, connection))
                    {
                        OleDbDataAdapter adapter = new OleDbDataAdapter(cmdOrder);
                        DataTable dtOrders = new DataTable();
                        adapter.Fill(dtOrders);

                        cmbOrder.DataSource = dtOrders;
                        cmbOrder.DisplayMember = "ID_Заказа";
                        cmbOrder.ValueMember = "ID_Заказа";
                    }

                    // Б. Загружаем названия доступных блюд
                    string dishQuery = "SELECT ID_Блюда, Названия_Блюда FROM Меню;";
                    using (OleDbCommand cmdDish = new OleDbCommand(dishQuery, connection))
                    {
                        OleDbDataAdapter adapter = new OleDbDataAdapter(cmdDish);
                        DataTable dtDishes = new DataTable();
                        adapter.Fill(dtDishes);

                        cmbDish.DataSource = dtDishes;
                        cmbDish.DisplayMember = "Названия_Блюда";
                        cmbDish.ValueMember = "ID_Блюда";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка автоматической загрузки списков: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 2. Кнопка "Добавить" (зелёная) — сохранение в таблицу Состав_Заказа
        private void btnSaveComposition_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрал ли пользователь количество больше нуля
            if (numCount.Value <= 0)
            {
                MessageBox.Show("Количество блюд должно быть больше нуля!");
                return;
            }

            // Вытаскиваем числовые ID из выпадающих списков и счетчика
            int orderId = Convert.ToInt32(cmbOrder.SelectedValue);
            int dishId = Convert.ToInt32(cmbDish.SelectedValue);
            int count = Convert.ToInt32(numCount.Value);

            // SQL-запрос INSERT. Имена полей соответствуют вашей схеме DataGridView
            string query = "INSERT INTO Состав_Заказа (ID_Заказа, ID_Блюда, Количество) VALUES (@orderId, @dishId, @count);";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    // Безопасно передаем параметры в SQL-запрос
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@dishId", dishId);
                    command.Parameters.AddWithValue("@count", count);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); // Выполняем запись в Access

                        MessageBox.Show("Позиция успешно добавлена в состав заказа!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK; // Сигнал главной форме обновиться
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении в базу данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        // 3. Кнопка "Закрыть" (красная) — с проверкой на случайный клик
        private void btnCancelComposition_Click(object sender, EventArgs e)
        {
            if (numCount.Value > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Вы изменили количество. Данные не сохранятся. Вы точно хотите закрыть форму?",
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