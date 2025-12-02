using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace Laba4WindowsForms
{
    public partial class ADDPEOPLE : Form
    {
        public ADDPEOPLE()
        {
            InitializeComponent();
        }

        private void ADDPEOPLE_Load(object sender, EventArgs e)
        {

        }

        private void Username_TextChanged(object sender, EventArgs e)
        {

        }

        private void summcall_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonlogin_Click(object sender, EventArgs e)
        {
            if (Username.Text=="") 
            {
                MessageBox.Show("Введите имя");
                return;
            }

            if (summcall.Text == "") 
            {
                MessageBox.Show("Введите количество звонков");
                return;
            }
            if (!int.TryParse(summcall.Text, out int newCalls) || newCalls <= 0)
            {
                MessageBox.Show("Количество звонков должно быть положительным целым числом");
                return;
            }



            if (isUserExists())
            {
                UpdateExistingUser(newCalls);
                return;
            }



            using (DataBase db = new DataBase())
            {
                db.OpenConnection();
                using (var command = new MySqlCommand("INSERT INTO `user` (`login`, `call`) VALUES(@login,@call)", db.GetConnection()))
                {
                    
                    command.Parameters.Add("@login", MySqlDbType.VarChar).Value = Username.Text;
                    command.Parameters.Add("@call", MySqlDbType.VarChar).Value = summcall.Text;

                    try
                    {
                        if (command.ExecuteNonQuery() == 1)
                        {
                            MessageBox.Show("Клиент был добавлен");
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }

            
        }
        private void UpdateExistingUser(int additionalCalls)
        {
            using (DataBase db = new DataBase())
            {
                db.OpenConnection();
                
                using (var command = new MySqlCommand("UPDATE `user` SET `call` = `call` + @add WHERE `login` = @login", db.GetConnection()))
                {
                    command.Parameters.Add("@login", MySqlDbType.VarChar).Value = Username.Text;
                    command.Parameters.Add("@add", MySqlDbType.Int32).Value = additionalCalls;


                    try
                    {
                        if (command.ExecuteNonQuery() >= 1)
                        {
                            MessageBox.Show("Звонки добавлены существующему клиенту!");
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Не получилось обновить");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении: {ex.Message}");
                    }
                }
            }
        }

        public Boolean isUserExists()
        {
            DataBase db = new DataBase();
            db.OpenConnection();

            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `user` WHERE `login` = @uL", db.GetConnection());
            command.Parameters.Add("uL", MySqlDbType.VarChar).Value = Username.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Есть чел");

                return true;
            }
            else
            {
                MessageBox.Show("Нету чела");
                return false;
            }
        }
    }
}
