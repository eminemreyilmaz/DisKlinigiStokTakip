#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmKategoriler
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
            lblBilgiNotu = new Label();
            btnTemizle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            txtKategoriAdi = new TextBox();
            lblKategoriAdi = new Label();
            lblFormBaslik = new Label();
            pnlOrta = new Panel();
            dgvKategoriler = new DataGridView();
            pnlArama = new Panel();
            btnAraTemizle = new Button();
            txtAra = new TextBox();
            lblAra = new Label();

            pnlUst.SuspendLayout();
            pnlSag.SuspendLayout();
            pnlOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).BeginInit();
            pnlArama.SuspendLayout();
            SuspendLayout();

            // pnlUst
            pnlUst.BackColor = Color.FromArgb(15, 76, 129);
            pnlUst.Controls.Add(lblToplamKayit);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(980, 60);

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Kategori Yönetimi";

            lblToplamKayit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblToplamKayit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToplamKayit.ForeColor = Color.FromArgb(220, 235, 248);
            lblToplamKayit.Location = new Point(780, 18);
            lblToplamKayit.Name = "lblToplamKayit";
            lblToplamKayit.Size = new Size(180, 25);
            lblToplamKayit.Text = "0 kayıt";
            lblToplamKayit.TextAlign = ContentAlignment.MiddleRight;

            // pnlSag
            pnlSag.AutoScroll = true;
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(lblBilgiNotu);
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(txtKategoriAdi);
            pnlSag.Controls.Add(lblKategoriAdi);
            pnlSag.Controls.Add(lblFormBaslik);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(640, 60);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(0, 0, 0, 16);
            pnlSag.Size = new Size(340, 500);

            lblFormBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormBaslik.ForeColor = Color.FromArgb(15, 76, 129);
            lblFormBaslik.Location = new Point(20, 20);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(296, 28);
            lblFormBaslik.Text = "Yeni Kategori Ekle";

            lblKategoriAdi.AutoSize = true;
            lblKategoriAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategoriAdi.ForeColor = Color.FromArgb(50, 60, 70);
            lblKategoriAdi.Location = new Point(20, 62);
            lblKategoriAdi.Text = "Kategori Adı *";

            txtKategoriAdi.Font = new Font("Segoe UI", 10F);
            txtKategoriAdi.Location = new Point(20, 86);
            txtKategoriAdi.MaxLength = 80;
            txtKategoriAdi.Name = "txtKategoriAdi";
            txtKategoriAdi.PlaceholderText = "Örn: Ortodonti, Radyoloji...";
            txtKategoriAdi.Size = new Size(296, 25);

            btnEkle.BackColor = Color.FromArgb(39, 134, 72);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(20, 132);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(142, 38);
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;

            btnGuncelle.BackColor = Color.FromArgb(15, 76, 129);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.Enabled = false;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(174, 132);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(142, 38);
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;

            btnSil.BackColor = Color.FromArgb(185, 50, 50);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Enabled = false;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(20, 180);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(142, 38);
            btnSil.Text = "Seçiliyi Sil";
            btnSil.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(174, 180);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(142, 38);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            lblBilgiNotu.Font = new Font("Segoe UI", 9F);
            lblBilgiNotu.ForeColor = Color.FromArgb(100, 112, 125);
            lblBilgiNotu.Location = new Point(20, 238);
            lblBilgiNotu.Name = "lblBilgiNotu";
            lblBilgiNotu.Size = new Size(296, 80);
            lblBilgiNotu.Text = "Not: Aynı isimde birden fazla kategori eklenemez. İçinde malzeme bulunan kategoriler silinemez; önce malzemelerin kategorisini değiştirmeniz gerekir.";

            // pnlOrta
            pnlOrta.Controls.Add(dgvKategoriler);
            pnlOrta.Controls.Add(pnlArama);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Location = new Point(0, 60);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Padding = new Padding(16, 12, 12, 16);
            pnlOrta.Size = new Size(640, 500);

            // pnlArama
            pnlArama.Controls.Add(btnAraTemizle);
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 12);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(612, 48);

            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAra.ForeColor = Color.FromArgb(50, 60, 70);
            lblAra.Location = new Point(0, 12);
            lblAra.Text = "Ara:";

            txtAra.Font = new Font("Segoe UI", 10F);
            txtAra.Location = new Point(40, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Kategori adı ara...";
            txtAra.Size = new Size(260, 25);

            btnAraTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnAraTemizle.Cursor = Cursors.Hand;
            btnAraTemizle.FlatAppearance.BorderSize = 0;
            btnAraTemizle.FlatStyle = FlatStyle.Flat;
            btnAraTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAraTemizle.ForeColor = Color.White;
            btnAraTemizle.Location = new Point(312, 7);
            btnAraTemizle.Name = "btnAraTemizle";
            btnAraTemizle.Size = new Size(85, 28);
            btnAraTemizle.Text = "Temizle";
            btnAraTemizle.UseVisualStyleBackColor = false;

            // dgvKategoriler
            dgvKategoriler.AllowUserToAddRows = false;
            dgvKategoriler.AllowUserToDeleteRows = false;
            dgvKategoriler.AllowUserToResizeRows = false;
            dgvKategoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKategoriler.BackgroundColor = Color.White;
            dgvKategoriler.BorderStyle = BorderStyle.FixedSingle;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
            dgvKategoriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvKategoriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            dgvKategoriler.ColumnHeadersHeight = 42;
            dgvKategoriler.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvKategoriler.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            dgvKategoriler.Dock = DockStyle.Fill;
            dgvKategoriler.EnableHeadersVisualStyles = false;
            dgvKategoriler.GridColor = Color.FromArgb(225, 232, 240);
            dgvKategoriler.Location = new Point(16, 60);
            dgvKategoriler.MultiSelect = false;
            dgvKategoriler.Name = "dgvKategoriler";
            dgvKategoriler.ReadOnly = true;
            dgvKategoriler.RowHeadersVisible = false;
            dgvKategoriler.RowTemplate.Height = 32;
            dgvKategoriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKategoriler.Size = new Size(612, 424);

            // FrmKategoriler
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(980, 560);
            Controls.Add(pnlOrta);
            Controls.Add(pnlSag);
            Controls.Add(pnlUst);
            MinimumSize = new Size(820, 480);
            Name = "FrmKategoriler";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diş Kliniği - Kategori Yönetimi";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            pnlOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).EndInit();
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
        private Label lblKategoriAdi = null!;
        private TextBox txtKategoriAdi = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
        private Label lblBilgiNotu = null!;
        private Panel pnlOrta = null!;
        private Panel pnlArama = null!;
        private Label lblAra = null!;
        private TextBox txtAra = null!;
        private Button btnAraTemizle = null!;
        private DataGridView dgvKategoriler = null!;
    }
}