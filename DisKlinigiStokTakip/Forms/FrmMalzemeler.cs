using System.Data;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmMalzemeler : Form
    {
        private int _seciliId = 0;
        private bool _yukleniyor = false;

        public FrmMalzemeler()
        {
            InitializeComponent();

            cmbBirim.Items.AddRange(new object[]
            {
                "Adet", "Kutu", "Şırınga", "Rulo", "Set", "Şişe", "Paket", "Ampul", "Tüp", "Litre"
            });
            cmbBirim.SelectedIndex = 0;

            Load += FrmMalzemeler_Load;
            txtAra.TextChanged += (s, e) => { if (!_yukleniyor) MalzemeleriListele(); };
            cmbKategoriFiltre.SelectedIndexChanged += (s, e) => { if (!_yukleniyor) MalzemeleriListele(); };
            btnFiltreTemizle.Click += BtnFiltreTemizle_Click;
            chkSktVar.CheckedChanged += (s, e) => dtpSkt.Enabled = chkSktVar.Checked;
            dgvMalzemeler.CellClick += DgvMalzemeler_CellClick;
            dgvMalzemeler.CellFormatting += DgvMalzemeler_CellFormatting;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
        }

        private void FrmMalzemeler_Load(object? sender, EventArgs e)
        {
            _yukleniyor = true;
            try
            {
                KategorileriYukle();
                TedarikcileriYukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Başlangıç verileri yüklenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }

            MalzemeleriListele();
        }

        private void KategorileriYukle()
        {
            DataTable dtForm = DbHelper.Query("SELECT id, kategori_adi FROM kategoriler ORDER BY kategori_adi");
            cmbKategori.DataSource = dtForm;
            cmbKategori.DisplayMember = "kategori_adi";
            cmbKategori.ValueMember = "id";

            DataTable dtFiltre = dtForm.Copy();
            DataRow tumu = dtFiltre.NewRow();
            tumu["id"] = 0;
            tumu["kategori_adi"] = "Tüm Kategoriler";
            dtFiltre.Rows.InsertAt(tumu, 0);

            cmbKategoriFiltre.DataSource = dtFiltre;
            cmbKategoriFiltre.DisplayMember = "kategori_adi";
            cmbKategoriFiltre.ValueMember = "id";
            cmbKategoriFiltre.SelectedIndex = 0;
        }

        private void TedarikcileriYukle()
        {
            DataTable dt = DbHelper.Query("SELECT id, firma_adi FROM tedarikciler ORDER BY firma_adi");
            DataRow bos = dt.NewRow();
            bos["id"] = 0;
            bos["firma_adi"] = "(Seçilmedi)";
            dt.Rows.InsertAt(bos, 0);

            cmbTedarikci.DataSource = dt;
            cmbTedarikci.DisplayMember = "firma_adi";
            cmbTedarikci.ValueMember = "id";
            cmbTedarikci.SelectedIndex = 0;
        }

        private void MalzemeleriListele()
        {
            try
            {
                string arama = txtAra.Text.Trim();
                int katId = 0;
                if (cmbKategoriFiltre.SelectedValue != null &&
                    int.TryParse(cmbKategoriFiltre.SelectedValue.ToString(), out int seciliKat))
                {
                    katId = seciliKat;
                }

                string sql = @"
                    SELECT
                        m.id,
                        m.malzeme_kodu,
                        m.ad,
                        m.kategori_id,
                        k.kategori_adi,
                        m.tedarikci_id,
                        COALESCE(t.firma_adi, '-') AS firma_adi,
                        m.birim,
                        COALESCE(m.lot_no, '') AS lot_no,
                        m.son_kullanma_tarihi,
                        m.guncel_stok,
                        m.kritik_stok,
                        m.birim_fiyat
                    FROM malzemeler m
                    INNER JOIN kategoriler k ON k.id = m.kategori_id
                    LEFT JOIN tedarikciler t ON t.id = m.tedarikci_id
                    WHERE (@arama = ''
                           OR m.ad LIKE @aramaLike
                           OR m.malzeme_kodu LIKE @aramaLike
                           OR m.lot_no LIKE @aramaLike)
                      AND (@katId = 0 OR m.kategori_id = @katId)
                    ORDER BY m.id DESC";

                DataTable dt = DbHelper.Query(
                    sql,
                    new MySqlParameter("@arama", arama),
                    new MySqlParameter("@aramaLike", $"%{arama}%"),
                    new MySqlParameter("@katId", katId));

                dgvMalzemeler.DataSource = dt;
                GridSutunlariniAyarla();
                lblToplamKayit.Text = $"{dt.Rows.Count} kayıt";
                dgvMalzemeler.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Malzemeler listelenirken hata oluştu.\n\nDetay: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridSutunlariniAyarla()
        {
            if (dgvMalzemeler.Columns.Count == 0)
                return;

            dgvMalzemeler.ColumnHeadersHeight = 48;

            string[] gizli = { "id", "kategori_id", "tedarikci_id" };
            foreach (string colName in gizli)
            {
                if (dgvMalzemeler.Columns[colName] != null)
                    dgvMalzemeler.Columns[colName]!.Visible = false;
            }

            AyarlaSutun("malzeme_kodu", "Kod", 10);
            AyarlaSutun("ad", "Malzeme Adı", 24);
            AyarlaSutun("kategori_adi", "Kategori", 17);
            AyarlaSutun("firma_adi", "Tedarikçi", 19);
            AyarlaSutun("birim", "Birim", 8);
            AyarlaSutun("lot_no", "Lot No", 12);
            AyarlaSutun("son_kullanma_tarihi", "SKT", 12, "dd.MM.yyyy", "-");
            AyarlaSutun("guncel_stok", "Stok", 7, null, null, DataGridViewContentAlignment.MiddleCenter);
            AyarlaSutun("kritik_stok", "Kritik", 7, null, null, DataGridViewContentAlignment.MiddleCenter);
            AyarlaSutun("birim_fiyat", "Fiyat (TL)", 13, "N2", null, DataGridViewContentAlignment.MiddleRight);
        }

        private void AyarlaSutun(
            string name,
            string header,
            float weight,
            string? format = null,
            string? nullValue = null,
            DataGridViewContentAlignment? align = null)
        {
            DataGridViewColumn? col = dgvMalzemeler.Columns[name];
            if (col == null)
                return;

            col.HeaderText = header;
            col.FillWeight = weight;
            if (format != null)
                col.DefaultCellStyle.Format = format;
            if (nullValue != null)
                col.DefaultCellStyle.NullValue = nullValue;
            if (align.HasValue)
                col.DefaultCellStyle.Alignment = align.Value;
        }

        private void DgvMalzemeler_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvMalzemeler.Columns.Contains("guncel_stok"))
                return;

            DataGridViewRow row = dgvMalzemeler.Rows[e.RowIndex];
            if (row.Cells["guncel_stok"].Value == null || row.Cells["guncel_stok"].Value == DBNull.Value)
                return;

            int stok = Convert.ToInt32(row.Cells["guncel_stok"].Value);
            int kritik = Convert.ToInt32(row.Cells["kritik_stok"].Value);
            object? sktObj = row.Cells["son_kullanma_tarihi"].Value;

            if (sktObj != null && sktObj != DBNull.Value)
            {
                DateTime skt = Convert.ToDateTime(sktObj).Date;
                if (skt < DateTime.Today)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 228);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(145, 25, 25);
                    return;
                }
                if (skt <= DateTime.Today.AddDays(30))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(133, 88, 0);
                    return;
                }
            }

            if (stok <= kritik)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 238, 215);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(140, 70, 0);
            }
        }

        private void DgvMalzemeler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvMalzemeler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["id"].Value);

            string kod = row.Cells["malzeme_kodu"].Value?.ToString() ?? string.Empty;
            lblFormBaslik.Text = $"Malzeme Düzenle ({kod})";
            txtKod.Text = kod;
            txtAd.Text = row.Cells["ad"].Value?.ToString() ?? string.Empty;

            if (row.Cells["kategori_id"].Value != DBNull.Value)
                cmbKategori.SelectedValue = Convert.ToInt32(row.Cells["kategori_id"].Value);

            object? tedVal = row.Cells["tedarikci_id"].Value;
            cmbTedarikci.SelectedValue = (tedVal == null || tedVal == DBNull.Value) ? 0 : Convert.ToInt32(tedVal);

            cmbBirim.Text = row.Cells["birim"].Value?.ToString() ?? string.Empty;
            txtLotNo.Text = row.Cells["lot_no"].Value?.ToString() ?? string.Empty;

            object? sktVal = row.Cells["son_kullanma_tarihi"].Value;
            if (sktVal != null && sktVal != DBNull.Value)
            {
                chkSktVar.Checked = true;
                dtpSkt.Value = Convert.ToDateTime(sktVal);
            }
            else
            {
                chkSktVar.Checked = false;
            }

            numGuncelStok.Value = Math.Clamp(
                Convert.ToDecimal(row.Cells["guncel_stok"].Value),
                numGuncelStok.Minimum,
                numGuncelStok.Maximum);

            numKritikStok.Value = Math.Clamp(
                Convert.ToDecimal(row.Cells["kritik_stok"].Value),
                numKritikStok.Minimum,
                numKritikStok.Maximum);

            numBirimFiyat.Value = Math.Clamp(
                Convert.ToDecimal(row.Cells["birim_fiyat"].Value),
                numBirimFiyat.Minimum,
                numBirimFiyat.Maximum);

            btnGuncelle.Enabled = true;
            btnSil.Enabled = true;
        }

        private bool FormuDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtKod.Text))
            {
                Uyari("Lütfen malzeme kodunu girin.");
                txtKod.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                Uyari("Lütfen malzeme adını girin.");
                txtAd.Focus();
                return false;
            }

            if (cmbKategori.SelectedValue == null || Convert.ToInt32(cmbKategori.SelectedValue) <= 0)
            {
                Uyari("Lütfen geçerli bir kategori seçin.");
                cmbKategori.Focus();
                return false;
            }

            string birim = cmbBirim.Text.Trim();
            if (string.IsNullOrEmpty(birim) || birim.Length > 20)
            {
                Uyari("Lütfen birim bilgisini girin (en fazla 20 karakter).");
                cmbBirim.Focus();
                return false;
            }

            return true;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (!FormuDogrula())
                return;

            try
            {
                string sql = @"
                    INSERT INTO malzemeler
                        (malzeme_kodu, ad, kategori_id, tedarikci_id, birim, lot_no,
                         son_kullanma_tarihi, guncel_stok, kritik_stok, birim_fiyat)
                    VALUES
                        (@kod, @ad, @katId, @tedId, @birim, @lotNo,
                         @skt, @stok, @kritik, @fiyat)";

                DbHelper.Execute(sql, ParametreleriOlustur());
                MessageBox.Show("Malzeme başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MalzemeleriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                Uyari("Bu malzeme kodu zaten kayıtlı. Lütfen farklı bir kod girin.");
                txtKod.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt eklenirken hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            if (_seciliId <= 0)
            {
                Uyari("Lütfen önce tablodan güncellenecek malzemeyi seçin.");
                return;
            }

            if (!FormuDogrula())
                return;

            try
            {
                string sql = @"
                    UPDATE malzemeler SET
                        malzeme_kodu = @kod,
                        ad = @ad,
                        kategori_id = @katId,
                        tedarikci_id = @tedId,
                        birim = @birim,
                        lot_no = @lotNo,
                        son_kullanma_tarihi = @skt,
                        guncel_stok = @stok,
                        kritik_stok = @kritik,
                        birim_fiyat = @fiyat
                    WHERE id = @id";

                var liste = new List<MySqlParameter>(ParametreleriOlustur())
                {
                    new MySqlParameter("@id", _seciliId)
                };

                DbHelper.Execute(sql, liste.ToArray());
                MessageBox.Show("Malzeme bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MalzemeleriListele();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                Uyari("Bu malzeme kodu başka bir kayıtta kullanılıyor.");
                txtKod.Focus();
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
                Uyari("Malzeme silme işlemi yalnızca Yönetici yetkisine sahip kullanıcılar tarafından yapılabilir.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                $"'{txtAd.Text.Trim()}' malzemesini silmek istediğinize emin misiniz?\n\nBu malzemeye ait stok hareket kayıtları da silinecektir.",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                DbHelper.Execute("DELETE FROM malzemeler WHERE id = @id", new MySqlParameter("@id", _seciliId));
                MessageBox.Show("Malzeme silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MalzemeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu.\n\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MySqlParameter[] ParametreleriOlustur()
        {
            int tedId = cmbTedarikci.SelectedValue == null ? 0 : Convert.ToInt32(cmbTedarikci.SelectedValue);
            string lot = txtLotNo.Text.Trim();

            return new[]
            {
                new MySqlParameter("@kod", txtKod.Text.Trim().ToUpperInvariant()),
                new MySqlParameter("@ad", txtAd.Text.Trim()),
                new MySqlParameter("@katId", Convert.ToInt32(cmbKategori.SelectedValue)),
                new MySqlParameter("@tedId", tedId == 0 ? DBNull.Value : tedId),
                new MySqlParameter("@birim", cmbBirim.Text.Trim()),
                new MySqlParameter("@lotNo", string.IsNullOrEmpty(lot) ? DBNull.Value : lot),
                new MySqlParameter("@skt", chkSktVar.Checked ? dtpSkt.Value.Date : DBNull.Value),
                new MySqlParameter("@stok", Convert.ToInt32(numGuncelStok.Value)),
                new MySqlParameter("@kritik", Convert.ToInt32(numKritikStok.Value)),
                new MySqlParameter("@fiyat", numBirimFiyat.Value)
            };
        }

        private void BtnFiltreTemizle_Click(object? sender, EventArgs e)
        {
            _yukleniyor = true;
            txtAra.Clear();
            if (cmbKategoriFiltre.Items.Count > 0)
                cmbKategoriFiltre.SelectedIndex = 0;
            _yukleniyor = false;
            MalzemeleriListele();
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            lblFormBaslik.Text = "Yeni Malzeme Ekle";
            txtKod.Clear();
            txtAd.Clear();
            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;
            if (cmbTedarikci.Items.Count > 0)
                cmbTedarikci.SelectedIndex = 0;
            if (cmbBirim.Items.Count > 0)
                cmbBirim.SelectedIndex = 0;
            txtLotNo.Clear();
            chkSktVar.Checked = true;
            dtpSkt.Value = DateTime.Today.AddMonths(6);
            numGuncelStok.Value = 0;
            numKritikStok.Value = 5;
            numBirimFiyat.Value = 0;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            dgvMalzemeler.ClearSelection();
            txtKod.Focus();
        }

        private static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}