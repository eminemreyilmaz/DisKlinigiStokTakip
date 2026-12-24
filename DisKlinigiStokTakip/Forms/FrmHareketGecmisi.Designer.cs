#nullable enable
namespace DisKlinigiStokTakip.Forms
{
    partial class FrmHareketGecmisi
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
            pnlAlt = new Panel();
            lblOzet = new Label();
            pnlOrta = new Panel();
            dgvHareketler = new DataGridView();
            pnlFiltre = new Panel();
            btnCsvAktar = new Button();
            btnTemizle = new Button();
            btnFiltrele = new Button();
            txtAra = new TextBox();
            lblAra = new Label();
            cmbIslemTipi = new ComboBox();
            lblIslemTipi = new Label();
            dtpBitis = new DateTimePicker();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBaslangic = new Label();

            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            pnlOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).BeginInit();
            pnlFiltre.SuspendLayout();
            SuspendLayout();

            // pnlUst
            pnlUst.BackColor = Color.FromArgb(15, 76, 129);
            pnlUst.Controls.Add(lblAltBilgi);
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
            lblBaslik.Text = "Stok Hareket Geçmişi ve Rapor";

            lblAltBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAltBilgi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAltBilgi.ForeColor = Color.FromArgb(220, 235, 248);
            lblAltBilgi.Location = new Point(840, 18);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(360, 24);
            lblAltBilgi.Text = "Kullanıcı: -";
            lblAltBilgi.TextAlign = ContentAlignment.MiddleRight;

            // pnlAlt
            pnlAlt.BackColor = Color.White;
            pnlAlt.Controls.Add(lblOzet);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 616);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new Padding(18, 0, 18, 0);
            pnlAlt.Size = new Size(1220, 44);

            lblOzet.Dock = DockStyle.Fill;
            lblOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOzet.ForeColor = Color.FromArgb(35, 55, 75);
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "Listelenen: 0 hareket   |   Giriş: 0 işlem   |   Çıkış: 0 işlem";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;

            // pnlOrta
            pnlOrta.Controls.Add(dgvHareketler);
            pnlOrta.Controls.Add(pnlFiltre);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Location = new Point(0, 60);
            pnlOrta.Name = "pnlOrta";
            pnlOrta.Padding = new Padding(16, 12, 16, 12);
            pnlOrta.Size = new Size(1220, 556);

            // pnlFiltre
            pnlFiltre.Controls.Add(btnCsvAktar);
            pnlFiltre.Controls.Add(btnTemizle);
            pnlFiltre.Controls.Add(btnFiltrele);
            pnlFiltre.Controls.Add(txtAra);
            pnlFiltre.Controls.Add(lblAra);
            pnlFiltre.Controls.Add(cmbIslemTipi);
            pnlFiltre.Controls.Add(lblIslemTipi);
            pnlFiltre.Controls.Add(dtpBitis);
            pnlFiltre.Controls.Add(lblBitis);
            pnlFiltre.Controls.Add(dtpBaslangic);
            pnlFiltre.Controls.Add(lblBaslangic);
            pnlFiltre.Dock = DockStyle.Top;
            pnlFiltre.Location = new Point(16, 12);
            pnlFiltre.Name = "pnlFiltre";
            pnlFiltre.Size = new Size(1188, 86);

            lblBaslangic.AutoSize = true;
            lblBaslangic.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBaslangic.ForeColor = Color.FromArgb(50, 60, 70);
            lblBaslangic.Location = new Point(0, 12);
            lblBaslangic.Text = "Başlangıç:";

            dtpBaslangic.Font = new Font("Segoe UI", 9.5F);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(82, 8);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(140, 24);

            lblBitis.AutoSize = true;
            lblBitis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBitis.ForeColor = Color.FromArgb(50, 60, 70);
            lblBitis.Location = new Point(242, 12);
            lblBitis.Text = "Bitiş:";

            dtpBitis.Font = new Font("Segoe UI", 9.5F);
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(288, 8);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(140, 24);

            lblIslemTipi.AutoSize = true;
            lblIslemTipi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIslemTipi.ForeColor = Color.FromArgb(50, 60, 70);
            lblIslemTipi.Location = new Point(448, 12);
            lblIslemTipi.Text = "İşlem:";

            cmbIslemTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIslemTipi.Font = new Font("Segoe UI", 9.5F);
            cmbIslemTipi.Location = new Point(502, 8);
            cmbIslemTipi.Name = "cmbIslemTipi";
            cmbIslemTipi.Size = new Size(140, 25);

            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAra.ForeColor = Color.FromArgb(50, 60, 70);
            lblAra.Location = new Point(0, 48);
            lblAra.Text = "Ara:";

            txtAra.Font = new Font("Segoe UI", 9.5F);
            txtAra.Location = new Point(82, 44);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Kod, malzeme, personel veya açıklama...";
            txtAra.Size = new Size(346, 24);

            btnFiltrele.BackColor = Color.FromArgb(15, 76, 129);
            btnFiltrele.Cursor = Cursors.Hand;
            btnFiltrele.FlatAppearance.BorderSize = 0;
            btnFiltrele.FlatStyle = FlatStyle.Flat;
            btnFiltrele.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrele.ForeColor = Color.White;
            btnFiltrele.Location = new Point(448, 42);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(110, 30);
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(110, 122, 134);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(568, 42);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 30);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            btnCsvAktar.BackColor = Color.FromArgb(39, 134, 72);
            btnCsvAktar.Cursor = Cursors.Hand;
            btnCsvAktar.FlatAppearance.BorderSize = 0;
            btnCsvAktar.FlatStyle = FlatStyle.Flat;
            btnCsvAktar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCsvAktar.ForeColor = Color.White;
            btnCsvAktar.Location = new Point(678, 42);
            btnCsvAktar.Name = "btnCsvAktar";
            btnCsvAktar.Size = new Size(165, 30);
            btnCsvAktar.Text = "CSV Olarak Dışa Aktar";
            btnCsvAktar.UseVisualStyleBackColor = false;

            // dgvHareketler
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
            dgvHareketler.ColumnHeadersHeight = 40;
            dgvHareketler.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvHareketler.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvHareketler.Dock = DockStyle.Fill;
            dgvHareketler.EnableHeadersVisualStyles = false;
            dgvHareketler.GridColor = Color.FromArgb(225, 232, 240);
            dgvHareketler.Location = new Point(16, 98);
            dgvHareketler.MultiSelect = false;
            dgvHareketler.Name = "dgvHareketler";
            dgvHareketler.ReadOnly = true;
            dgvHareketler.RowHeadersVisible = false;
            dgvHareketler.RowTemplate.Height = 30;
            dgvHareketler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHareketler.Size = new Size(1188, 446);

            // FrmHareketGecmisi
            AcceptButton = btnFiltrele;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            ClientSize = new Size(1220, 660);
            Controls.Add(pnlOrta);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            MinimumSize = new Size(1020, 560);
            Name = "FrmHareketGecmisi";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Diş Kliniği - Hareket Geçmişi ve Rapor";

            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).EndInit();
            pnlFiltre.ResumeLayout(false);
            pnlFiltre.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst = null!;
        private Label lblBaslik = null!;
        private Label lblAltBilgi = null!;
        private Panel pnlAlt = null!;
        private Label lblOzet = null!;
        private Panel pnlOrta = null!;
        private Panel pnlFiltre = null!;
        private Label lblBaslangic = null!;
        private DateTimePicker dtpBaslangic = null!;
        private Label lblBitis = null!;
        private DateTimePicker dtpBitis = null!;
        private Label lblIslemTipi = null!;
        private ComboBox cmbIslemTipi = null!;
        private Label lblAra = null!;
        private TextBox txtAra = null!;
        private Button btnFiltrele = null!;
        private Button btnTemizle = null!;
        private Button btnCsvAktar = null!;
        private DataGridView dgvHareketler = null!;
    }
}