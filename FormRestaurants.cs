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
    public partial class FormRestaurants : Form
    {
        public FormRestaurants()
        {
            InitializeComponent();
        }

        // 1. Загрузка формы: заполнение данными и проверка прав
        private void FormRestaurants_Load(object sender, EventArgs e)
        {
            // Автокод загрузки данных из Access
            this.рестораныTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Рестораны);

            // Разделение прав: если зашел обычный пользователь (не Admin)
            if (LoginForm.UserRole != "Admin")
            {
                btnSave.Visible = false;         // Скрываем "Сохранить данные"
                btnOpenAddForm.Visible = false;  // Скрываем "Добавить данные"

                // Блокируем ячейки таблицы от случайного изменения текста пользователем
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
            // Считаем только реальные рестораны, исключая пустую строку со звездочкой
            int realRestCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Обновляем текст в шапке окна на "Таблица Ресторанов (Всего в базе: X)"
            this.Text = $"Таблица Ресторанов (Всего в базе: {realRestCount})";
        }

        // 2. Кнопка "Сохранить данные" с подтверждением (только для Админа)
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить все изменения в списке ресторанов?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.рестораныBindingSource.EndEdit();
                    this.рестораныTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Рестораны);
                    MessageBox.Show("Данные ресторанов успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Синяя кнопка "Добавить данные" — открывает форму AddRestaurants
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            AddRestaurants addRestForm = new AddRestaurants();
            addRestForm.ShowDialog();

            // Автоматически обновляем таблицу на экране, чтобы увидеть новый ресторан
            this.рестораныTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Рестораны);
        }

        // 4. Кнопка "Поиск данных" — ищет совпадения по названию, адресу или телефону
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Введите текст для поиска ресторана!");
                return;
            }

            bool found = false;
            dataGridView1.ClearSelection();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchValue))
                    {
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("Ресторан с такими данными не найден!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 5. Кнопка "Сбросить" — очищает поиск
        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.ClearSelection();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = 0;
            }
        }

        // 6. Кнопка "Экспорт" — сохраняет список ресторанов в .txt файл
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Список_ресторанов.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: СПИСОК РЕСТОРАНОВ ДОСТАВКИ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}");
                            sw.WriteLine("=================================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                // БЕРЕМ ДАННЫЕ ПО ПОРЯДКОВЫМ ИНДЕКСАМ СТОЛБЦОВ (0, 1, 2, 3)
                                string id = row.Cells[0].Value?.ToString();
                                string name = row.Cells[1].Value?.ToString();
                                string address = row.Cells[2].Value?.ToString();
                                string phone = row.Cells[3].Value?.ToString();

                                sw.WriteLine($"ID: {id} | Ресторан: {name} | Адрес: {address} | Тел: {phone}");
                                sw.WriteLine("-------------------------------------------------");
                            }
                        }
                        MessageBox.Show("Список ресторанов успешно экспортирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 7. Подтверждение удаления строки кнопкой Delete (только для Админа)
        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить этот ресторан из базы? Это может удалить связанные с ним блюда!",
                "Предупреждение системы удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Отменяем удаление строки
            }
        }

        // 8. Кнопка "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
