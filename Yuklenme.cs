using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace To_Do_List
{
    public partial class Yuklenme : Form
    {
        public Yuklenme()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
        private void Yuklenme_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
}
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
             progressBar1.Value += 2;

             label1.Text = "%" + progressBar1.Value.ToString();
    }
            else
            {
            timer1.Enabled = false;

        Login loginSayfasi = new Login();
                loginSayfasi.Show();

                this.Hide();
            }
        }
    }
}
