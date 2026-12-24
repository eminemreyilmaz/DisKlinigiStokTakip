using System.Data;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmKategoriler : Form
    {
        private int _seciliId = 0;

        public FrmKategoriler()
        {
            InitializeComponent();

            Load += (s, e) => KategorileriListele();
            txtAra.TextChanged += (s, e) => KategorileriListele();
            btnAraTemizle.Click += (s, e) => { txtAra.Clear(); txtAra.Focus(); };
            dgvKategoriler.CellClick += DgvKategoriler_CellClick;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
        }

        private void KategorileriListele()
        {
            try
            {
                string arama = txtAra.Text.Trim();

                string sql = @"
                    SELECT
                        k.id,
                        k.kategori_adi,
                        COUNT(m.id) AS malzeme_sayisi
                    FROM kategoriler k
                    LEFT JOIN malzemeler m ON m.kategori_id = k.id
                    WHERE (@arama = '' OR k.kategori_adi LIKE @aramaLike)
                    GROUP BY k.id, k.kategori_adi
                    ORDER BY k.kategori_adi ASC";

                DataTable dt = DbHelper.Query(
                    sql,
                    new MySqlParameter("@arama", arama),
                    new MySqlParameter("@aramaLike", $"%{arama}%"));

                dgvKategoriler.DataSource = dt;

                if (dgvKategoriler.Columns["id"] != null)
                    dgvKategoriler.Columns["id"]!.Visible = false;

                if (dgvKategoriler.Columns["kategori_adi"] != null)
                {
                    dgvKategoriler.Columns["kategori_adi"]!.HeaderText = "Kategori Adı";
                    dgvKategoriler.Columns["kategori_adi"]!.FillWeight = 70;
                }

                if (dgvKategoriler.Columns["malzeme_sayisi"] != null)
                {
                    dgvKategoriler.Columns["malzeme_sayisi"]!.HeaderText = "Bağlı Malzeme";
                    dgvKategoriler.Columns["malzeme_sayisi"]!.FillWeight = 30;
                    dgvKategoriler.Columns["malzeme_sayisi"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                lblToplamKayit.Text = $"{dt.Rows.Count} kayıt";
                dgvKategoriler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler listelenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvKategoriler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvKategoriler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["id"].Value);
            txtKategoriAdi.Text = row.Cells["kategori_adi"].Value?.ToString() ?? string.Empty;
            lblFormBaslik.Text = "Kategori Düzenle";
            btnGuncelle.Enabled = true;
            btnSil.Enabled = true;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            string adi = txtKategoriAdi.Text.Trim();
            if (string.IsNullOrEmpty(adi))
            {
                Uyari("Lütfen kategori adını girin.");
                txtKategoriAdi.Focus();
                return;
            }

            try
            {
                DbHelper.Execute(
                    "INSERT INTO kategoriler (kategori_adi) VALUES (@adi)",
                    new MySqlParameter("@adi", adi));

                MessageBox.Show("Kategori başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                KategorileriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                Uyari("Bu kategori adı zaten kayıtlı. Lütfen farklı bir ad girin.");
                txtKategoriAdi.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori eklenirken hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                Uyari("Lütfen önce tablodan güncellenecek kategoriyi seçin.");
                return;
            }

            string adi = txtKategoriAdi.Text.Trim();
            if (string.IsNullOrEmpty(adi))
            {
                Uyari("Lütfen kategori adını girin.");
                txtKategoriAdi.Focus();
                return;
            }

            try
            {
                DbHelper.Execute(
                    "UPDATE kategoriler SET kategori_adi = @adi WHERE id = @id",
                    new MySqlParameter("@adi", adi),
                    new MySqlParameter("@id", _seciliId));

                MessageBox.Show("Kategori güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                KategorileriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                Uyari("Bu kategori adı başka bir kayıtta kullanılıyor.");
                txtKategoriAdi.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (_seciliId <= 0)
                return;

            if (!Session.YoneticiMi)
            {
                Uyari("Kategori silme işlemi yalnızca Yönetici yetkisine sahip kullanıcılar tarafından yapılabilir.");
                return;
            }

            try
            {
                int bagliSayi = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM malzemeler WHERE kategori_id = @id",
                    new MySqlParameter("@id", _seciliId)) ?? 0);

                if (bagliSayi > 0)
                {
                    Uyari($"Bu kategoriye bağlı {bagliSayi} malzeme bulunuyor.\n\nSilmeden önce bu malzemelerin kategorisini değiştirin.");
                    return;
                }

                DialogResult cevap = MessageBox.Show(
                    $"'{txtKategoriAdi.Text.Trim()}' kategorisini silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes)
                    return;

                DbHelper.Execute(
                    "DELETE FROM kategoriler WHERE id = @id",
                    new MySqlParameter("@id", _seciliId));

                MessageBox.Show("Kategori silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                KategorileriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                Uyari("Bu kategori başka kayıtlarda kullanıldığı için silinemiyor.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            lblFormBaslik.Text = "Yeni Kategori Ekle";
            txtKategoriAdi.Clear();
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            dgvKategoriler.ClearSelection();
            txtKategoriAdi.Focus();
        }

        private static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}