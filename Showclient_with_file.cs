using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba4WindowsForms
{
    public partial class Showclient_with_file : Form
    {
        public Showclient_with_file()
        {
            InitializeComponent();

            
            dataGridView1.ReadOnly = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;

            
            if (dataGridView1.Columns.Count > 0)
                dataGridView1.Columns[0].ReadOnly = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void back_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void ADD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите количество звонков");
                return;
            }

            string name = textBox1.Text.Trim();
            if (!int.TryParse(textBox2.Text, out int call) || call <= 0)
            {
                MessageBox.Show("Количество звонков должно быть положительным целым числом");
                return;
            }

            
            int id = dataGridView1.Rows.Count == 0 ? 1 : dataGridView1.Rows.Count + 1;

            dataGridView1.Rows.Add(id, name, call);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления");
                return;
            }

            int rowIndex = dataGridView1.SelectedCells[0].RowIndex;
            dataGridView1.Rows.RemoveAt(rowIndex);

           
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = i + 1;
            }
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(openFileDialog1.FileName, Encoding.UTF8);
                    dataGridView1.Rows.Clear();

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(';');
                        var row = new DataGridViewRow();

                        
                        DataGridViewCell[] cells = new DataGridViewCell[parts.Length];
                        for (int j = 0; j < parts.Length && j < dataGridView1.ColumnCount; j++)
                        {
                            string value = parts[j].Replace("etot_simvol", ";");
                            cells[j] = new DataGridViewTextBoxCell { Value = value };
                        }

                     
                        for (int j = parts.Length; j < dataGridView1.ColumnCount; j++)
                        {
                            cells[j] = new DataGridViewTextBoxCell { Value = "" };
                        }

                        row.Cells.AddRange(cells);
                        dataGridView1.Rows.Add(row);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке файла:\n" + ex.Message);
                }
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog1.FileName, false, Encoding.UTF8))
                    {
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.IsNewRow) continue; 

                            List<string> cells = new List<string>();
                            for (int j = 0; j < dataGridView1.ColumnCount; j++)
                            {
                                string cellValue = row.Cells[j].Value?.ToString() ?? "";
                                cells.Add(cellValue.Replace(";", "etot_simvol"));
                            }
                            writer.WriteLine(string.Join(";", cells));
                        }
                    }

                    MessageBox.Show("Файл успешно сохранён.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла:\n" + ex.Message);
                }
            }
        }
    }
}