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
    public partial class FormCompositionOrders : Form
    {
        // Строка подключения к вашей базе данных Access
        string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public FormCompositionOrders()
        {
            InitializeComponent();
        }
        // 1. Действие при загрузке формы: загружаем базу и подменяем ID на названия блюд
        private void FormCompositionOrders_Load(object sender, EventArgs e)
        {
            // Глушим стандартные окна ошибок привязки DataGridView
            dataGridView1.DataError += (s, args) => { args.ThrowException = false; };

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();

                    // Загружаем ID и названия блюд из таблицы Меню
                    string dishQuery = "SELECT ID_Блюда, Названия_Блюда FROM Меню;";
                    OleDbDataAdapter adapterDish = new OleDbDataAdapter(dishQuery, connection);
                    DataTable dtDishes = new DataTable();
                    adapterDish.Fill(dtDishes);

                    // Привязываем список к ComboBox-колонке таблицы
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (col is DataGridViewComboBoxColumn comboCol && comboCol.DataPropertyName == "ID_Блюда")
                        {
                            comboCol.DataSource = dtDishes;
                            comboCol.DisplayMember = "Названия_Блюда";
                            comboCol.ValueMember = "ID_Блюда";
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка автоматической загрузки блюд: " + ex.Message);
                }
            }

            // Загрузка данных состава заказа из Access (имя адаптера исправлено)
            this.состав_ЗаказаTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Состав_Заказа);

            // Ограничение прав: если вошел НЕ Admin, прячем кнопки изменения данных
            if (LoginForm.UserRole != "Admin")
            {
                btnSave.Visible = false;
                btnOpenAddForm.Visible = false;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
            // Считаем только реальные записи состава, исключая пустую строку со звездочкой
            int realCompCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Обновляем текст в шапке окна на "Таблица Состава Заказов (Всего позиций: X)"
            this.Text = $"Таблица Состава Заказов (Всего позиций: {realCompCount})";
        }

        // 2. Кнопка "Сохранить данные" с подтверждением
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить внесенные изменения в базу данных?",
                "Подтверждение изменения данных",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    // Имена компонентов приведены к стандарту вашего дизайнера
                    this.составЗаказаBindingSource.EndEdit();
                    this.состав_ЗаказаTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Состав_Заказа);
                    MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Синяя кнопка "Добавить" — открывает форму AddCompositionOrders
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            // Теперь создается правильный класс формы добавления состава
            AddCompositionOrders addForm = new AddCompositionOrders();
            addForm.ShowDialog();

            // Обновление данных после закрытия формы добавления
            this.состав_ЗаказаTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Состав_Заказа);
        }
        // 4. Кнопка "Поиск данных" — ищет по всей строке (включая название блюда!)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Введите текст для поиска!");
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
                        string cellText = (cell is DataGridViewComboBoxCell comboCell) ?
                            comboCell.FormattedValue?.ToString().ToLower() : cell.Value.ToString().ToLower();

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

            if (!found) MessageBox.Show("Ничего не найдено!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 5. Кнопка "Сбросить" — очищает поиск
        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.ClearSelection();
        }

        // 6. Кнопка "Экспорт" — сохраняет состав заказов по индексам колонок (0-3)
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Состав_заказов.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: СПИСОК СОСТАВА ЗАКАЗОВ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}\n=============================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                // Сбор данных по номерам столбцов (0, 1, 2, 3)
                                string id = row.Cells[0].Value?.ToString();
                                string orderId = row.Cells[1].Value?.ToString();

                                // ИСПРАВЛЕНО: берем .FormattedValue для третьей колонки (индекс 2), чтобы получить НАЗВАНИЕ блюда, а не цифру
                                string dishName = row.Cells[2].FormattedValue?.ToString();

                                string count = row.Cells[3].Value?.ToString();

                                // Записываем в файл красивую строку с названием блюда
                                sw.WriteLine($"ID Записи: {id} | Заказ №: {orderId} | Блюдо: {dishName} | Количество: {count} шт.");
                                sw.WriteLine("---------------------------------------------");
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