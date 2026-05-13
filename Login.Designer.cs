namespace To_Do_List
{
    partial class Login
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.clsNeoBuxTheme1 = new CS_ClassLibraryTester.clsNeoBuxTheme();
            this.iTalk_HeaderLabel1 = new iTalk.iTalk_HeaderLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.iTalk_Label2 = new iTalk.iTalk_Label();
            this.iTalk_Label1 = new iTalk.iTalk_Label();
            this.iTalk_TextBox_Small2 = new iTalk.iTalk_TextBox_Small();
            this.iTalk_TextBox_Small1 = new iTalk.iTalk_TextBox_Small();
            this.clsControlMenu1 = new CS_ClassLibraryTester.clsControlMenu();
            this.clsNeoBuxTheme1.SuspendLayout();
            this.SuspendLayout();
            // 
            // clsNeoBuxTheme1
            // 
            this.clsNeoBuxTheme1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(242)))));
            this.clsNeoBuxTheme1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.clsNeoBuxTheme1.Controls.Add(this.iTalk_HeaderLabel1);
            this.clsNeoBuxTheme1.Controls.Add(this.button1);
            this.clsNeoBuxTheme1.Controls.Add(this.iTalk_Label2);
            this.clsNeoBuxTheme1.Controls.Add(this.iTalk_Label1);
            this.clsNeoBuxTheme1.Controls.Add(this.iTalk_TextBox_Small2);
            this.clsNeoBuxTheme1.Controls.Add(this.iTalk_TextBox_Small1);
            this.clsNeoBuxTheme1.Controls.Add(this.clsControlMenu1);
            this.clsNeoBuxTheme1.Customization = "AAAA/w==";
            this.clsNeoBuxTheme1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clsNeoBuxTheme1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clsNeoBuxTheme1.Image = null;
            this.clsNeoBuxTheme1.Location = new System.Drawing.Point(0, 0);
            this.clsNeoBuxTheme1.Movable = true;
            this.clsNeoBuxTheme1.Name = "clsNeoBuxTheme1";
            this.clsNeoBuxTheme1.NoRounding = false;
            this.clsNeoBuxTheme1.Sizable = true;
            this.clsNeoBuxTheme1.Size = new System.Drawing.Size(800, 450);
            this.clsNeoBuxTheme1.SmartBounds = true;
            this.clsNeoBuxTheme1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.clsNeoBuxTheme1.TabIndex = 0;
            this.clsNeoBuxTheme1.Text = "clsNeoBuxTheme1";
            this.clsNeoBuxTheme1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.clsNeoBuxTheme1.Transparent = false;
            // 
            // iTalk_HeaderLabel1
            // 
            this.iTalk_HeaderLabel1.AutoSize = true;
            this.iTalk_HeaderLabel1.BackColor = System.Drawing.Color.Transparent;
            this.iTalk_HeaderLabel1.Font = new System.Drawing.Font("Segoe UI", 25F);
            this.iTalk_HeaderLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iTalk_HeaderLabel1.Location = new System.Drawing.Point(265, 62);
            this.iTalk_HeaderLabel1.Name = "iTalk_HeaderLabel1";
            this.iTalk_HeaderLabel1.Size = new System.Drawing.Size(0, 57);
            this.iTalk_HeaderLabel1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(409, 294);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(98, 37);
            this.button1.TabIndex = 7;
            this.button1.Text = "Giriş";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // iTalk_Label2
            // 
            this.iTalk_Label2.AutoSize = true;
            this.iTalk_Label2.BackColor = System.Drawing.Color.Transparent;
            this.iTalk_Label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.iTalk_Label2.ForeColor = System.Drawing.Color.Black;
            this.iTalk_Label2.Location = new System.Drawing.Point(285, 236);
            this.iTalk_Label2.Name = "iTalk_Label2";
            this.iTalk_Label2.Size = new System.Drawing.Size(36, 18);
            this.iTalk_Label2.TabIndex = 6;
            this.iTalk_Label2.Text = "Şifre";
            // 
            // iTalk_Label1
            // 
            this.iTalk_Label1.AutoSize = true;
            this.iTalk_Label1.BackColor = System.Drawing.Color.Transparent;
            this.iTalk_Label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.iTalk_Label1.ForeColor = System.Drawing.Color.Black;
            this.iTalk_Label1.Location = new System.Drawing.Point(241, 186);
            this.iTalk_Label1.Name = "iTalk_Label1";
            this.iTalk_Label1.Size = new System.Drawing.Size(80, 18);
            this.iTalk_Label1.TabIndex = 5;
            this.iTalk_Label1.Text = "Kullanıcı Adı";
            // 
            // iTalk_TextBox_Small2
            // 
            this.iTalk_TextBox_Small2.BackColor = System.Drawing.Color.Transparent;
            this.iTalk_TextBox_Small2.Font = new System.Drawing.Font("Tahoma", 11F);
            this.iTalk_TextBox_Small2.ForeColor = System.Drawing.Color.DimGray;
            this.iTalk_TextBox_Small2.Location = new System.Drawing.Point(372, 221);
            this.iTalk_TextBox_Small2.MaxLength = 32767;
            this.iTalk_TextBox_Small2.Multiline = false;
            this.iTalk_TextBox_Small2.Name = "iTalk_TextBox_Small2";
            this.iTalk_TextBox_Small2.ReadOnly = false;
            this.iTalk_TextBox_Small2.Size = new System.Drawing.Size(182, 33);
            this.iTalk_TextBox_Small2.TabIndex = 4;
            this.iTalk_TextBox_Small2.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.iTalk_TextBox_Small2.UseSystemPasswordChar = false;
            // 
            // iTalk_TextBox_Small1
            // 
            this.iTalk_TextBox_Small1.BackColor = System.Drawing.Color.Transparent;
            this.iTalk_TextBox_Small1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.iTalk_TextBox_Small1.ForeColor = System.Drawing.Color.DimGray;
            this.iTalk_TextBox_Small1.Location = new System.Drawing.Point(372, 171);
            this.iTalk_TextBox_Small1.MaxLength = 32767;
            this.iTalk_TextBox_Small1.Multiline = false;
            this.iTalk_TextBox_Small1.Name = "iTalk_TextBox_Small1";
            this.iTalk_TextBox_Small1.ReadOnly = false;
            this.iTalk_TextBox_Small1.Size = new System.Drawing.Size(182, 33);
            this.iTalk_TextBox_Small1.TabIndex = 3;
            this.iTalk_TextBox_Small1.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.iTalk_TextBox_Small1.UseSystemPasswordChar = false;
            // 
            // clsControlMenu1
            // 
            this.clsControlMenu1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clsControlMenu1.Customization = "8u/v/////wD///8A";
            this.clsControlMenu1.Font = new System.Drawing.Font("Verdana", 8F);
            this.clsControlMenu1.Image = null;
            this.clsControlMenu1.Location = new System.Drawing.Point(689, 3);
            this.clsControlMenu1.Name = "clsControlMenu1";
            this.clsControlMenu1.NoRounding = false;
            this.clsControlMenu1.Size = new System.Drawing.Size(111, 32);
            this.clsControlMenu1.TabIndex = 2;
            this.clsControlMenu1.Text = "clsControlMenu1";
            this.clsControlMenu1.Transparent = false;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.clsNeoBuxTheme1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.clsNeoBuxTheme1.ResumeLayout(false);
            this.clsNeoBuxTheme1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CS_ClassLibraryTester.clsNeoBuxTheme clsNeoBuxTheme1;
        private CS_ClassLibraryTester.clsControlMenu clsControlMenu1;
        private iTalk.iTalk_HeaderLabel iTalk_HeaderLabel1;
        private System.Windows.Forms.Button button1;
        private iTalk.iTalk_Label iTalk_Label2;
        private iTalk.iTalk_Label iTalk_Label1;
        private iTalk.iTalk_TextBox_Small iTalk_TextBox_Small2;
        private iTalk.iTalk_TextBox_Small iTalk_TextBox_Small1;
    }
}

