using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba4WindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            ADDPEOPLE click_ADD = new ADDPEOPLE();
            click_ADD.ShowDialog();
            Show();
        }

        private void ShowClient_Click(object sender, EventArgs e)
        {
            this.Hide();
            var showclient = new Showclient();
            showclient.FormClosed += (s, args) => this.Show();
            showclient.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        

        private void ShowPeople_with_faile_Click(object sender, EventArgs e)
        {
            Hide();
            Showclient_with_file click_ADD = new Showclient_with_file();
            click_ADD.ShowDialog();
            Show();

        }
    }
}
