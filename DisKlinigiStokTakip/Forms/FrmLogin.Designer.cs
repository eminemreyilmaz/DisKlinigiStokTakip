namespace DisKlinigiStokTakip.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(15, 76, 129);
            lblBaslik.Location = new Point(35, 30);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(350, 32);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Diş Kliniği Malzeme Takip";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblAltBaslik
            //
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(90, 105, 120);
            lblAltBaslik.Location = new Point(35, 64);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(350, 22);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Lütfen kullanıcı bilgilerinizle giriş yapın";
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(50, 60, 70);
            lblKullaniciAdi.Location = new Point(50, 108);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(88, 17);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.Location = new Point(50, 132);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(320, 27);
            txtKullaniciAdi.TabIndex = 3;
            //
            // lblSifre
            //
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(50, 60, 70);
            lblSifre.Location = new Point(50, 174);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(37, 17);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(50, 198);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(320, 27);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            //
            // btnGiris
            //
            btnGiris.BackColor = Color.FromArgb(15, 76, 129);
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(50, 248);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(320, 42);
            btnGiris.TabIndex = 6;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            //
            // FrmLogin
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(420, 325);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Diş Kliniği - Giriş";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik = null!;
        private Label lblAltBaslik = null!;
        private Label lblKullaniciAdi = null!;
        private TextBox txtKullaniciAdi = null!;
        private Label lblSifre = null!;
        private TextBox txtSifre = null!;
        private Button btnGiris = null!;
    }
}