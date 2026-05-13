using iTalk;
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
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void AnaSayfa_Load(object sender, EventArgs e)
        {

        }

        private void clsButtonGreen1_Click(object sender, EventArgs e)
        {
            string gorev = iTalk_TextBox_Small1.Text.Trim();

            if (gorev != "")
            {
                iTalk_Listview1.Items.Add(gorev);

                iTalk_TextBox_Small1.Text = "";
            }
            else
            {
                MessageBox.Show("Lütfen bir görev giriniz!");
            }


            iTalk_ProgressBar2.Maximum = iTalk_Listview1.Items.Count;

        }

        private void iTalk_ProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void clsButtonGrey1_Click(object sender, EventArgs e)
        {
            if (iTalk_Listview1.SelectedIndices.Count > 0)
            {
                iTalk_Listview1.Items.RemoveAt(iTalk_Listview1.SelectedIndices[0]);
            }
        }

        private void iTalk_Label1_Click(object sender, EventArgs e)
        {

        }

        private void iTalk_Listview1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void iTalk_Listview1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                if (iTalk_ProgressBar2.Value < iTalk_ProgressBar2.Maximum)
                {
                    iTalk_ProgressBar2.Value += 10;
                }
            }
            else
            {
                if (iTalk_ProgressBar2.Value >= 10)
                {
                    iTalk_ProgressBar2.Value -= 10;
                }
            }
        }

        private void clsNeoBuxTheme1_Resize(object sender, EventArgs e)
        {

        }

        private void clsNeoBuxTheme1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                List<string> liste = new List<string>();
                foreach (ListViewItem item in iTalk_Listview1.Items) { liste.Add(item.Text); }

                System.IO.File.WriteAllLines(saveFileDialog1.FileName, liste);
                this.Text = saveFileDialog1.FileName;
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                iTalk_Listview1.Items.Clear();
                string[] satirlar = System.IO.File.ReadAllLines(openFileDialog1.FileName);
                foreach (string s in satirlar) { iTalk_Listview1.Items.Add(s); }
                this.Text = openFileDialog1.FileName;
            }
        }

        private void iTalk_Listview1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void iTalk_Listview1_ItemCheck_1(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                if (iTalk_ProgressBar2.Value < iTalk_ProgressBar2.Maximum)
                {
                    iTalk_ProgressBar2.Value += 1;
                }
            }
            else
            {
                if (iTalk_ProgressBar2.Value > 0)
                {
                    iTalk_ProgressBar2.Value -= 1;
                }
            }
        }

        private void iTalk_TextBox_Small1_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
