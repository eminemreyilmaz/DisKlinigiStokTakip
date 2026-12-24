using System.Data;
using System.Net.Mail;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmTedarikciler : Form
    {
        private int _seciliId = 0;

        public FrmTedarikciler()
        {
            InitializeComponent();

            Load += (s, e) => TedarikcileriListele();
            txtAra.TextChanged += (s, e) => TedarikcileriListele();
            btnAraTemizle.Click += (s, e) => { txtAra.Clear(); txtAra.Focus(); };
            dgvTedarikciler.CellClick += DgvTedarikciler_CellClick;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
        }

        private void TedarikcileriListele()
        {
            try
            {
                string arama = txtAra.Text.Trim();

                string sql = @"
                    SELECT
                        t.id,
                        t.firma_adi,
                        COALESCE(t.yetkili_kisi, '') AS yetkili_kisi,
                        COALESCE(t.telefon, '') AS telefon,
                        COALESCE(t.email, '') AS email,
                        COALESCE(t.adres, '') AS adres,
                        COUNT(m.id) AS malzeme_sayisi
                    FROM tedarikciler t
                    LEFT JOIN malzemeler m ON m.tedarikci_id = t.id
                    WHERE (@arama = ''
                           OR t.firma_adi LIKE @aramaLike
                           OR COALESCE(t.yetkili_kisi, '') LIKE @aramaLike
                           OR COALESCE(t.telefon, '') LIKE @aramaLike
                           OR COALESCE(t.email, '') LIKE @aramaLike
                           OR COALESCE(t.adres, '') LIKE @aramaLike)
                    GROUP BY t.id, t.firma_adi, t.yetkili_kisi, t.telefon, t.email, t.adres
                    ORDER BY t.firma_adi ASC";

                DataTable dt = DbHelper.Query(
                    sql,
                    new MySqlParameter("@arama", arama),
                    new MySqlParameter("@aramaLike", $"%{arama}%"));

                dgvTedarikciler.DataSource = dt;
                SutunlariAyarla();
                lblToplamKayit.Text = $"{dt.Rows.Count} kayıt";
                dgvTedarikciler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tedarikçiler listelenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SutunlariAyarla()
        {
            if (dgvTedarikciler.Columns["id"] != null)
                dgvTedarikciler.Columns["id"]!.Visible = false;

            AyarlaSutun("firma_adi", "Firma Adı", 24);
            AyarlaSutun("yetkili_kisi", "Yetkili Kişi", 16);
            AyarlaSutun("telefon", "Telefon", 14);
            AyarlaSutun("email", "E-posta", 18);
            AyarlaSutun("adres", "Adres", 22);
            AyarlaSutun("malzeme_sayisi", "Malzeme", 10, DataGridViewContentAlignment.MiddleCenter);
        }

        private void AyarlaSutun(
            string name,
            string header,
            float weight,
            DataGridViewContentAlignment? align = null)
        {
            DataGridViewColumn? col = dgvTedarikciler.Columns[name];
            if (col == null)
                return;

            col.HeaderText = header;
            col.FillWeight = weight;
            if (align.HasValue)
                col.DefaultCellStyle.Alignment = align.Value;
        }

        private void DgvTedarikciler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTedarikciler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["id"].Value);

            txtFirmaAdi.Text = row.Cells["firma_adi"].Value?.ToString() ?? string.Empty;
            txtYetkili.Text = row.Cells["yetkili_kisi"].Value?.ToString() ?? string.Empty;
            txtTelefon.Text = row.Cells["telefon"].Value?.ToString() ?? string.Empty;
            txtEmail.Text = row.Cells["email"].Value?.ToString() ?? string.Empty;
            txtAdres.Text = row.Cells["adres"].Value?.ToString() ?? string.Empty;

            lblFormBaslik.Text = "Tedarikçi Düzenle";
            btnGuncelle.Enabled = true;
            btnSil.Enabled = true;
        }

        private bool FormuDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text))
            {
                Uyari("Lütfen firma adını girin.");
                txtFirmaAdi.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                if (!MailAddress.TryCreate(email, out MailAddress? addr) || !addr.Host.Contains('.'))
                {
                    Uyari("Lütfen geçerli bir e-posta adresi girin (veya alanı boş bırakın).");
                    txtEmail.Focus();
                    return false;
                }
            }

            return true;
        }

        private MySqlParameter[] ParametreleriOlustur()
        {
            static object BosVeyaDeger(string metin) =>
                string.IsNullOrWhiteSpace(metin) ? DBNull.Value : metin.Trim();

            return new[]
            {
                new MySqlParameter("@firma", txtFirmaAdi.Text.Trim()),
                new MySqlParameter("@yetkili", BosVeyaDeger(txtYetkili.Text)),
                new MySqlParameter("@telefon", BosVeyaDeger(txtTelefon.Text)),
                new MySqlParameter("@email", BosVeyaDeger(txtEmail.Text)),
                new MySqlParameter("@adres", BosVeyaDeger(txtAdres.Text))
            };
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (!FormuDogrula())
                return;

            try
            {
                string sql = @"
                    INSERT INTO tedarikciler (firma_adi, yetkili_kisi, telefon, email, adres)
                    VALUES (@firma, @yetkili, @telefon, @email, @adres)";

                DbHelper.Execute(sql, ParametreleriOlustur());
                MessageBox.Show("Tedarikçi başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                TedarikcileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tedarikçi eklenirken hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                Uyari("Lütfen önce tablodan güncellenecek tedarikçiyi seçin.");
                return;
            }

            if (!FormuDogrula())
                return;

            try
            {
                string sql = @"
                    UPDATE tedarikciler SET
                        firma_adi = @firma,
                        yetkili_kisi = @yetkili,
                        telefon = @telefon,
                        email = @email,
                        adres = @adres
                    WHERE id = @id";

                var liste = new List<MySqlParameter>(ParametreleriOlustur())
                {
                    new MySqlParameter("@id", _seciliId)
                };

                DbHelper.Execute(sql, liste.ToArray());
                MessageBox.Show("Tedarikçi bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                TedarikcileriListele();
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
                Uyari("Tedarikçi silme işlemi yalnızca Yönetici yetkisine sahip kullanıcılar tarafından yapılabilir.");
                return;
            }

            try
            {
                int bagliSayi = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM malzemeler WHERE tedarikci_id = @id",
                    new MySqlParameter("@id", _seciliId)) ?? 0);

                string ekNot = bagliSayi > 0
                    ? $"\n\nBu tedarikçiye bağlı {bagliSayi} malzeme bulunuyor; veritabanı ayarına bağlı olarak bu bağlantı kaldırılabilir veya silme işlemi engellenebilir."
                    : string.Empty;

                DialogResult cevap = MessageBox.Show(
                    $"'{txtFirmaAdi.Text.Trim()}' tedarikçisini silmek istediğinize emin misiniz?{ekNot}",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes)
                    return;

                DbHelper.Execute(
                    "DELETE FROM tedarikciler WHERE id = @id",
                    new MySqlParameter("@id", _seciliId));

                MessageBox.Show("Tedarikçi silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                TedarikcileriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                Uyari("Bu tedarikçiye bağlı malzemeler bulunduğu için silinemiyor. Önce malzemelerin tedarikçisini değiştirin.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            lblFormBaslik.Text = "Yeni Tedarikçi Ekle";
            txtFirmaAdi.Clear();
            txtYetkili.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            txtAdres.Clear();
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            dgvTedarikciler.ClearSelection();
            txtFirmaAdi.Focus();
        }

        private static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}