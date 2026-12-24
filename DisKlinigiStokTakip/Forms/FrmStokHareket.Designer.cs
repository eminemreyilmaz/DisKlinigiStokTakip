#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmStokHareket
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
            lblAltBilgi = new Label();
            lblBaslik = new Label();
            pnlSol = new Panel();
            btnTemizle = new Button();
            btnKaydet = new Button();
            txtAciklama = new TextBox();
            lblAciklama = new Label();
            lblTahminiStok = new Label();
            numMiktar = new NumericUpDown();
            lblMiktar = new Label();
            rbCikis = new RadioButton();
            rbGiris = new RadioButton();
            lblIslemTipi = new Label();
            pnlStokOzet = new Panel();
            lblKritikBilgi = new Label();
            lblMevcutStokDeger = new Label();
            lblMevcutStokBaslik = new Label();
            cmbMalzeme = new ComboBox();
            lblMalzeme = new Label();
            lblFormBaslik = new Label();
            pnlSag = new Panel();
            dgvHareketler = new DataGridView();
            lblSonHareketler = new Label();

            pnlUst.SuspendLayout();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMiktar).BeginInit();
            pnlStokOzet.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).BeginInit();
            SuspendLayout();

            // pnlUst
            pnlUst.BackColor = Color.FromArgb(15, 76, 129);
            pnlUst.Controls.Add(lblAltBilgi);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1120, 60);

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Stok Giriş / Çıkış";

            lblAltBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAltBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAltBilgi.ForeColor = Color.FromArgb(220, 235, 248);
            lblAltBilgi.Location = new Point(740, 18);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(360, 24);
            lblAltBilgi.Text = "İşlemi yapan: -";
            lblAltBilgi.TextAlign = ContentAlignment.MiddleRight;

            // pnlSol
            pnlSol.AutoScroll = true;
            pnlSol.BackColor = Color.White;
            pnlSol.Controls.Add(btnTemizle);
            pnlSol.Controls.Add(btnKaydet);
            pnlSol.Controls.Add(txtAciklama);
            pnlSol.Controls.Add(lblAciklama);
            pnlSol.Controls.Add(lblTahminiStok);
            pnlSol.Controls.Add(numMiktar);
            pnlSol.Controls.Add(lblMiktar);
            pnlSol.Controls.Add(rbCikis);
            pnlSol.Controls.Add(rbGiris);
            pnlSol.Controls.Add(lblIslemTipi);
            pnlSol.Controls.Add(pnlStokOzet);
            pnlSol.Controls.Add(cmbMalzeme);
            pnlSol.Controls.Add(lblMalzeme);
            pnlSol.Controls.Add(lblFormBaslik);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 60);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(0, 0, 0, 16);
            pnlSol.Size = new Size(380, 580);

            lblFormBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormBaslik.ForeColor = Color.FromArgb(15, 76, 129);
            lblFormBaslik.Location = new Point(20, 16);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(340, 26);
            lblFormBaslik.Text = "Yeni Stok Hareketi";

            lblMalzeme.AutoSize = true;
            lblMalzeme.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMalzeme.ForeColor = Color.FromArgb(50, 60, 70);
            lblMalzeme.Location = new Point(20, 54);
            lblMalzeme.Text = "Malzeme Seçin *";

            cmbMalzeme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMalzeme.Font = new Font("Segoe UI", 10F);
            cmbMalzeme.Location = new Point(20, 78);
            cmbMalzeme.Name = "cmbMalzeme";
            cmbMalzeme.Size = new Size(336, 25);

            // pnlStokOzet
            pnlStokOzet.BackColor = Color.FromArgb(240, 246, 252);
            pnlStokOzet.BorderStyle = BorderStyle.FixedSingle;
            pnlStokOzet.Controls.Add(lblKritikBilgi);
            pnlStokOzet.Controls.Add(lblMevcutStokDeger);
            pnlStokOzet.Controls.Add(lblMevcutStokBaslik);
            pnlStokOzet.Location = new Point(20, 114);
            pnlStokOzet.Name = "pnlStokOzet";
            pnlStokOzet.Size = new Size(336, 70);

            lblMevcutStokBaslik.AutoSize = true;
            lblMevcutStokBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMevcutStokBaslik.ForeColor = Color.FromArgb(90, 105, 120);
            lblMevcutStokBaslik.Location = new Point(12, 8);
            lblMevcutStokBaslik.Text = "MEVCUT STOK";

            lblMevcutStokDeger.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblMevcutStokDeger.ForeColor = Color.FromArgb(15, 76, 129);
            lblMevcutStokDeger.Location = new Point(10, 28);
            lblMevcutStokDeger.Name = "lblMevcutStokDeger";
            lblMevcutStokDeger.Size = new Size(190, 30);
            lblMevcutStokDeger.Text = "-";

            lblKritikBilgi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKritikBilgi.ForeColor = Color.FromArgb(140, 70, 0);
            lblKritikBilgi.Location = new Point(202, 33);
            lblKritikBilgi.Name = "lblKritikBilgi";
            lblKritikBilgi.Size = new Size(122, 22);
            lblKritikBilgi.Text = "Kritik: -";
            lblKritikBilgi.TextAlign = ContentAlignment.MiddleRight;

            lblIslemTipi.AutoSize = true;
            lblIslemTipi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIslemTipi.ForeColor = Color.FromArgb(50, 60, 70);
            lblIslemTipi.Location = new Point(20, 198);
            lblIslemTipi.Text = "İşlem Tipi *";

            rbGiris.AutoSize = true;
            rbGiris.Checked = true;
            rbGiris.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rbGiris.ForeColor = Color.FromArgb(25, 110, 50);
            rbGiris.Location = new Point(20, 224);
            rbGiris.Name = "rbGiris";
            rbGiris.TabStop = true;
            rbGiris.Text = "Stok Girişi (+)";

            rbCikis.AutoSize = true;
            rbCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rbCikis.ForeColor = Color.FromArgb(170, 45, 45);
            rbCikis.Location = new Point(185, 224);
            rbCikis.Name = "rbCikis";
            rbCikis.Text = "Stok Çıkışı (-)";

            lblMiktar.AutoSize = true;
            lblMiktar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMiktar.ForeColor = Color.FromArgb(50, 60, 70);
            lblMiktar.Location = new Point(20, 260);
            lblMiktar.Text = "Miktar *";

            numMiktar.Font = new Font("Segoe UI", 11F);
            numMiktar.Location = new Point(20, 284);
            numMiktar.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMiktar.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(336, 27);
            numMiktar.Value = new decimal(new int[] { 1, 0, 0, 0 });

            lblTahminiStok.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTahminiStok.ForeColor = Color.FromArgb(25, 110, 50);
            lblTahminiStok.Location = new Point(20, 318);
            lblTahminiStok.Name = "lblTahminiStok";
            lblTahminiStok.Size = new Size(336, 24);
            lblTahminiStok.Text = "İşlem sonrası stok: -";

            lblAciklama.AutoSize = true;
            lblAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAciklama.ForeColor = Color.FromArgb(50, 60, 70);
            lblAciklama.Location = new Point(20, 352);
            lblAciklama.Text = "Açıklama (Fatura no, kullanım sebebi vb.)";

            txtAciklama.Font = new Font("Segoe UI", 9.5F);
            txtAciklama.Location = new Point(20, 376);
            txtAciklama.MaxLength = 255;
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Örn: Yeni tedarik alımı veya klinik içi kullanım...";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(336, 78);

            btnKaydet.BackColor = Color.FromArgb(39, 134, 72);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(20, 472);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(204, 42);
            btnKaydet.Text = "Girişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(234, 472);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(122, 42);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            // pnlSag
            pnlSag.Controls.Add(dgvHareketler);
            pnlSag.Controls.Add(lblSonHareketler);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(380, 60);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(16, 12, 16, 16);
            pnlSag.Size = new Size(740, 580);

            lblSonHareketler.Dock = DockStyle.Top;
            lblSonHareketler.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblSonHareketler.ForeColor = Color.FromArgb(35, 55, 75);
            lblSonHareketler.Location = new Point(16, 12);
            lblSonHareketler.Name = "lblSonHareketler";
            lblSonHareketler.Padding = new Padding(0, 0, 0, 8);
            lblSonHareketler.Size = new Size(708, 36);
            lblSonHareketler.Text = "Son 25 Stok Hareketi";
            lblSonHareketler.TextAlign = ContentAlignment.BottomLeft;

            dgvHareketler.AllowUserToAddRows = false;
            dgvHareketler.AllowUserToDeleteRows = false;
            dgvHareketler.AllowUserToResizeRows = false;
            dgvHareketler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHareketler.BackgroundColor = Color.White;
            dgvHareketler.BorderStyle = BorderStyle.FixedSingle;
            dgvHareketler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
            dgvHareketler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvHareketler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHareketler.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
            dgvHareketler.ColumnHeadersHeight = 36;
            dgvHareketler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvHareketler.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvHareketler.Dock = DockStyle.Fill;
            dgvHareketler.EnableHeadersVisualStyles = false;
            dgvHareketler.GridColor = Color.FromArgb(225, 232, 240);
            dgvHareketler.Location = new Point(16, 48);
            dgvHareketler.MultiSelect = false;
            dgvHareketler.Name = "dgvHareketler";
            dgvHareketler.ReadOnly = true;
            dgvHareketler.RowHeadersVisible = false;
            dgvHareketler.RowTemplate.Height = 30;
            dgvHareketler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHareketler.Size = new Size(708, 516);

            // FrmStokHareket
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1120, 640);
            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
            Controls.Add(pnlUst);
            MinimumSize = new Size(940, 560);
            Name = "FrmStokHareket";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diş Kliniği - Stok Giriş / Çıkış";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMiktar).EndInit();
            pnlStokOzet.ResumeLayout(false);
            pnlStokOzet.PerformLayout();
            pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst = null!;
        private Label lblBaslik = null!;
        private Label lblAltBilgi = null!;
        private Panel pnlSol = null!;
        private Label lblFormBaslik = null!;
        private Label lblMalzeme = null!;
        private ComboBox cmbMalzeme = null!;
        private Panel pnlStokOzet = null!;
        private Label lblMevcutStokBaslik = null!;
        private Label lblMevcutStokDeger = null!;
        private Label lblKritikBilgi = null!;
        private Label lblIslemTipi = null!;
        private RadioButton rbGiris = null!;
        private RadioButton rbCikis = null!;
        private Label lblMiktar = null!;
        private NumericUpDown numMiktar = null!;
        private Label lblTahminiStok = null!;
        private Label lblAciklama = null!;
        private TextBox txtAciklama = null!;
        private Button btnKaydet = null!;
        private Button btnTemizle = null!;
        private Panel pnlSag = null!;
        private Label lblSonHareketler = null!;
        private DataGridView dgvHareketler = null!;
    }
}