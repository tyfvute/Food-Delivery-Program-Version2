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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FoodDeliveryVersion2
{
    public partial class FormClients : Form
    {
        public FormClients()
        {
            InitializeComponent();
        }

        // 1. Загрузка формы и проверка прав
        private void FormClients_Load(object sender, EventArgs e)
        {
            // Автокод загрузки данных из вашей базы Access
            this.клиентыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Клиенты);

            // Проверяем роль. Если не Admin (то есть зашел обычный User):
            if (LoginForm.UserRole != "Admin")
            {
                // 1. Скрываем кнопки добавления и сохранения
                btnSave.Visible = false;         // Скрываем "Сохранить данные"
                btnOpenAddForm.Visible = false;  // Скрываем "Добавить"

                // 2. Блокируем саму таблицу DataGridView от любых изменений
                dataGridView1.ReadOnly = true;          // Запретить редактировать текст в ячейках
                dataGridView1.AllowUserToAddRows = false; // Запретить пользователю добавлять новые пустые строки снизу
                dataGridView1.AllowUserToDeleteRows = false; // Запретить пользователю удалять строки кнопкой Delete
            }
            // Показывает количество в заголовке формы, например: "Клиенты (Всего в базе: 25)"
            // Вычитаем 1, если в таблице разрешено добавление строк, чтобы не считать пустую строку со звездочкой
            int realRowsCount = dataGridView1.AllowUserToAddRows ? dataGridView1.Rows.Count - 1 : dataGridView1.Rows.Count;

            // Теперь заголовок будет показывать абсолютно точное число клиентов
            this.Text = $"Клиенты (Всего в базе: {realRowsCount})";
        }

        // 2. Метод, который просит дизайнер для кнопки Сохранить (ошибка 1)
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Показываем окно с вопросом
            DialogResult result = MessageBox.Show(
                "Вы точно хотите сохранить все внесенные изменения в базу данных?",
                "Подтверждение изменения данных",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Если админ нажал "Да", сохраняем
            if (result == DialogResult.Yes)
            {
                try
                {
                    this.Validate();
                    this.клиентыBindingSource.EndEdit();
                    this.клиентыTableAdapter.Update(this.база_данных_доставки_еды_2_версияDataSet.Клиенты);
                    MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Если нажал "Нет", ничего не происходит, данные остаются в таблице, но не летят в БД
        }

        // 3. Открытие формы добавления нового клиента
        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            AddClients addClients = new AddClients();
            addClients.ShowDialog();

            // Обновляем таблицу на экране после закрытия окна добавления
            this.клиентыTableAdapter.Fill(this.база_данных_доставки_еды_2_версияDataSet.Клиенты);
        }

        // 4. Метод, который просит дизайнер для кнопки Поиск (ошибка 2)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Берем текст из поля ввода (если имя поля другое, замените textBox1 на ваше)
            string searchValue = txtSearchText.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Введите текст для поиска!");
                return;
            }

            bool found = false;

            // Сбрасываем синее выделение, которое было до этого
            dataGridView1.ClearSelection();

            // 2. Ищем совпадения по всем строкам таблицы
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue; // Пропускаем пустую строку в самом низу таблицы

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchValue))
                    {
                        // Нашли совпадение — выделяем всю строку целиком
                        row.Selected = true;

                        // Автоматически скроллим таблицу к этой строке, чтобы её стало видно
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;

                        found = true;
                        break; // Выходим из ячеек этой строки и идем искать в следующей
                    }
                }
            }

            // 3. Если ничего не нашлось во всей таблице
            if (!found)
            {
                MessageBox.Show("Ничего не найдено!", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 6. Метод для нового имени кнопки Выход (на всякий случай)
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchText.Clear(); // Очищаем поле поиска
            dataGridView1.ClearSelection(); // Снимаем выделение строк
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.FirstDisplayedScrollingRowIndex = 0; // Скроллим наверх
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Текстовые файлы (*.txt)|*.txt";
                sfd.FileName = "Список_клиентов.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("======= ОТЧЕТ: СПИСОК КЛИЕНТОВ ДОСТАВКИ =======");
                        sw.WriteLine($"Дата выгрузки: {DateTime.Now}");
                        sw.WriteLine("===============================================\n");

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.IsNewRow) continue;

                            // Собираем данные из ячеек (подставьте индексы колонок, если порядок другой)
                            string id = row.Cells[0].Value?.ToString();
                            string name = row.Cells[1].Value?.ToString();
                            string phone = row.Cells[2].Value?.ToString();
                            string address = row.Cells[3].Value?.ToString();

                            sw.WriteLine($"ID: {id} | ФИО: {name} | Тел: {phone} | Адрес: {address}");
                            sw.WriteLine("-----------------------------------------------");
                        }
                    }
                    MessageBox.Show("Данные успешно экспортированы в файл!", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            // Спрашиваем админа перед удалением строки
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите безвозвратно удалить выбранного клиента?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            // Если нажали "Нет", отменяем удаление строки
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
