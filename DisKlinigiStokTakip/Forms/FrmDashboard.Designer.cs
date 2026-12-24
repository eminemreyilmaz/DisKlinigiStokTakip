#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmDashboard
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
            pnlSol = new Panel();
            btnRaporlar = new Button();
            btnTedarikciler = new Button();
            btnKategoriler = new Button();
            btnStokHareket = new Button();
            btnMalzemeler = new Button();
            btnAnaSayfa = new Button();
            lblKullaniciBilgi = new Label();
            lblLogo = new Label();
            btnCikis = new Button();
            pnlIcerik = new Panel();
            dgvUyarilar = new DataGridView();
            lblTabloBaslik = new Label();
            tlpKartlar = new TableLayoutPanel();
            pnlKartToplam = new Panel();
            lblToplamBaslik = new Label();
            lblToplamSayi = new Label();
            barToplam = new Panel();
            pnlKartKritik = new Panel();
            lblKritikBaslik = new Label();
            lblKritikSayi = new Label();
            barKritik = new Panel();
            pnlKartSktYakin = new Panel();
            lblSktYakinBaslik = new Label();
            lblSktYakinSayi = new Label();
            barSktYakin = new Panel();
            pnlKartSktGecmis = new Panel();
            lblSktGecmisBaslik = new Label();
            lblSktGecmisSayi = new Label();
            barSktGecmis = new Panel();
            pnlUst = new Panel();
            btnYenile = new Button();
            lblSayfaBaslik = new Label();

            pnlSol.SuspendLayout();
            pnlIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyarilar).BeginInit();
            tlpKartlar.SuspendLayout();
            pnlKartToplam.SuspendLayout();
            pnlKartKritik.SuspendLayout();
            pnlKartSktYakin.SuspendLayout();
            pnlKartSktGecmis.SuspendLayout();
            pnlUst.SuspendLayout();
            SuspendLayout();

            // pnlSol
            pnlSol.BackColor = Color.FromArgb(15, 76, 129);
            pnlSol.Controls.Add(btnRaporlar);
            pnlSol.Controls.Add(btnTedarikciler);
            pnlSol.Controls.Add(btnKategoriler);
            pnlSol.Controls.Add(btnStokHareket);
            pnlSol.Controls.Add(btnMalzemeler);
            pnlSol.Controls.Add(btnAnaSayfa);
            pnlSol.Controls.Add(lblKullaniciBilgi);
            pnlSol.Controls.Add(lblLogo);
            pnlSol.Controls.Add(btnCikis);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(220, 650);
            pnlSol.TabIndex = 0;

            // lblLogo
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 76);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Diş Kliniği\r\nStok Takip";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // lblKullaniciBilgi
            lblKullaniciBilgi.BackColor = Color.FromArgb(12, 62, 106);
            lblKullaniciBilgi.Dock = DockStyle.Top;
            lblKullaniciBilgi.Font = new Font("Segoe UI", 9F);
            lblKullaniciBilgi.ForeColor = Color.FromArgb(220, 235, 248);
            lblKullaniciBilgi.Location = new Point(0, 76);
            lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            lblKullaniciBilgi.Padding = new Padding(14, 0, 10, 0);
            lblKullaniciBilgi.Size = new Size(220, 56);
            lblKullaniciBilgi.TabIndex = 1;
            lblKullaniciBilgi.Text = "Kullanıcı\r\nRol";
            lblKullaniciBilgi.TextAlign = ContentAlignment.MiddleLeft;

            // Menü Butonları
            btnAnaSayfa.BackColor = Color.FromArgb(28, 98, 158);
            btnAnaSayfa.Cursor = Cursors.Hand;
            btnAnaSayfa.Dock = DockStyle.Top;
            btnAnaSayfa.FlatAppearance.BorderSize = 0;
            btnAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnAnaSayfa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnaSayfa.ForeColor = Color.White;
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Padding = new Padding(16, 0, 0, 0);
            btnAnaSayfa.Size = new Size(220, 44);
            btnAnaSayfa.Text = "Ana Ekran";
            btnAnaSayfa.TextAlign = ContentAlignment.MiddleLeft;
            btnAnaSayfa.UseVisualStyleBackColor = false;

            btnMalzemeler.BackColor = Color.Transparent;
            btnMalzemeler.Cursor = Cursors.Hand;
            btnMalzemeler.Dock = DockStyle.Top;
            btnMalzemeler.FlatAppearance.BorderSize = 0;
            btnMalzemeler.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 90, 148);
            btnMalzemeler.FlatStyle = FlatStyle.Flat;
            btnMalzemeler.Font = new Font("Segoe UI", 10F);
            btnMalzemeler.ForeColor = Color.White;
            btnMalzemeler.Name = "btnMalzemeler";
            btnMalzemeler.Padding = new Padding(16, 0, 0, 0);
            btnMalzemeler.Size = new Size(220, 44);
            btnMalzemeler.Text = "Malzemeler";
            btnMalzemeler.TextAlign = ContentAlignment.MiddleLeft;
            btnMalzemeler.UseVisualStyleBackColor = false;

            btnStokHareket.BackColor = Color.Transparent;
            btnStokHareket.Cursor = Cursors.Hand;
            btnStokHareket.Dock = DockStyle.Top;
            btnStokHareket.FlatAppearance.BorderSize = 0;
            btnStokHareket.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 90, 148);
            btnStokHareket.FlatStyle = FlatStyle.Flat;
            btnStokHareket.Font = new Font("Segoe UI", 10F);
            btnStokHareket.ForeColor = Color.White;
            btnStokHareket.Name = "btnStokHareket";
            btnStokHareket.Padding = new Padding(16, 0, 0, 0);
            btnStokHareket.Size = new Size(220, 44);
            btnStokHareket.Text = "Stok Giriş / Çıkış";
            btnStokHareket.TextAlign = ContentAlignment.MiddleLeft;
            btnStokHareket.UseVisualStyleBackColor = false;

            btnKategoriler.BackColor = Color.Transparent;
            btnKategoriler.Cursor = Cursors.Hand;
            btnKategoriler.Dock = DockStyle.Top;
            btnKategoriler.FlatAppearance.BorderSize = 0;
            btnKategoriler.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 90, 148);
            btnKategoriler.FlatStyle = FlatStyle.Flat;
            btnKategoriler.Font = new Font("Segoe UI", 10F);
            btnKategoriler.ForeColor = Color.White;
            btnKategoriler.Name = "btnKategoriler";
            btnKategoriler.Padding = new Padding(16, 0, 0, 0);
            btnKategoriler.Size = new Size(220, 44);
            btnKategoriler.Text = "Kategoriler";
            btnKategoriler.TextAlign = ContentAlignment.MiddleLeft;
            btnKategoriler.UseVisualStyleBackColor = false;

            btnTedarikciler.BackColor = Color.Transparent;
            btnTedarikciler.Cursor = Cursors.Hand;
            btnTedarikciler.Dock = DockStyle.Top;
            btnTedarikciler.FlatAppearance.BorderSize = 0;
            btnTedarikciler.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 90, 148);
            btnTedarikciler.FlatStyle = FlatStyle.Flat;
            btnTedarikciler.Font = new Font("Segoe UI", 10F);
            btnTedarikciler.ForeColor = Color.White;
            btnTedarikciler.Name = "btnTedarikciler";
            btnTedarikciler.Padding = new Padding(16, 0, 0, 0);
            btnTedarikciler.Size = new Size(220, 44);
            btnTedarikciler.Text = "Tedarikçiler";
            btnTedarikciler.TextAlign = ContentAlignment.MiddleLeft;
            btnTedarikciler.UseVisualStyleBackColor = false;

            btnRaporlar.BackColor = Color.Transparent;
            btnRaporlar.Cursor = Cursors.Hand;
            btnRaporlar.Dock = DockStyle.Top;
            btnRaporlar.FlatAppearance.BorderSize = 0;
            btnRaporlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 90, 148);
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.Font = new Font("Segoe UI", 10F);
            btnRaporlar.ForeColor = Color.White;
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Padding = new Padding(16, 0, 0, 0);
            btnRaporlar.Size = new Size(220, 44);
            btnRaporlar.Text = "Hareket Geçmişi";
            btnRaporlar.TextAlign = ContentAlignment.MiddleLeft;
            btnRaporlar.UseVisualStyleBackColor = false;

            btnCikis.BackColor = Color.FromArgb(170, 50, 50);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.Dock = DockStyle.Bottom;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(220, 46);
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;

            // pnlIcerik
            pnlIcerik.Controls.Add(dgvUyarilar);
            pnlIcerik.Controls.Add(lblTabloBaslik);
            pnlIcerik.Controls.Add(tlpKartlar);
            pnlIcerik.Controls.Add(pnlUst);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(220, 0);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new Padding(24, 20, 24, 20);
            pnlIcerik.Size = new Size(900, 650);

            // pnlUst
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(lblSayfaBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(24, 20);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(852, 52);

            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblSayfaBaslik.ForeColor = Color.FromArgb(25, 45, 65);
            lblSayfaBaslik.Location = new Point(0, 6);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Text = "Genel Bakış";

            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.BackColor = Color.FromArgb(15, 76, 129);
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(717, 6);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(135, 36);
            btnYenile.Text = "Verileri Yenile";
            btnYenile.UseVisualStyleBackColor = false;

            // tlpKartlar
            tlpKartlar.ColumnCount = 4;
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.Controls.Add(pnlKartToplam, 0, 0);
            tlpKartlar.Controls.Add(pnlKartKritik, 1, 0);
            tlpKartlar.Controls.Add(pnlKartSktYakin, 2, 0);
            tlpKartlar.Controls.Add(pnlKartSktGecmis, 3, 0);
            tlpKartlar.Dock = DockStyle.Top;
            tlpKartlar.Location = new Point(24, 72);
            tlpKartlar.Name = "tlpKartlar";
            tlpKartlar.Padding = new Padding(0, 10, 0, 10);
            tlpKartlar.RowCount = 1;
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKartlar.Size = new Size(852, 118);

            // Kart 1 - Toplam
            pnlKartToplam.BackColor = Color.White;
            pnlKartToplam.Controls.Add(lblToplamBaslik);
            pnlKartToplam.Controls.Add(lblToplamSayi);
            pnlKartToplam.Controls.Add(barToplam);
            pnlKartToplam.Dock = DockStyle.Fill;
            pnlKartToplam.Margin = new Padding(0, 0, 8, 0);

            barToplam.BackColor = Color.FromArgb(15, 76, 129);
            barToplam.Dock = DockStyle.Top;
            barToplam.Size = new Size(205, 5);

            lblToplamSayi.Dock = DockStyle.Top;
            lblToplamSayi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblToplamSayi.ForeColor = Color.FromArgb(15, 76, 129);
            lblToplamSayi.Padding = new Padding(12, 8, 0, 0);
            lblToplamSayi.Size = new Size(205, 54);
            lblToplamSayi.Text = "0";

            lblToplamBaslik.Dock = DockStyle.Top;
            lblToplamBaslik.Font = new Font("Segoe UI", 9.5F);
            lblToplamBaslik.ForeColor = Color.FromArgb(95, 110, 125);
            lblToplamBaslik.Padding = new Padding(14, 0, 0, 0);
            lblToplamBaslik.Size = new Size(205, 28);
            lblToplamBaslik.Text = "Toplam Malzeme Çeşidi";

            // Kart 2 - Kritik
            pnlKartKritik.BackColor = Color.White;
            pnlKartKritik.Controls.Add(lblKritikBaslik);
            pnlKartKritik.Controls.Add(lblKritikSayi);
            pnlKartKritik.Controls.Add(barKritik);
            pnlKartKritik.Dock = DockStyle.Fill;
            pnlKartKritik.Margin = new Padding(4, 0, 4, 0);

            barKritik.BackColor = Color.FromArgb(230, 126, 34);
            barKritik.Dock = DockStyle.Top;
            barKritik.Size = new Size(205, 5);

            lblKritikSayi.Dock = DockStyle.Top;
            lblKritikSayi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblKritikSayi.ForeColor = Color.FromArgb(230, 126, 34);
            lblKritikSayi.Padding = new Padding(12, 8, 0, 0);
            lblKritikSayi.Size = new Size(205, 54);
            lblKritikSayi.Text = "0";

            lblKritikBaslik.Dock = DockStyle.Top;
            lblKritikBaslik.Font = new Font("Segoe UI", 9.5F);
            lblKritikBaslik.ForeColor = Color.FromArgb(95, 110, 125);
            lblKritikBaslik.Padding = new Padding(14, 0, 0, 0);
            lblKritikBaslik.Size = new Size(205, 28);
            lblKritikBaslik.Text = "Kritik Stokta";

            // Kart 3 - SKT Yaklaşan
            pnlKartSktYakin.BackColor = Color.White;
            pnlKartSktYakin.Controls.Add(lblSktYakinBaslik);
            pnlKartSktYakin.Controls.Add(lblSktYakinSayi);
            pnlKartSktYakin.Controls.Add(barSktYakin);
            pnlKartSktYakin.Dock = DockStyle.Fill;
            pnlKartSktYakin.Margin = new Padding(4, 0, 4, 0);

            barSktYakin.BackColor = Color.FromArgb(212, 160, 23);
            barSktYakin.Dock = DockStyle.Top;
            barSktYakin.Size = new Size(205, 5);

            lblSktYakinSayi.Dock = DockStyle.Top;
            lblSktYakinSayi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSktYakinSayi.ForeColor = Color.FromArgb(190, 138, 0);
            lblSktYakinSayi.Padding = new Padding(12, 8, 0, 0);
            lblSktYakinSayi.Size = new Size(205, 54);
            lblSktYakinSayi.Text = "0";

            lblSktYakinBaslik.Dock = DockStyle.Top;
            lblSktYakinBaslik.Font = new Font("Segoe UI", 9.5F);
            lblSktYakinBaslik.ForeColor = Color.FromArgb(95, 110, 125);
            lblSktYakinBaslik.Padding = new Padding(14, 0, 0, 0);
            lblSktYakinBaslik.Size = new Size(205, 28);
            lblSktYakinBaslik.Text = "SKT Yaklaşan (30 Gün)";

            // Kart 4 - SKT Geçmiş
            pnlKartSktGecmis.BackColor = Color.White;
            pnlKartSktGecmis.Controls.Add(lblSktGecmisBaslik);
            pnlKartSktGecmis.Controls.Add(lblSktGecmisSayi);
            pnlKartSktGecmis.Controls.Add(barSktGecmis);
            pnlKartSktGecmis.Dock = DockStyle.Fill;
            pnlKartSktGecmis.Margin = new Padding(8, 0, 0, 0);

            barSktGecmis.BackColor = Color.FromArgb(192, 57, 43);
            barSktGecmis.Dock = DockStyle.Top;
            barSktGecmis.Size = new Size(205, 5);

            lblSktGecmisSayi.Dock = DockStyle.Top;
            lblSktGecmisSayi.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblSktGecmisSayi.ForeColor = Color.FromArgb(192, 57, 43);
            lblSktGecmisSayi.Padding = new Padding(12, 8, 0, 0);
            lblSktGecmisSayi.Size = new Size(205, 54);
            lblSktGecmisSayi.Text = "0";

            lblSktGecmisBaslik.Dock = DockStyle.Top;
            lblSktGecmisBaslik.Font = new Font("Segoe UI", 9.5F);
            lblSktGecmisBaslik.ForeColor = Color.FromArgb(95, 110, 125);
            lblSktGecmisBaslik.Padding = new Padding(14, 0, 0, 0);
            lblSktGecmisBaslik.Size = new Size(205, 28);
            lblSktGecmisBaslik.Text = "SKT Geçmiş";

            // lblTabloBaslik
            lblTabloBaslik.Dock = DockStyle.Top;
            lblTabloBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTabloBaslik.ForeColor = Color.FromArgb(35, 55, 75);
            lblTabloBaslik.Location = new Point(24, 190);
            lblTabloBaslik.Name = "lblTabloBaslik";
            lblTabloBaslik.Padding = new Padding(0, 0, 0, 8);
            lblTabloBaslik.Size = new Size(852, 42);
            lblTabloBaslik.Text = "Dikkat Gerektiren Malzemeler (Kritik Stok / SKT Uyarısı)";
            lblTabloBaslik.TextAlign = ContentAlignment.BottomLeft;

            // dgvUyarilar
            dgvUyarilar.AllowUserToAddRows = false;
            dgvUyarilar.AllowUserToDeleteRows = false;
            dgvUyarilar.AllowUserToResizeRows = false;
            dgvUyarilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUyarilar.BackgroundColor = Color.White;
            dgvUyarilar.BorderStyle = BorderStyle.FixedSingle;
            dgvUyarilar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
            dgvUyarilar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvUyarilar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUyarilar.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgvUyarilar.ColumnHeadersHeight = 36;
            dgvUyarilar.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvUyarilar.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            dgvUyarilar.Dock = DockStyle.Fill;
            dgvUyarilar.EnableHeadersVisualStyles = false;
            dgvUyarilar.GridColor = Color.FromArgb(225, 232, 240);
            dgvUyarilar.Location = new Point(24, 232);
            dgvUyarilar.Name = "dgvUyarilar";
            dgvUyarilar.ReadOnly = true;
            dgvUyarilar.RowHeadersVisible = false;
            dgvUyarilar.RowTemplate.Height = 32;
            dgvUyarilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUyarilar.Size = new Size(852, 398);

            // FrmDashboard
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1120, 650);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlSol);
            MinimumSize = new Size(960, 560);
            Name = "FrmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Diş Kliniği Malzeme Takip - Ana Ekran";

            pnlSol.ResumeLayout(false);
            pnlIcerik.ResumeLayout(false);
            pnlIcerik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUyarilar).EndInit();
            tlpKartlar.ResumeLayout(false);
            pnlKartToplam.ResumeLayout(false);
            pnlKartKritik.ResumeLayout(false);
            pnlKartSktYakin.ResumeLayout(false);
            pnlKartSktGecmis.ResumeLayout(false);
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSol = null!;
        private Label lblLogo = null!;
        private Label lblKullaniciBilgi = null!;
        private Button btnAnaSayfa = null!;
        private Button btnMalzemeler = null!;
        private Button btnStokHareket = null!;
        private Button btnKategoriler = null!;
        private Button btnTedarikciler = null!;
        private Button btnRaporlar = null!;
        private Button btnCikis = null!;
        private Panel pnlIcerik = null!;
        private Panel pnlUst = null!;
        private Label lblSayfaBaslik = null!;
        private Button btnYenile = null!;
        private TableLayoutPanel tlpKartlar = null!;
        private Panel pnlKartToplam = null!;
        private Panel barToplam = null!;
        private Label lblToplamSayi = null!;
        private Label lblToplamBaslik = null!;
        private Panel pnlKartKritik = null!;
        private Panel barKritik = null!;
        private Label lblKritikSayi = null!;
        private Label lblKritikBaslik = null!;
        private Panel pnlKartSktYakin = null!;
        private Panel barSktYakin = null!;
        private Label lblSktYakinSayi = null!;
        private Label lblSktYakinBaslik = null!;
        private Panel pnlKartSktGecmis = null!;
        private Panel barSktGecmis = null!;
        private Label lblSktGecmisSayi = null!;
        private Label lblSktGecmisBaslik = null!;
        private Label lblTabloBaslik = null!;
        private DataGridView dgvUyarilar = null!;
    }
}