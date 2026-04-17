using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace Forms_ss
{
    public partial class Form1 : Form
    {
        private string dbPath = @"C:\Users\demo\source\repos\da\newBase.db";

        public Form1()
        {
            InitializeComponent();
            LoadFilms();
        }

        // подгруз фильмецов
        private void LoadFilms()
        {
            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();
                    string query = "SELECT id, year, author, name FROM films ORDER BY id";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewFilms.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // поиск, название
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text.Trim();

            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();
                    string query = "SELECT id, year, author, name FROM films WHERE name LIKE @search ORDER BY id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", $"%{search}%");

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridViewFilms.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // добавление фильмов
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Простая валидация
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxAuthor.Text) ||
                string.IsNullOrWhiteSpace(textBoxYear.Text))
            {
                MessageBox.Show("Заполните все поля", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();
                    string query = "INSERT INTO films (year, author, name) VALUES (@year, @author, @name)";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@year", year);
                        command.Parameters.AddWithValue("@author", textBoxAuthor.Text.Trim());
                        command.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Добавлено", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // отчистка 
                ClearInputFields();
                LoadFilms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // редачить фильм
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewFilms.CurrentRow == null)
            {
                MessageBox.Show("Выберите фильм в таблице", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = Convert.ToInt32(dataGridViewFilms.CurrentRow.Cells["id"].Value);

            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();
                    string query = "UPDATE films SET year = @year, author = @author, name = @name WHERE id = @id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@year", year);
                        command.Parameters.AddWithValue("@author", textBoxAuthor.Text.Trim());
                        command.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Обновлено", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadFilms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // удаление фильма
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewFilms.CurrentRow == null)
            {
                MessageBox.Show("Выберите фильм для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewFilms.CurrentRow.Cells["id"].Value);
            string name = dataGridViewFilms.CurrentRow.Cells["name"].Value.ToString();

            var result = MessageBox.Show($"Удалить \"{name}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();
                    string query = "DELETE FROM films WHERE id = @id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Удалено", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputFields();
                LoadFilms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // обновление таблы
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            ClearInputFields();
            LoadFilms();
        }

        // отчистка
        private void ClearInputFields()
        {
            textBoxName.Clear();
            textBoxAuthor.Clear();
            textBoxYear.Clear();
        }

        // при клике на строку — подставить данные в поля 
        private void dataGridViewFilms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // заголовок таблицы

            var row = dataGridViewFilms.Rows[e.RowIndex];
            textBoxName.Text = row.Cells["name"].Value?.ToString();
            textBoxAuthor.Text = row.Cells["author"].Value?.ToString();
            textBoxYear.Text = row.Cells["year"].Value?.ToString();
        }
    }
}