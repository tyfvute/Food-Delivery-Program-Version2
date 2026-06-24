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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FoodDeliveryVersion2
{
    public partial class FormUsers : Form // Проверьте, чтобы имя класса совпадало с вашим файлом
    {
        public FormUsers()
        {
            InitializeComponent();
        }
        // 1. Загрузка формы и вывод счетчика
        private void FormUsers_Load(object sender, EventArgs e)
        {
            // Автокод загрузки данных из Access (Visual Studio сгенерирует его сама, проверьте имя адаптера)
            this.usersTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Users);

            // Считаем только реальных пользователей, не учитывая пустую строку со звездочкой
            int realUsersCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;
            this.Text = $"Таблица Пользователей (Всего в базе: {realUsersCount})";
        }

        // 2. Кнопка "Сохранить данные" с подтверждением
        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить внесенные изменения в список пользователей?",
                "Подтверждение изменения данных",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.usersBindingSource.EndEdit();
                    this.usersTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Users);
                    MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 3. Синяя кнопка "Добавить данные" — открывает вашу уже готовую форму регистрации!
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            // Используем класс вашей формы регистрации, которую вы показывали ранее
            RegistrationForm regForm = new RegistrationForm();
            regForm.ShowDialog();

            // Обновляем таблицу на экране после закрытия окна регистрации
            this.usersTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Users);
        }
        // 4. Кнопка "Поиск данных" — ищет по логину или роли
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
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchValue))
                    {
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        found = true;
                        break;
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

        // 6. Кнопка "Экспорт" — сохраняет учетные записи по индексам колонок (0-3)
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Список_пользователей.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            sw.WriteLine("======= ОТЧЕТ: СПИСОК ПОЛЬЗОВАТЕЛЕЙ СИСТЕМЫ =======");
                            sw.WriteLine($"Дата выгрузки: {DateTime.Now}\n===================================================\n");

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.IsNewRow) continue;
                                string id = row.Cells[0].Value?.ToString();
                                string login = row.Cells[1].Value?.ToString();
                                string password = row.Cells[2].Value?.ToString();
                                string role = row.Cells[3].Value?.ToString();

                                sw.WriteLine($"ID: {id} | Логин: {login} | Пароль: {password} | Роль: {role}");
                                sw.WriteLine("---------------------------------------------------");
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
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите заблокировать/удалить эту учетную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No) e.Cancel = true;
        }

        // 8. Кнопка "Выход"
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
