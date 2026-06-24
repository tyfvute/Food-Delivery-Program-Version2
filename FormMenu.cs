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
    public partial class FormMenu : Form
    {
        // Строка подключения к вашей базе данных Access
        private string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\База данных доставки еды 2 версия.accdb;";

        public FormMenu()
        {
            InitializeComponent();
        }

        // 1. Загрузка формы: заполнение данными и проверка прав
        private void FormMenu_Load(object sender, EventArgs e)
        {
            // Глушим ошибки привязки DataGridView программно (на случай несовпадения ID)
            dataGridView1.DataError += new DataGridViewDataErrorEventHandler(dataGridView1_DataError);

            // А. Загружаем названия ресторанов напрямую из базы в колонку-список DataGridView
            string restQuery = "SELECT ID_Ресторана, Название_Ресторана FROM Рестораны;";
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                using (OleDbCommand command = new OleDbCommand(restQuery, connection))
                {
                    try
                    {
                        connection.Open();
                        OleDbDataAdapter adapter = new OleDbDataAdapter(command);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Проверяем все колонки, чтобы найти нужную ComboBox-колонку
                        foreach (DataGridViewColumn col in dataGridView1.Columns)
                        {
                            if (col is DataGridViewComboBoxColumn comboColumn)
                            {
                                comboColumn.DataSource = dt;
                                comboColumn.DisplayMember = "Название_Ресторана";
                                comboColumn.ValueMember = "ID_Ресторана";
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки названий ресторанов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            // Б. Загружаем само меню через стандартный адаптер
            try
            {
                this.менюTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Меню);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы меню: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // В. Разделение прав: если зашел обычный пользователь (не Admin)
            if (LoginForm.UserRole != "Admin")
            {
                btnSave.Visible = false;         // Скрываем "Сохранить данные"
                btnOpenAddForm.Visible = false;  // Скрываем "Добавить данные"

                // Блокируем ячейки таблицы от изменений
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
            // Проверяем, есть ли снизу пустая строка со звездочкой, и считаем только реальные блюда
            int realMenuCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Меняем текст в шапке окна на "Таблица Меню (Всего блюд: X)"
            this.Text = $"Таблица Меню (Всего блюд: {realMenuCount})";
        }

        // 2. Метод глушения стандартных окон ошибок привязки DataGridView
        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        // 3. Кнопка "Сохранить данные" с подтверждением (только для Админа)
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить изменения в меню?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.менюBindingSource.EndEdit();
                    this.менюTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Меню);
                    MessageBox.Show("Изменения в меню успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 4. Синяя кнопка "Добавить данные" — открывает форму AddMenu
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            AddMenu addMenuForm = new AddMenu();
            addMenuForm.ShowDialog();

            // Автоматически обновляем таблицу на экране, чтобы увидеть новое блюдо
            this.менюTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Меню);
        }

        // 5. Кнопка "Поиск данных" — ищет совпадения по всей строке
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
                        string cellText = "";

                        // КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Если ячейка является ComboBox, берем именно отображаемый ТЕКСТ, а не ID
                        if (cell is DataGridViewComboBoxCell comboCell)
                        {
                            cellText = comboCell.FormattedValue?.ToString().ToLower() ?? "";
                        }
                        else
                        {
                            cellText = cell.Value.ToString().ToLower();
                        }

                        // Проверяем совпадение текста
                        if (cellText.Contains(searchValue))
                        {
                            row.Selected = true;
                            dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                            found = true;
                            break; // Переходим к следующей строке
                        }
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("Блюдо, ресторан или категория не найдены!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 6. Кнопка "Сбросить" — очищает поиск
        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.ClearSelection();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = 0;
            }
        }

        // 7. Кнопка "Экспорт" — сохраняет меню в .txt файл
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Меню_доставки.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: ТЕКУЩЕЕ МЕНЮ ДОСТАВКИ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}");
                            sw.WriteLine("============================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                string id = row.Cells[0].Value?.ToString();
                                string name = row.Cells[1].Value?.ToString();

                                // ИСПРАВЛЕНО: берем FormattedValue для второй колонки (индекс 2), чтобы выгрузить НАЗВАНИЕ ресторана, а не его цифру
                                string restName = row.Cells[2].FormattedValue?.ToString();

                                string price = row.Cells[3].Value?.ToString();
                                string cat = row.Cells[4].Value?.ToString();

                                // Заменяем вывод в текстовый файл с "Ресторан/ID: {restId}" на название ресторана
                                sw.WriteLine($"ID: {id} | Блюдо: {name} | Ресторан: {restName} | Цена: {price} руб. | Категория: {cat}");
                                sw.WriteLine("--------------------------------------------");
                            }
                        }
                        MessageBox.Show("Меню успешно выгружено в файл!", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 8. Подтверждение удаления строки кнопкой Delete (для Админа)
        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранную позицию из меню?",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Отменяем удаление
            }
        }

        // 9. Кнопка "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}