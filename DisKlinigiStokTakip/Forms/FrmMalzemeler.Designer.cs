#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmMalzemeler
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
            numBirimFiyat = new NumericUpDown();
            lblBirimFiyat = new Label();
            numKritikStok = new NumericUpDown();
            lblKritikStok = new Label();
            numGuncelStok = new NumericUpDown();
            lblGuncelStok = new Label();
            dtpSkt = new DateTimePicker();
            chkSktVar = new CheckBox();
            txtLotNo = new TextBox();
            lblLotNo = new Label();
            cmbBirim = new ComboBox();
            lblBirim = new Label();
            cmbTedarikci = new ComboBox();
            lblTedarikci = new Label();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            txtAd = new TextBox();
            lblAd = new Label();
            txtKod = new TextBox();
            lblKod = new Label();
            lblFormBaslik = new Label();
            pnlOrta = new Panel();
            dgvMalzemeler = new DataGridView();
            pnlArama = new Panel();
            btnFiltreTemizle = new Button();
            cmbKategoriFiltre = new ComboBox();
            lblKategoriFiltre = new Label();
            txtAra = new TextBox();
            lblAra = new Label();

            pnlUst.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBirimFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKritikStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGuncelStok).BeginInit();
            pnlOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMalzemeler).BeginInit();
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
            lblBaslik.Text = "Malzeme Yönetimi";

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
            pnlSag.Controls.Add(numBirimFiyat);
            pnlSag.Controls.Add(lblBirimFiyat);
            pnlSag.Controls.Add(numKritikStok);
            pnlSag.Controls.Add(lblKritikStok);
            pnlSag.Controls.Add(numGuncelStok);
            pnlSag.Controls.Add(lblGuncelStok);
            pnlSag.Controls.Add(dtpSkt);
            pnlSag.Controls.Add(chkSktVar);
            pnlSag.Controls.Add(txtLotNo);
            pnlSag.Controls.Add(lblLotNo);
            pnlSag.Controls.Add(cmbBirim);
            pnlSag.Controls.Add(lblBirim);
            pnlSag.Controls.Add(cmbTedarikci);
            pnlSag.Controls.Add(lblTedarikci);
            pnlSag.Controls.Add(cmbKategori);
            pnlSag.Controls.Add(lblKategori);
            pnlSag.Controls.Add(txtAd);
            pnlSag.Controls.Add(lblAd);
            pnlSag.Controls.Add(txtKod);
            pnlSag.Controls.Add(lblKod);
            pnlSag.Controls.Add(lblFormBaslik);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(890, 60);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(0, 0, 0, 16);
            pnlSag.Size = new Size(330, 620);

            lblFormBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormBaslik.ForeColor = Color.FromArgb(15, 76, 129);
            lblFormBaslik.Location = new Point(18, 14);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(276, 26);
            lblFormBaslik.Text = "Yeni Malzeme Ekle";

            lblKod.AutoSize = true;
            lblKod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKod.ForeColor = Color.FromArgb(50, 60, 70);
            lblKod.Location = new Point(18, 48);
            lblKod.Text = "Malzeme Kodu *";

            txtKod.Font = new Font("Segoe UI", 9.5F);
            txtKod.Location = new Point(18, 69);
            txtKod.MaxLength = 30;
            txtKod.Name = "txtKod";
            txtKod.Size = new Size(276, 24);

            lblAd.AutoSize = true;
            lblAd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAd.ForeColor = Color.FromArgb(50, 60, 70);
            lblAd.Location = new Point(18, 102);
            lblAd.Text = "Malzeme Adı *";

            txtAd.Font = new Font("Segoe UI", 9.5F);
            txtAd.Location = new Point(18, 123);
            txtAd.MaxLength = 120;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(276, 24);

            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKategori.ForeColor = Color.FromArgb(50, 60, 70);
            lblKategori.Location = new Point(18, 156);
            lblKategori.Text = "Kategori *";

            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 9.5F);
            cmbKategori.Location = new Point(18, 177);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(276, 25);

            lblTedarikci.AutoSize = true;
            lblTedarikci.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTedarikci.ForeColor = Color.FromArgb(50, 60, 70);
            lblTedarikci.Location = new Point(18, 210);
            lblTedarikci.Text = "Tedarikçi";

            cmbTedarikci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTedarikci.Font = new Font("Segoe UI", 9.5F);
            cmbTedarikci.Location = new Point(18, 231);
            cmbTedarikci.Name = "cmbTedarikci";
            cmbTedarikci.Size = new Size(276, 25);

            lblBirim.AutoSize = true;
            lblBirim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBirim.ForeColor = Color.FromArgb(50, 60, 70);
            lblBirim.Location = new Point(18, 264);
            lblBirim.Text = "Birim *";

            cmbBirim.Font = new Font("Segoe UI", 9.5F);
            cmbBirim.Location = new Point(18, 285);
            cmbBirim.Name = "cmbBirim";
            cmbBirim.Size = new Size(134, 25);

            lblLotNo.AutoSize = true;
            lblLotNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLotNo.ForeColor = Color.FromArgb(50, 60, 70);
            lblLotNo.Location = new Point(160, 264);
            lblLotNo.Text = "Lot No";

            txtLotNo.Font = new Font("Segoe UI", 9.5F);
            txtLotNo.Location = new Point(160, 285);
            txtLotNo.MaxLength = 40;
            txtLotNo.Name = "txtLotNo";
            txtLotNo.Size = new Size(134, 24);

            chkSktVar.AutoSize = true;
            chkSktVar.Checked = true;
            chkSktVar.CheckState = CheckState.Checked;
            chkSktVar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkSktVar.ForeColor = Color.FromArgb(50, 60, 70);
            chkSktVar.Location = new Point(18, 319);
            chkSktVar.Name = "chkSktVar";
            chkSktVar.Text = "Son Kullanma Tarihi Var";

            dtpSkt.Font = new Font("Segoe UI", 9.5F);
            dtpSkt.Format = DateTimePickerFormat.Short;
            dtpSkt.Location = new Point(18, 343);
            dtpSkt.Name = "dtpSkt";
            dtpSkt.Size = new Size(276, 24);

            lblGuncelStok.AutoSize = true;
            lblGuncelStok.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGuncelStok.ForeColor = Color.FromArgb(50, 60, 70);
            lblGuncelStok.Location = new Point(18, 377);
            lblGuncelStok.Text = "Güncel Stok";

            numGuncelStok.Font = new Font("Segoe UI", 9.5F);
            numGuncelStok.Location = new Point(18, 398);
            numGuncelStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numGuncelStok.Name = "numGuncelStok";
            numGuncelStok.Size = new Size(134, 24);

            lblKritikStok.AutoSize = true;
            lblKritikStok.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKritikStok.ForeColor = Color.FromArgb(50, 60, 70);
            lblKritikStok.Location = new Point(160, 377);
            lblKritikStok.Text = "Kritik Sınır";

            numKritikStok.Font = new Font("Segoe UI", 9.5F);
            numKritikStok.Location = new Point(160, 398);
            numKritikStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numKritikStok.Name = "numKritikStok";
            numKritikStok.Size = new Size(134, 24);
            numKritikStok.Value = new decimal(new int[] { 5, 0, 0, 0 });

            lblBirimFiyat.AutoSize = true;
            lblBirimFiyat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBirimFiyat.ForeColor = Color.FromArgb(50, 60, 70);
            lblBirimFiyat.Location = new Point(18, 431);
            lblBirimFiyat.Text = "Birim Fiyat (TL)";

            numBirimFiyat.DecimalPlaces = 2;
            numBirimFiyat.Font = new Font("Segoe UI", 9.5F);
            numBirimFiyat.Location = new Point(18, 452);
            numBirimFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numBirimFiyat.Name = "numBirimFiyat";
            numBirimFiyat.Size = new Size(276, 24);

            btnEkle.BackColor = Color.FromArgb(39, 134, 72);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(18, 492);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(134, 38);
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;

            btnGuncelle.BackColor = Color.FromArgb(15, 76, 129);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.Enabled = false;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(160, 492);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(134, 38);
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;

            btnSil.BackColor = Color.FromArgb(185, 50, 50);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Enabled = false;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(18, 538);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(134, 36);
            btnSil.Text = "Seçiliyi Sil";
            btnSil.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(160, 538);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(134, 36);
            btnTemizle.Text = "Formu Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            // pnlOrta
            pnlOrta.Controls.Add(dgvMalzemeler);
            pnlOrta.Controls.Add(pnlArama);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Location = new Point(0, 60);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Padding = new Padding(16, 12, 12, 16);
            pnlOrta.Size = new Size(890, 620);

            // pnlArama
            pnlArama.Controls.Add(btnFiltreTemizle);
            pnlArama.Controls.Add(cmbKategoriFiltre);
            pnlArama.Controls.Add(lblKategoriFiltre);
            pnlArama.Controls.Add(txtAra);
            pnlArama.Controls.Add(lblAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(16, 12);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(862, 48);

            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAra.ForeColor = Color.FromArgb(50, 60, 70);
            lblAra.Location = new Point(0, 12);
            lblAra.Text = "Ara:";

            txtAra.Font = new Font("Segoe UI", 10F);
            txtAra.Location = new Point(38, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Kod, ad veya lot no...";
            txtAra.Size = new Size(230, 25);

            lblKategoriFiltre.AutoSize = true;
            lblKategoriFiltre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategoriFiltre.ForeColor = Color.FromArgb(50, 60, 70);
            lblKategoriFiltre.Location = new Point(282, 12);
            lblKategoriFiltre.Text = "Kategori:";

            cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoriFiltre.Font = new Font("Segoe UI", 9.5F);
            cmbKategoriFiltre.Location = new Point(352, 8);
            cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            cmbKategoriFiltre.Size = new Size(195, 25);

            btnFiltreTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnFiltreTemizle.Cursor = Cursors.Hand;
            btnFiltreTemizle.FlatAppearance.BorderSize = 0;
            btnFiltreTemizle.FlatStyle = FlatStyle.Flat;
            btnFiltreTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltreTemizle.ForeColor = Color.White;
            btnFiltreTemizle.Location = new Point(560, 7);
            btnFiltreTemizle.Name = "btnFiltreTemizle";
            btnFiltreTemizle.Size = new Size(80, 28);
            btnFiltreTemizle.Text = "Temizle";
            btnFiltreTemizle.UseVisualStyleBackColor = false;

            // dgvMalzemeler
            dgvMalzemeler.AllowUserToAddRows = false;
            dgvMalzemeler.AllowUserToDeleteRows = false;
            dgvMalzemeler.AllowUserToResizeRows = false;
            dgvMalzemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMalzemeler.BackgroundColor = Color.White;
            dgvMalzemeler.BorderStyle = BorderStyle.FixedSingle;
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
            dgvMalzemeler.ColumnHeadersHeight = 36;
            dgvMalzemeler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvMalzemeler.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvMalzemeler.Dock = DockStyle.Fill;
            dgvMalzemeler.EnableHeadersVisualStyles = false;
            dgvMalzemeler.GridColor = Color.FromArgb(225, 232, 240);
            dgvMalzemeler.Location = new Point(16, 60);
            dgvMalzemeler.MultiSelect = false;
            dgvMalzemeler.Name = "dgvMalzemeler";
            dgvMalzemeler.ReadOnly = true;
            dgvMalzemeler.RowHeadersVisible = false;
            dgvMalzemeler.RowTemplate.Height = 30;
            dgvMalzemeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMalzemeler.Size = new Size(862, 544);

            // FrmMalzemeler
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1220, 680);
            Controls.Add(pnlOrta);
            Controls.Add(pnlSag);
            Controls.Add(pnlUst);
            MinimumSize = new Size(1020, 600);
            Name = "FrmMalzemeler";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diş Kliniği - Malzeme Yönetimi";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBirimFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKritikStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGuncelStok).EndInit();
            pnlOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMalzemeler).EndInit();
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
        private Label lblKod = null!;
        private TextBox txtKod = null!;
        private Label lblAd = null!;
        private TextBox txtAd = null!;
        private Label lblKategori = null!;
        private ComboBox cmbKategori = null!;
        private Label lblTedarikci = null!;
        private ComboBox cmbTedarikci = null!;
        private Label lblBirim = null!;
        private ComboBox cmbBirim = null!;
        private Label lblLotNo = null!;
        private TextBox txtLotNo = null!;
        private CheckBox chkSktVar = null!;
        private DateTimePicker dtpSkt = null!;
        private Label lblGuncelStok = null!;
        private NumericUpDown numGuncelStok = null!;
        private Label lblKritikStok = null!;
        private NumericUpDown numKritikStok = null!;
        private Label lblBirimFiyat = null!;
        private NumericUpDown numBirimFiyat = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
        private Panel pnlOrta = null!;
        private Panel pnlArama = null!;
        private Label lblAra = null!;
        private TextBox txtAra = null!;
        private Label lblKategoriFiltre = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private Button btnFiltreTemizle = null!;
        private DataGridView dgvMalzemeler = null!;
    }
}