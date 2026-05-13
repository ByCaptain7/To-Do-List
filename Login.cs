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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void clsNeoBuxTheme1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = iTalk_TextBox_Small1.Text;
            string sifre = iTalk_TextBox_Small2.Text;

            if (kullaniciAdi == "admin" && sifre == "1234")
            {

                AnaSayfa ana = new AnaSayfa();
                ana.Show();
                this.Hide();
            }
            else
            {

                iTalk_HeaderLabel1.Text = "Hatalı Giriş!";
                iTalk_HeaderLabel1.ForeColor = Color.Red;
    }
        }
    }
}
