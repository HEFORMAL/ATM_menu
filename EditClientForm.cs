using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Laba4WindowsForms
{
    public partial class EditClientForm : Form
    {
        private int _id;
        private TextBox txtLogin;
        private TextBox txtCalls;
        private Button btnSave;
        private Button btnCancel;

        public EditClientForm(int id, string login, string calls)
        {
            _id = id;

            InitializeComponent();

            txtLogin.Text = login;
            txtCalls.Text = calls;
        }

        private void InitializeComponent()
        {
            this.Text = "Редактирование клиента";
            this.Size = new System.Drawing.Size(300, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtLogin = new TextBox { Location = new System.Drawing.Point(80, 20), Width = 180 };

            Label lblCalls = new Label { Text = "Вызовы:", Location = new System.Drawing.Point(20, 50), AutoSize = true };
            txtCalls = new TextBox { Location = new System.Drawing.Point(80, 50), Width = 180 };

            btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(60, 90), Width = 80 };
            btnCancel = new Button { Text = "Отмена", Location = new System.Drawing.Point(150, 90), Width = 80 };

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblLogin, txtLogin, lblCalls, txtCalls, btnSave, btnCancel });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Логин не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtCalls.Text, out int callCount) || callCount < 0)
            {
                MessageBox.Show("Количество вызовов должно быть целым неотрицательным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var connection = Showclient.db.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE `user` SET `login` = @login, `call` = @call WHERE `id` = @id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", txtLogin.Text);
                        command.Parameters.AddWithValue("@call", callCount);
                        command.Parameters.AddWithValue("@id", _id);

                        if (command.ExecuteNonQuery() > 0)
                        {
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось сохранить изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}