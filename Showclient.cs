using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Laba4WindowsForms
{
    public partial class Showclient : Form
    {
        public static class db
        {
            private static string connectionString = "server=localhost;port=3306;username=root;password=root;database=atc";

            public static MySqlConnection GetConnection()
            {
                return new MySqlConnection(connectionString);
            }
        }

        public Showclient()
        {
            InitializeComponent();
            LoadUserData();
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            dataGridView1.KeyDown += dataGridView1_KeyDown;

           
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false; 
        }

        private void LoadUserData()
        {
            try
            {
                using (MySqlConnection connection = db.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT `id`, `login`, `call` FROM `user` ORDER BY `id`";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;

                        dataGridView1.Columns["id"].HeaderText = "ID";
                        dataGridView1.Columns["login"].HeaderText = "Логин";
                        dataGridView1.Columns["call"].HeaderText = "Вызовы";

                        dataGridView1.ReadOnly = true;
                        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить данные:\n{ex.Message}",
                                "Ошибка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // Вспомогательный метод: получить выбранную строку
        private DataGridViewRow GetSelectedRow()
        {
            if (dataGridView1.SelectedRows.Count > 0)
                return dataGridView1.SelectedRows[0];
            else
            {
                MessageBox.Show("Пожалуйста, выберите строку для действия.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
        }

        // Кнопка "Изменить"
        private void btnEdit_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["id"].Value);
            string login = row.Cells["login"].Value.ToString();
            string calls = row.Cells["call"].Value.ToString();

            // Открываем диалог редактирования
            using (var editForm = new EditClientForm(id, login, calls))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUserData(); // обновить список
                }
            }
        }

        // Кнопка "Удалить"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["id"].Value);
            string login = row.Cells["login"].Value.ToString();

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить клиента \"{login}\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var connection = db.GetConnection())
                    {
                        connection.Open();
                        string query = "DELETE FROM `user` WHERE `id` = @id";
                        using (var command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", id);
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Клиент успешно удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadUserData(); // обновить таблицу
                            }
                            else
                            {
                                MessageBox.Show("Не удалось удалить запись.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                var row = dataGridView1.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["id"].Value);
                string login = row.Cells["login"].Value.ToString();
                string calls = row.Cells["call"].Value.ToString();

                using (var editForm = new EditClientForm(id, login, calls))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadUserData(); // Обновляем таблицу после сохранения
                    }
                }
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["id"].Value);
                string login = row.Cells["login"].Value.ToString();

                var result = MessageBox.Show(
                    $"Удалить клиента \"{login}\"?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (var connection = db.GetConnection())
                        {
                            connection.Open();
                            string query = "DELETE FROM `user` WHERE `id` = @id";
                            using (var command = new MySqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@id", id);
                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Клиент удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadUserData(); // Обновляем таблицу
                                }
                                else
                                {
                                    MessageBox.Show("Не удалось удалить.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}