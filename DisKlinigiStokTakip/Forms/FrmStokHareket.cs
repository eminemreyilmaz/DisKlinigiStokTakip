using System.Data;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmStokHareket : Form
    {
        private bool _yukleniyor = false;

        public FrmStokHareket()
        {
            InitializeComponent();
            lblAltBilgi.Text = $"İşlemi yapan: {Session.AdSoyad} ({Session.Rol})";

            Load += FrmStokHareket_Load;
            cmbMalzeme.SelectedIndexChanged += (s, e) => { if (!_yukleniyor) SeciliMalzemeBilgisiniGuncelle(); };
            rbGiris.CheckedChanged += (s, e) => IslemTipiGorunumuGuncelle();
            rbCikis.CheckedChanged += (s, e) => IslemTipiGorunumuGuncelle();
            numMiktar.ValueChanged += (s, e) => TahminiStokGuncelle();
            btnKaydet.Click += BtnKaydet_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
            dgvHareketler.CellFormatting += DgvHareketler_CellFormatting;
        }

        private void FrmStokHareket_Load(object? sender, EventArgs e)
        {
            MalzemeleriYukle();
            SonHareketleriYukle();
            IslemTipiGorunumuGuncelle();
        }

        private void MalzemeleriYukle(int? seciliId = null)
        {
            _yukleniyor = true;
            try
            {
                string sql = @"
                    SELECT
                        id,
                        CONCAT(malzeme_kodu, ' - ', ad) AS gosterim,
                        guncel_stok,
                        kritik_stok,
                        birim
                    FROM malzemeler
                    ORDER BY ad ASC";

                DataTable dt = DbHelper.Query(sql);
                cmbMalzeme.DataSource = dt;
                cmbMalzeme.DisplayMember = "gosterim";
                cmbMalzeme.ValueMember = "id";

                if (seciliId.HasValue && dt.Rows.Count > 0)
                    cmbMalzeme.SelectedValue = seciliId.Value;
                else if (dt.Rows.Count > 0)
                    cmbMalzeme.SelectedIndex = 0;

                btnKaydet.Enabled = dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Malzeme listesi yüklenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }

            SeciliMalzemeBilgisiniGuncelle();
        }

        private void SonHareketleriYukle()
        {
            try
            {
                string sql = @"
                    SELECT
                        DATE_FORMAT(sh.tarih, '%d.%m.%Y %H:%i') AS `Tarih`,
                        m.malzeme_kodu AS `Kod`,
                        m.ad AS `Malzeme`,
                        CASE WHEN sh.hareket_tipi = 'GIRIS' THEN 'Giriş' ELSE 'Çıkış' END AS `İşlem`,
                        CONCAT(sh.miktar, ' ', m.birim) AS `Miktar`,
                        k.ad_soyad AS `Personel`,
                        COALESCE(sh.aciklama, '-') AS `Açıklama`
                    FROM stok_hareketleri sh
                    INNER JOIN malzemeler m ON m.id = sh.malzeme_id
                    INNER JOIN kullanicilar k ON k.id = sh.kullanici_id
                    ORDER BY sh.id DESC
                    LIMIT 25";

                DataTable dt = DbHelper.Query(sql);
                dgvHareketler.DataSource = dt;

                if (dgvHareketler.Columns["Tarih"] != null) dgvHareketler.Columns["Tarih"]!.FillWeight = 16;
                if (dgvHareketler.Columns["Kod"] != null) dgvHareketler.Columns["Kod"]!.FillWeight = 11;
                if (dgvHareketler.Columns["Malzeme"] != null) dgvHareketler.Columns["Malzeme"]!.FillWeight = 22;
                if (dgvHareketler.Columns["İşlem"] != null) dgvHareketler.Columns["İşlem"]!.FillWeight = 9;
                if (dgvHareketler.Columns["Miktar"] != null) dgvHareketler.Columns["Miktar"]!.FillWeight = 12;
                if (dgvHareketler.Columns["Personel"] != null) dgvHareketler.Columns["Personel"]!.FillWeight = 15;
                if (dgvHareketler.Columns["Açıklama"] != null) dgvHareketler.Columns["Açıklama"]!.FillWeight = 22;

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

        private DataRowView? SeciliSatir()
        {
            return cmbMalzeme.SelectedItem as DataRowView;
        }

        private void SeciliMalzemeBilgisiniGuncelle()
        {
            DataRowView? drv = SeciliSatir();
            if (drv == null)
            {
                lblMevcutStokDeger.Text = "-";
                lblKritikBilgi.Text = "Kritik: -";
                lblTahminiStok.Text = "İşlem sonrası stok: -";
                return;
            }

            int stok = Convert.ToInt32(drv["guncel_stok"]);
            int kritik = Convert.ToInt32(drv["kritik_stok"]);
            string birim = drv["birim"].ToString() ?? string.Empty;

            lblMevcutStokDeger.Text = $"{stok} {birim}";
            lblMevcutStokDeger.ForeColor = stok <= kritik
                ? Color.FromArgb(192, 57, 43)
                : Color.FromArgb(15, 76, 129);
            lblKritikBilgi.Text = $"Kritik: {kritik}";

            TahminiStokGuncelle();
        }

        private void IslemTipiGorunumuGuncelle()
        {
            if (rbGiris.Checked)
            {
                btnKaydet.BackColor = Color.FromArgb(39, 134, 72);
                btnKaydet.Text = "Girişi Kaydet";
            }
            else
            {
                btnKaydet.BackColor = Color.FromArgb(192, 57, 43);
                btnKaydet.Text = "Çıkışı Kaydet";
            }

            TahminiStokGuncelle();
        }

        private void TahminiStokGuncelle()
        {
            DataRowView? drv = SeciliSatir();
            if (drv == null)
                return;

            int stok = Convert.ToInt32(drv["guncel_stok"]);
            int kritik = Convert.ToInt32(drv["kritik_stok"]);
            string birim = drv["birim"].ToString() ?? string.Empty;
            int miktar = Convert.ToInt32(numMiktar.Value);
            int yeniStok = rbGiris.Checked ? stok + miktar : stok - miktar;

            if (yeniStok < 0)
            {
                lblTahminiStok.Text = $"Yetersiz stok! En fazla {stok} {birim} çıkılabilir.";
                lblTahminiStok.ForeColor = Color.FromArgb(185, 40, 40);
            }
            else if (yeniStok <= kritik)
            {
                lblTahminiStok.Text = $"İşlem sonrası stok: {yeniStok} {birim} (Kritik seviyede)";
                lblTahminiStok.ForeColor = Color.FromArgb(190, 100, 0);
            }
            else
            {
                lblTahminiStok.Text = $"İşlem sonrası stok: {yeniStok} {birim}";
                lblTahminiStok.ForeColor = Color.FromArgb(25, 110, 50);
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            DataRowView? drv = SeciliSatir();
            if (drv == null)
            {
                MessageBox.Show("Lütfen bir malzeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int malzemeId = Convert.ToInt32(drv["id"]);
            int miktar = Convert.ToInt32(numMiktar.Value);
            bool girisMi = rbGiris.Checked;
            string hareketTipi = girisMi ? "GIRIS" : "CIKIS";
            string aciklama = txtAciklama.Text.Trim();

            if (Session.KullaniciId <= 0)
            {
                MessageBox.Show("Aktif kullanıcı oturumu bulunamadı. Lütfen yeniden giriş yapın.", "Oturum Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();

                int mevcutStok;
                string birim;

                // Satırı kilitleyerek güncel stoğu güvenle oku
                using (var cmdKontrol = new MySqlCommand(
                    "SELECT guncel_stok, birim FROM malzemeler WHERE id = @id FOR UPDATE",
                    conn, tx))
                {
                    cmdKontrol.Parameters.AddWithValue("@id", malzemeId);
                    using var reader = cmdKontrol.ExecuteReader();
                    if (!reader.Read())
                    {
                        reader.Close();
                        tx.Rollback();
                        MessageBox.Show("Seçilen malzeme veritabanında bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    mevcutStok = reader.GetInt32("guncel_stok");
                    birim = reader.GetString("birim");
                }

                int yeniStok = girisMi ? mevcutStok + miktar : mevcutStok - miktar;
                if (!girisMi && yeniStok < 0)
                {
                    tx.Rollback();
                    MessageBox.Show(
                        $"Yetersiz stok!\n\nMevcut stok: {mevcutStok} {birim}\nÇıkılmak istenen: {miktar} {birim}",
                        "İşlem İptal Edildi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using (var cmdInsert = new MySqlCommand(
                    @"INSERT INTO stok_hareketleri (malzeme_id, kullanici_id, hareket_tipi, miktar, aciklama)
                      VALUES (@malzemeId, @kullaniciId, @tip, @miktar, @aciklama)",
                    conn, tx))
                {
                    cmdInsert.Parameters.AddWithValue("@malzemeId", malzemeId);
                    cmdInsert.Parameters.AddWithValue("@kullaniciId", Session.KullaniciId);
                    cmdInsert.Parameters.AddWithValue("@tip", hareketTipi);
                    cmdInsert.Parameters.AddWithValue("@miktar", miktar);
                    cmdInsert.Parameters.AddWithValue("@aciklama", string.IsNullOrEmpty(aciklama) ? DBNull.Value : aciklama);
                    cmdInsert.ExecuteNonQuery();
                }

                using (var cmdUpdate = new MySqlCommand(
                    "UPDATE malzemeler SET guncel_stok = @yeniStok WHERE id = @id",
                    conn, tx))
                {
                    cmdUpdate.Parameters.AddWithValue("@yeniStok", yeniStok);
                    cmdUpdate.Parameters.AddWithValue("@id", malzemeId);
                    cmdUpdate.ExecuteNonQuery();
                }

                tx.Commit();

                MessageBox.Show(
                    $"Stok {(girisMi ? "girişi" : "çıkışı")} kaydedildi.\n\nÖnceki stok: {mevcutStok} {birim}\nYeni stok: {yeniStok} {birim}",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                numMiktar.Value = 1;
                txtAciklama.Clear();
                MalzemeleriYukle(malzemeId);
                SonHareketleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok hareketi kaydedilirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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

        private void FormuTemizle()
        {
            rbGiris.Checked = true;
            numMiktar.Value = 1;
            txtAciklama.Clear();
            TahminiStokGuncelle();
            numMiktar.Focus();
        }
    }
}