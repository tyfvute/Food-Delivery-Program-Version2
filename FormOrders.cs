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
    public partial class FormOrders : Form
    {
        // Строка подключения к вашей базе данных Access
        private string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public FormOrders()
        {
            InitializeComponent();
        }

        // 1. Загрузка формы: заполнение данными и подмена ID на текстовые Имена
        private void FormOrders_Load(object sender, EventArgs e)
        {
            // Блокируем стандартные всплывающие окна ошибок привязки DataGridView
            dataGridView1.DataError += (s, args) => { args.ThrowException = false; };

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();

                    // А. Загружаем имена клиентов для выпадающего списка в колонке
                    string clientQuery = "SELECT ID_Клиента, Имя_Клиента FROM  Клиенты;";
                    OleDbDataAdapter adapterClient = new OleDbDataAdapter(clientQuery, connection);
                    DataTable dtClients = new DataTable();
                    adapterClient.Fill(dtClients);

                    // Б. Загружаем имена курьеров для выпадающего списка в колонке
                    string delivQuery = "SELECT ID_Курьера, Имя_Курьера FROM Курьеры;";
                    OleDbDataAdapter adapterDeliv = new OleDbDataAdapter(delivQuery, connection);
                    DataTable dtDeliv = new DataTable();
                    adapterDeliv.Fill(dtDeliv);

                    // Привязываем списки к соответствующим ComboBox-колонкам таблицы
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (col is DataGridViewComboBoxColumn comboCol)
                        {
                            // Ориентируемся по свойству DataPropertyName (какое поле из БД привязано)
                            if (comboCol.DataPropertyName == "ID_Клиента")
                            {
                                comboCol.DataSource = dtClients;
                                comboCol.DisplayMember = "Имя_Клиента";
                                comboCol.ValueMember = "ID_Клиента";
                            }
                            else if (comboCol.DataPropertyName == "ID_Курьера")
                            {
                                comboCol.DataSource = dtDeliv;
                                comboCol.DisplayMember = "Имя_Курьера";
                                comboCol.ValueMember = "ID_Курьера";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подгрузки текстовых имён: " + ex.Message, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // В. Загружаем саму основную таблицу заказов через стандартный адаптер
            this.заказыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Заказы);

            // Г. Разделение прав: если зашел обычный пользователь (не Admin)
            if (LoginForm.UserRole != "Admin")
            {
                btnSave.Visible = false;         // Скрываем "Сохранить данные"
                btnOpenAddForm.Visible = false;  // Скрываем "Добавить данные"

                // Блокируем ячейки от изменений
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
            // Считаем только реальные заказы, не учитывая пустую строку со звездочкой
            int realOrdersCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Обновляем текст в шапке окна
            this.Text = $"Таблица Заказов (Всего в базе: {realOrdersCount})";
        }

        // 2. Кнопка "Сохранить данные" с подтверждением действия (для Админа)
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы точно хотите сохранить изменения в списках заказов?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.заказыBindingSource.EndEdit();
                    this.заказыTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Заказы);
                    MessageBox.Show("Данные заказов успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Синяя кнопка "Добавить данные" — открывает форму AddOrders
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            AddOrders addOrdersForm = new AddOrders();
            addOrdersForm.ShowDialog();

            // После закрытия окна ввода — обновляем данные на экране
            this.заказыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Заказы);
        }

        // 4. Кнопка "Поиск данных" — умный поиск по всей строке (ищет и по буквам ФИО!)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Введите текст для поиска заказа!");
                return;
            }

            bool found = false;
            dataGridView1.ClearSelection();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null)
                    {
                        string cellText = "";

                        // Если ячейка является ComboBox (Имя клиента/курьера), считываем видимый текст, а не ID
                        if (cell is DataGridViewComboBoxCell comboCell)
                        {
                            cellText = comboCell.FormattedValue?.ToString().ToLower() ?? "";
                        }
                        else
                        {
                            cellText = cell.Value.ToString().ToLower();
                        }

                        if (cellText.Contains(searchValue))
                        {
                            row.Selected = true;
                            dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                            found = true;
                            break;
                        }
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("Заказ с такими данными не найден!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 5. Кнопка "Сбросить" — очищает текстовое поле и снимает подсветку строк
        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.ClearSelection();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = 0;
            }
        }

        // 6. Кнопка "Экспорт" — сохраняет список заказов в файл без привязки к именам колонок
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Список_заказов.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: СПИСОК ЗАКАЗОВ ДОСТАВКИ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}\n===============================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                // Сбор данных по номерам столбцов (0 - 6)
                                string id = row.Cells[0].Value?.ToString();

                                // ИСПРАВЛЕНО: берем .FormattedValue для 2-й и 3-й колонок, чтобы получить ИМЕНА, а не ID цифры
                                string clientName = row.Cells[1].FormattedValue?.ToString();
                                string delivName = row.Cells[2].FormattedValue?.ToString();

                                string orderDate = row.Cells[3].Value?.ToString();
                                string deliveryDate = row.Cells[4].Value?.ToString();
                                string status = row.Cells[5].Value?.ToString();
                                string payment = row.Cells[6].Value?.ToString();

                                // Записываем в файл строку с реальными именами
                                sw.WriteLine($"ID: {id} | Клиент: {clientName} | Курьер: {delivName} | Дата заказа: {orderDate} | Доставка: {deliveryDate} | Статус: {status} | Оплата: {payment}");
                                sw.WriteLine("-----------------------------------------------");
                            }
                        }
                        MessageBox.Show("Данные успешно экспортированы в файл!", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 7. Спрашиваем админа перед удалением строки
        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите безвозвратно удалить выбранную запись?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No) e.Cancel = true;
        }

        // 8. Кнопка "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}