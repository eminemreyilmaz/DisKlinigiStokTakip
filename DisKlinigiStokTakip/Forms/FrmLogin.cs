using System.Data;
using DisKlinigiStokTakip.Data;
using DisKlinigiStokTakip.Helpers;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            btnGiris.Click += BtnGiris_Click;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adı ve şifre alanlarını doldurun.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sifreHash = SecurityHelper.Sha256Hash(sifre);

                string sql = @"SELECT id, ad_soyad, kullanici_adi, rol
                               FROM kullanicilar
                               WHERE kullanici_adi = @kadi AND sifre_hash = @sifre AND aktif = 1
                               LIMIT 1";

                DataTable dt = DbHelper.Query(
                    sql,
                    new MySqlParameter("@kadi", kullaniciAdi),
                    new MySqlParameter("@sifre", sifreHash));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Kullanıcı adı veya şifre hatalı.",
                        "Giriş Başarısız",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtSifre.Focus();
                    return;
                }

                DataRow row = dt.Rows[0];
                Session.KullaniciId = Convert.ToInt32(row["id"]);
                Session.AdSoyad = row["ad_soyad"].ToString() ?? string.Empty;
                Session.KullaniciAdi = row["kullanici_adi"].ToString() ?? string.Empty;
                Session.Rol = row["rol"].ToString() ?? string.Empty;

                Hide();
                var dashboard = new FrmDashboard();
                dashboard.FormClosed += (s, args) =>
                {
                    if (dashboard.CikisYapildi)
                    {
                        txtSifre.Clear();
                        txtKullaniciAdi.Focus();
                        Show();
                    }
                    else
                    {
                        Close();
                    }
                };
                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanına bağlanılamadı. XAMPP içinde MySQL servisinin açık olduğundan emin olun.\n\nDetay: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}