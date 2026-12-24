using System.Data;
using System.IO;
using System.Text;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmHareketGecmisi : Form
    {
        public FrmHareketGecmisi()
        {
            InitializeComponent();
            lblAltBilgi.Text = $"{Session.AdSoyad} ({Session.Rol})";

            cmbIslemTipi.Items.AddRange(new object[] { "Tümü", "Giriş (+)", "Çıkış (-)" });

            Load += FrmHareketGecmisi_Load;
            btnFiltrele.Click += (s, e) => HareketleriListele();
            btnTemizle.Click += BtnTemizle_Click;
            btnCsvAktar.Click += BtnCsvAktar_Click;
            dgvHareketler.CellFormatting += DgvHareketler_CellFormatting;
        }

        private void FrmHareketGecmisi_Load(object? sender, EventArgs e)
        {
            VarsayilanFiltreleriAyarla();
            HareketleriListele();
        }

        private void VarsayilanFiltreleriAyarla()
        {
            dtpBaslangic.Value = DateTime.Today.AddMonths(-1);
            dtpBitis.Value = DateTime.Today;
            cmbIslemTipi.SelectedIndex = 0;
            txtAra.Clear();
        }

        private void HareketleriListele()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show(
                    "Başlangıç tarihi, bitiş tarihinden sonra olamaz.",
                    "Geçersiz Tarih Aralığı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tip = cmbIslemTipi.SelectedIndex switch
                {
                    1 => "GIRIS",
                    2 => "CIKIS",
                    _ => string.Empty
                };

                string arama = txtAra.Text.Trim();

                string sql = @"
                    SELECT
                        DATE_FORMAT(sh.tarih, '%d.%m.%Y %H:%i') AS `Tarih`,
                        m.malzeme_kodu AS `Kod`,
                        m.ad AS `Malzeme`,
                        cat.kategori_adi AS `Kategori`,
                        CASE WHEN sh.hareket_tipi = 'GIRIS' THEN 'Giriş' ELSE 'Çıkış' END AS `İşlem`,
                        CONCAT(sh.miktar, ' ', m.birim) AS `Miktar`,
                        k.ad_soyad AS `Personel`,
                        COALESCE(sh.aciklama, '-') AS `Açıklama`
                    FROM stok_hareketleri sh
                    INNER JOIN malzemeler m ON m.id = sh.malzeme_id
                    INNER JOIN kategoriler cat ON cat.id = m.kategori_id
                    INNER JOIN kullanicilar k ON k.id = sh.kullanici_id
                    WHERE sh.tarih >= @baslangic
                      AND sh.tarih < @bitis
                      AND (@tip = '' OR sh.hareket_tipi = @tip)
                      AND (@arama = ''
                           OR m.malzeme_kodu LIKE @aramaLike
                           OR m.ad LIKE @aramaLike
                           OR k.ad_soyad LIKE @aramaLike
                           OR COALESCE(sh.aciklama, '') LIKE @aramaLike)
                    ORDER BY sh.tarih DESC, sh.id DESC";

                DataTable dt = DbHelper.Query(
                    sql,
                    new MySqlParameter("@baslangic", dtpBaslangic.Value.Date),
                    new MySqlParameter("@bitis", dtpBitis.Value.Date.AddDays(1)),
                    new MySqlParameter("@tip", tip),
                    new MySqlParameter("@arama", arama),
                    new MySqlParameter("@aramaLike", $"%{arama}%"));

                dgvHareketler.DataSource = dt;
                SutunlariAyarla();

                int girisSayisi = 0;
                int cikisSayisi = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string islem = row["İşlem"]?.ToString() ?? string.Empty;
                    if (islem == "Giriş") girisSayisi++;
                    else if (islem == "Çıkış") cikisSayisi++;
                }

                lblOzet.Text = $"Listelenen: {dt.Rows.Count} hareket   |   Giriş: {girisSayisi} işlem   |   Çıkış: {cikisSayisi} işlem";
                dgvHareketler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hareket geçmişi yüklenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SutunlariAyarla()
        {
            if (dgvHareketler.Columns["Tarih"] != null) dgvHareketler.Columns["Tarih"]!.FillWeight = 15;
            if (dgvHareketler.Columns["Kod"] != null) dgvHareketler.Columns["Kod"]!.FillWeight = 9;
            if (dgvHareketler.Columns["Malzeme"] != null) dgvHareketler.Columns["Malzeme"]!.FillWeight = 20;
            if (dgvHareketler.Columns["Kategori"] != null) dgvHareketler.Columns["Kategori"]!.FillWeight = 14;
            if (dgvHareketler.Columns["İşlem"] != null) dgvHareketler.Columns["İşlem"]!.FillWeight = 8;
            if (dgvHareketler.Columns["Miktar"] != null) dgvHareketler.Columns["Miktar"]!.FillWeight = 10;
            if (dgvHareketler.Columns["Personel"] != null) dgvHareketler.Columns["Personel"]!.FillWeight = 14;
            if (dgvHareketler.Columns["Açıklama"] != null) dgvHareketler.Columns["Açıklama"]!.FillWeight = 22;
        }

        private void DgvHareketler_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvHareketler.Columns.Contains("İşlem"))
                return;

            string islem = dgvHareketler.Rows[e.RowIndex].Cells["İşlem"].Value?.ToString() ?? string.Empty;
            DataGridViewRow row = dgvHareketler.Rows[e.RowIndex];

            if (islem == "Giriş")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(232, 248, 237);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(25, 110, 50);
            }
            else if (islem == "Çıkış")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 35, 35);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            VarsayilanFiltreleriAyarla();
            HareketleriListele();
        }

        private void BtnCsvAktar_Click(object? sender, EventArgs e)
        {
            if (dgvHareketler.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak kayıt bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Dosyası (*.csv)|*.csv",
                FileName = $"StokHareketleri_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Hareket Raporunu Kaydet"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var sb = new StringBuilder();

                var basliklar = new List<string>();
                foreach (DataGridViewColumn col in dgvHareketler.Columns)
                    basliklar.Add(CsvAlan(col.HeaderText));
                sb.AppendLine(string.Join(";", basliklar));

                foreach (DataGridViewRow row in dgvHareketler.Rows)
                {
                    var hucreler = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                        hucreler.Add(CsvAlan(cell.Value));
                    sb.AppendLine(string.Join(";", hucreler));
                }

                // UTF-8 BOM + noktalı virgül: Türkçe Excel'de düzgün açılır
                using var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));
                sw.Write(sb.ToString());

                MessageBox.Show(
                    "Rapor başarıyla dışa aktarıldı.\n\nDosya: " + sfd.FileName,
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dosya kaydedilirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string CsvAlan(object? deger)
        {
            string metin = deger?.ToString() ?? string.Empty;
            metin = metin.Replace("\r", " ").Replace("\n", " ");
            if (metin.Contains(';') || metin.Contains('"'))
                metin = "\"" + metin.Replace("\"", "\"\"") + "\"";
            return metin;
        }
    }
}