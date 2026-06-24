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
    public partial class FormDeliverers : Form
    {
        public FormDeliverers()
        {
            InitializeComponent();
        }

        // 1. Загрузка формы: заполнение данными и проверка прав
        private void FormDeliverers_Load(object sender, EventArgs e)
        {
            // Автокод загрузки данных из Access
            this.курьерыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Курьеры);

            // Разделение прав: если зашел обычный пользователь (не Admin)
            if (LoginForm.UserRole != "Admin")
            {
                btnSave.Visible = false;         // Скрываем "Сохранить данные"
                btnOpenAddForm.Visible = false;  // Скрываем "Добавить данные"

                // Блокируем ячейки таблицы от изменений пользователем
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
            // Считаем только реальных курьеров, не учитывая пустую строку со звездочкой
            int realDelivCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Обновляем текст в шапке окна на "Таблица Курьеров (Всего в базе: X)"
            this.Text = $"Таблица Курьеров (Всего в базе: {realDelivCount})";
        }

        // 2. Кнопка "Сохранить данные" с подтверждением (только для Админа)
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить изменения в списке курьеров?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.курьерыBindingSource.EndEdit();
                    this.курьерыTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Курьеры);
                    MessageBox.Show("Данные курьеров успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Синяя кнопка "Добавить данные" — открывает форму AddDeliverers
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            AddDeliverers addDelivForm = new AddDeliverers();
            addDelivForm.ShowDialog();

            // Автоматически обновляем таблицу на экране после закрытия окна добавления
            this.курьерыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Курьеры);
        }

        // 4. Кнопка "Поиск данных" — ищет совпадения по ФИО или телефону
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Введите текст для поиска курьера!");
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
                MessageBox.Show("Курьер с такими данными не найден!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 5. Кнопка "Сбросить" — очищает поиск и выделение строк
        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            dataGridView1.ClearSelection();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = 0;
            }
        }

        // 6. Кнопка "Экспорт" — сохраняет список курьеров в .txt файл
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Список_курьеров.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: СПИСОК КУРЬЕРОВ СЛУЖБЫ ДОСТАВКИ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}");
                            sw.WriteLine("======================================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;

                                // БЕРЕМ ДАННЫЕ ПО ИНДЕКСАМ: 0 — первая колонка, 1 — вторая, 2 — третья
                                string id = row.Cells[0].Value?.ToString();
                                string name = row.Cells[1].Value?.ToString();
                                string phone = row.Cells[2].Value?.ToString();

                                sw.WriteLine($"ID: {id} | Курьер: {name} | Тел: {phone}");
                                sw.WriteLine("------------------------------------------------------");
                            }
                        }
                        MessageBox.Show("Список курьеров успешно экспортирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                "Вы уверены, что хотите удалить выбранного курьера из базы данных?",
                "Предупреждение системы",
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