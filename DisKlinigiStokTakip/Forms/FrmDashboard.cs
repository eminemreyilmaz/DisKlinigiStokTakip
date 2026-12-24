using System.Data;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmDashboard : Form
    {
        public bool CikisYapildi { get; private set; }

        public FrmDashboard()
        {
            InitializeComponent();
            lblKullaniciBilgi.Text = $"{Session.AdSoyad}\r\nRol: {Session.Rol}";

            Load += (s, e) => VerileriYukle();
            btnYenile.Click += (s, e) => VerileriYukle();
            btnAnaSayfa.Click += (s, e) => VerileriYukle();
            btnMalzemeler.Click += BtnMalzemeler_Click;
            btnStokHareket.Click += BtnStokHareket_Click;
            btnKategoriler.Click += BtnKategoriler_Click;
            btnTedarikciler.Click += BtnTedarikciler_Click;
            btnRaporlar.Click += BtnRaporlar_Click;
            btnCikis.Click += BtnCikis_Click;
            dgvUyarilar.CellFormatting += DgvUyarilar_CellFormatting;
        }

        private void BtnMalzemeler_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmMalzemeler();
            frm.ShowDialog(this);
            VerileriYukle();
        }

        private void BtnStokHareket_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmStokHareket();
            frm.ShowDialog(this);
            VerileriYukle();
        }

        private void BtnKategoriler_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmKategoriler();
            frm.ShowDialog(this);
            VerileriYukle();
        }

        private void BtnTedarikciler_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmTedarikciler();
            frm.ShowDialog(this);
            VerileriYukle();
        }

        private void BtnRaporlar_Click(object? sender, EventArgs e)
        {
            using var frm = new FrmHareketGecmisi();
            frm.ShowDialog(this);
        }

        private void VerileriYukle()
        {
            try
            {
                string ozetSql = @"
                    SELECT
                        COUNT(*) AS toplam_cesit,
                        COALESCE(SUM(CASE WHEN guncel_stok <= kritik_stok THEN 1 ELSE 0 END), 0) AS kritik_sayisi,
                        COALESCE(SUM(CASE WHEN son_kullanma_tarihi IS NOT NULL
                                          AND son_kullanma_tarihi >= CURDATE()
                                          AND son_kullanma_tarihi <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                                     THEN 1 ELSE 0 END), 0) AS skt_yaklasan,
                        COALESCE(SUM(CASE WHEN son_kullanma_tarihi IS NOT NULL
                                          AND son_kullanma_tarihi < CURDATE()
                                     THEN 1 ELSE 0 END), 0) AS skt_gecmis
                    FROM malzemeler";

                DataTable ozetDt = DbHelper.Query(ozetSql);
                if (ozetDt.Rows.Count > 0)
                {
                    DataRow r = ozetDt.Rows[0];
                    lblToplamSayi.Text = r["toplam_cesit"].ToString();
                    lblKritikSayi.Text = r["kritik_sayisi"].ToString();
                    lblSktYakinSayi.Text = r["skt_yaklasan"].ToString();
                    lblSktGecmisSayi.Text = r["skt_gecmis"].ToString();
                }

                string uyariSql = @"
                    SELECT
                        m.malzeme_kodu AS `Kod`,
                        m.ad AS `Malzeme Adı`,
                        k.kategori_adi AS `Kategori`,
                        CONCAT(m.guncel_stok, ' ', m.birim) AS `Mevcut Stok`,
                        m.kritik_stok AS `Kritik Sınır`,
                        COALESCE(DATE_FORMAT(m.son_kullanma_tarihi, '%d.%m.%Y'), '-') AS `Son Kullanma`,
                        CASE
                            WHEN m.son_kullanma_tarihi IS NOT NULL AND m.son_kullanma_tarihi < CURDATE()
                                THEN 'SKT Geçmiş'
                            WHEN m.son_kullanma_tarihi IS NOT NULL
                                 AND m.son_kullanma_tarihi <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                                 AND m.guncel_stok <= m.kritik_stok
                                THEN 'Kritik Stok + SKT Yakın'
                            WHEN m.son_kullanma_tarihi IS NOT NULL
                                 AND m.son_kullanma_tarihi <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                                THEN 'SKT Yaklaşıyor'
                            ELSE 'Kritik Stok'
                        END AS `Durum`
                    FROM malzemeler m
                    INNER JOIN kategoriler k ON k.id = m.kategori_id
                    WHERE m.guncel_stok <= m.kritik_stok
                       OR (m.son_kullanma_tarihi IS NOT NULL
                           AND m.son_kullanma_tarihi <= DATE_ADD(CURDATE(), INTERVAL 30 DAY))
                    ORDER BY
                        CASE
                            WHEN m.son_kullanma_tarihi IS NOT NULL AND m.son_kullanma_tarihi < CURDATE() THEN 1
                            WHEN m.son_kullanma_tarihi IS NOT NULL AND m.son_kullanma_tarihi <= DATE_ADD(CURDATE(), INTERVAL 30 DAY) THEN 2
                            ELSE 3
                        END,
                        m.son_kullanma_tarihi ASC";

                DataTable uyariDt = DbHelper.Query(uyariSql);
                dgvUyarilar.DataSource = uyariDt;

                dgvUyarilar.ColumnHeadersHeight = 46;
                if (dgvUyarilar.Columns["Kod"] != null) dgvUyarilar.Columns["Kod"]!.FillWeight = 9;
                if (dgvUyarilar.Columns["Malzeme Adı"] != null) dgvUyarilar.Columns["Malzeme Adı"]!.FillWeight = 23;
                if (dgvUyarilar.Columns["Kategori"] != null) dgvUyarilar.Columns["Kategori"]!.FillWeight = 15;
                if (dgvUyarilar.Columns["Mevcut Stok"] != null) dgvUyarilar.Columns["Mevcut Stok"]!.FillWeight = 13;
                if (dgvUyarilar.Columns["Kritik Sınır"] != null) dgvUyarilar.Columns["Kritik Sınır"]!.FillWeight = 12;
                if (dgvUyarilar.Columns["Son Kullanma"] != null) dgvUyarilar.Columns["Son Kullanma"]!.FillWeight = 13;
                if (dgvUyarilar.Columns["Durum"] != null) dgvUyarilar.Columns["Durum"]!.FillWeight = 19;

                dgvUyarilar.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Panel verileri yüklenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvUyarilar_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvUyarilar.Columns.Contains("Durum"))
                return;

            string durum = dgvUyarilar.Rows[e.RowIndex].Cells["Durum"].Value?.ToString() ?? string.Empty;
            DataGridViewRow row = dgvUyarilar.Rows[e.RowIndex];

            if (durum == "SKT Geçmiş")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 228);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(145, 25, 25);
            }
            else if (durum.Contains("SKT Yakın") || durum.Contains("SKT Yaklaşıyor"))
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 88, 0);
            }
            else if (durum == "Kritik Stok")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 238, 215);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(140, 70, 0);
            }
        }

        private void BtnCikis_Click(object? sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(
                "Oturumu kapatmak istediğinize emin misiniz?",
                "Çıkış Yap",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                Session.Temizle();
                CikisYapildi = true;
                Close();
            }
        }
    }
}