#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmTedarikciler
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
            pnlUst = new Panel();
            lblToplamKayit = new Label();
            lblBaslik = new Label();
            pnlSag = new Panel();
            btnTemizle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            txtAdres = new TextBox();
            lblAdres = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtTelefon = new TextBox();
            lblTelefon = new Label();
            txtYetkili = new TextBox();
            lblYetkili = new Label();
            txtFirmaAdi = new TextBox();
            lblFirmaAdi = new Label();
            lblFormBaslik = new Label();
            pnlOrta = new Panel();
            dgvTedarikciler = new DataGridView();
            pnlArama = new Panel();
            btnAraTemizle = new Button();
            txtAra = new TextBox();
            lblAra = new Label();

            pnlUst.SuspendLayout();
            pnlSag.SuspendLayout();
            pnlOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTedarikciler).BeginInit();
            pnlArama.SuspendLayout();
            SuspendLayout();

            // pnlUst
            pnlUst.BackColor = Color.FromArgb(15, 76, 129);
            pnlUst.Controls.Add(lblToplamKayit);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1220, 60);

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Tedarikçi Yönetimi";

            lblToplamKayit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblToplamKayit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToplamKayit.ForeColor = Color.FromArgb(220, 235, 248);
            lblToplamKayit.Location = new Point(1020, 18);
            lblToplamKayit.Name = "lblToplamKayit";
            lblToplamKayit.Size = new Size(180, 25);
            lblToplamKayit.Text = "0 kayıt";
            lblToplamKayit.TextAlign = ContentAlignment.MiddleRight;

            // pnlSag
            pnlSag.AutoScroll = true;
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(txtAdres);
            pnlSag.Controls.Add(lblAdres);
            pnlSag.Controls.Add(txtEmail);
            pnlSag.Controls.Add(lblEmail);
            pnlSag.Controls.Add(txtTelefon);
            pnlSag.Controls.Add(lblTelefon);
            pnlSag.Controls.Add(txtYetkili);
            pnlSag.Controls.Add(lblYetkili);
            pnlSag.Controls.Add(txtFirmaAdi);
            pnlSag.Controls.Add(lblFirmaAdi);
            pnlSag.Controls.Add(lblFormBaslik);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(870, 60);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(0, 0, 0, 16);
            pnlSag.Size = new Size(350, 590);

            lblFormBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormBaslik.ForeColor = Color.FromArgb(15, 76, 129);
            lblFormBaslik.Location = new Point(20, 16);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(306, 26);
            lblFormBaslik.Text = "Yeni Tedarikçi Ekle";

            lblFirmaAdi.AutoSize = true;
            lblFirmaAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFirmaAdi.ForeColor = Color.FromArgb(50, 60, 70);
            lblFirmaAdi.Location = new Point(20, 52);
            lblFirmaAdi.Text = "Firma Adı *";

            txtFirmaAdi.Font = new Font("Segoe UI", 9.5F);
            txtFirmaAdi.Location = new Point(20, 74);
            txtFirmaAdi.MaxLength = 120;
            txtFirmaAdi.Name = "txtFirmaAdi";
            txtFirmaAdi.Size = new Size(306, 24);

            lblYetkili.AutoSize = true;
            lblYetkili.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYetkili.ForeColor = Color.FromArgb(50, 60, 70);
            lblYetkili.Location = new Point(20, 110);
            lblYetkili.Text = "Yetkili Kişi";

            txtYetkili.Font = new Font("Segoe UI", 9.5F);
            txtYetkili.Location = new Point(20, 132);
            txtYetkili.MaxLength = 80;
            txtYetkili.Name = "txtYetkili";
            txtYetkili.Size = new Size(306, 24);

            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTelefon.ForeColor = Color.FromArgb(50, 60, 70);
            lblTelefon.Location = new Point(20, 168);
            lblTelefon.Text = "Telefon";

            txtTelefon.Font = new Font("Segoe UI", 9.5F);
            txtTelefon.Location = new Point(20, 190);
            txtTelefon.MaxLength = 25;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Örn: 0212 555 00 00";
            txtTelefon.Size = new Size(306, 24);

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(50, 60, 70);
            lblEmail.Location = new Point(20, 226);
            lblEmail.Text = "E-posta";

            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(20, 248);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ornek@firma.com";
            txtEmail.Size = new Size(306, 24);

            lblAdres.AutoSize = true;
            lblAdres.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAdres.ForeColor = Color.FromArgb(50, 60, 70);
            lblAdres.Location = new Point(20, 284);
            lblAdres.Text = "Adres";

            txtAdres.Font = new Font("Segoe UI", 9.5F);
            txtAdres.Location = new Point(20, 306);
            txtAdres.MaxLength = 255;
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.ScrollBars = ScrollBars.Vertical;
            txtAdres.Size = new Size(306, 86);

            btnEkle.BackColor = Color.FromArgb(39, 134, 72);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(20, 412);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(146, 38);
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;

            btnGuncelle.BackColor = Color.FromArgb(15, 76, 129);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.Enabled = false;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(180, 412);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(146, 38);
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;

            btnSil.BackColor = Color.FromArgb(185, 50, 50);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Enabled = false;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(20, 460);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(146, 38);
            btnSil.Text = "Seçiliyi Sil";
            btnSil.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(180, 460);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(146, 38);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            // pnlOrta
            pnlOrta.Controls.Add(dgvTedarikciler);
            pnlOrta.Controls.Add(pnlArama);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Location = new Point(0, 60);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Padding = new Padding(16, 12, 12, 16);
            pnlOrta.Size = new Size(870, 590);

            // pnlArama
            pnlArama.Controls.Add(btnAraTemizle);
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 12);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(842, 48);

            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAra.ForeColor = Color.FromArgb(50, 60, 70);
            lblAra.Location = new Point(0, 12);
            lblAra.Text = "Ara:";

            txtAra.Font = new Font("Segoe UI", 10F);
            txtAra.Location = new Point(40, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Firma, yetkili, telefon, e-posta veya adres...";
            txtAra.Size = new Size(320, 25);

            btnAraTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnAraTemizle.Cursor = Cursors.Hand;
            btnAraTemizle.FlatAppearance.BorderSize = 0;
            btnAraTemizle.FlatStyle = FlatStyle.Flat;
            btnAraTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAraTemizle.ForeColor = Color.White;
            btnAraTemizle.Location = new Point(372, 7);
            btnAraTemizle.Name = "btnAraTemizle";
            btnAraTemizle.Size = new Size(85, 28);
            btnAraTemizle.Text = "Temizle";
            btnAraTemizle.UseVisualStyleBackColor = false;

            // dgvTedarikciler
            dgvTedarikciler.AllowUserToAddRows = false;
            dgvTedarikciler.AllowUserToDeleteRows = false;
            dgvTedarikciler.AllowUserToResizeRows = false;
            dgvTedarikciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTedarikciler.BackgroundColor = Color.White;
            dgvTedarikciler.BorderStyle = BorderStyle.FixedSingle;
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTedarikciler.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
            dgvTedarikciler.ColumnHeadersHeight = 42;
            dgvTedarikciler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvTedarikciler.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvTedarikciler.Dock = DockStyle.Fill;
            dgvTedarikciler.EnableHeadersVisualStyles = false;
            dgvTedarikciler.GridColor = Color.FromArgb(225, 232, 240);
            dgvTedarikciler.Location = new Point(16, 60);
            dgvTedarikciler.MultiSelect = false;
            dgvTedarikciler.Name = "dgvTedarikciler";
            dgvTedarikciler.ReadOnly = true;
            dgvTedarikciler.RowHeadersVisible = false;
            dgvTedarikciler.RowTemplate.Height = 32;
            dgvTedarikciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTedarikciler.Size = new Size(842, 514);

            // FrmTedarikciler
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1220, 650);
            Controls.Add(pnlOrta);
            Controls.Add(pnlSag);
            Controls.Add(pnlUst);
            MinimumSize = new Size(1000, 560);
            Name = "FrmTedarikciler";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diş Kliniği - Tedarikçi Yönetimi";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            pnlOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTedarikciler).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst = null!;
        private Label lblBaslik = null!;
        private Label lblToplamKayit = null!;
        private Panel pnlSag = null!;
        private Label lblFormBaslik = null!;
        private Label lblFirmaAdi = null!;
        private TextBox txtFirmaAdi = null!;
        private Label lblYetkili = null!;
        private TextBox txtYetkili = null!;
        private Label lblTelefon = null!;
        private TextBox txtTelefon = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblAdres = null!;
        private TextBox txtAdres = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
        private Panel pnlOrta = null!;
        private Panel pnlArama = null!;
        private Label lblAra = null!;
        private TextBox txtAra = null!;
        private Button btnAraTemizle = null!;
        private DataGridView dgvTedarikciler = null!;
    }
}