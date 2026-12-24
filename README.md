# Diş Kliniği Malzeme Takip Sistemi

C# (Windows Forms) ve MySQL/MariaDB kullanılarak geliştirilmiş diş kliniği malzeme ve stok takip uygulamasıdır.

## Özellikler

- **Kullanıcı Girişi ve Yetkilendirme (`FrmLogin`):** SHA-256 şifre doğrulaması ve `Session` tabanlı oturum yönetimi. Silme işlemleri yalnızca `Yonetici` rolüne açıktır.
- **Genel Bakış Paneli (`FrmDashboard`):** Toplam malzeme çeşidi, kritik stok, son kullanma tarihi yaklaşan (30 gün) ve SKT geçmiş özet kartları ile renkli uyarı tablosu.
- **Malzeme Yönetimi (`FrmMalzemeler`):** Malzeme ekleme, güncelleme, silme, metin araması, kategori filtresi ve kritik stok / SKT renklendirmesi.
- **Stok Giriş / Çıkış (`FrmStokHareket`):** MySQL Transaction (`FOR UPDATE`) ile atomik stok güncelleme, yetersiz stok koruması, personel kaydı ve son 25 hareket listesi.
- **Kategori Yönetimi (`FrmKategoriler`):** Kategori CRUD işlemleri, arama, bağlı malzeme sayısı gösterimi ve bağlı malzemesi olan kategorilerin silinmesini engelleme.
- **Tedarikçi Yönetimi (`FrmTedarikciler`):** Tedarikçi CRUD işlemleri, arama, e-posta doğrulaması ve bağlı malzeme sayısı gösterimi.
- **Hareket Geçmişi ve Raporlama (`FrmHareketGecmisi`):** Tarih aralığı, işlem tipi ve metin filtreleme ile Türkçe Excel uyumlu (UTF-8 BOM, `;` ayraçlı) CSV dışa aktarma.

## Kullanılan Teknolojiler

- C# / Windows Forms (.NET 10.0)
- MySQL / MariaDB (XAMPP)
- `MySql.Data` (Oracle)

## Klasör Yapısı

- `database/dis_klinigi_db.sql` — Veritabanı tablo şemaları ve örnek başlangıç verileri
- `DisKlinigiStokTakip/Data/` — Veritabanı bağlantı ve sorgu yardımcısı (`DbHelper.cs`)
- `DisKlinigiStokTakip/Forms/` — Uygulama ekranları (7 form)
- `DisKlinigiStokTakip/Helpers/` — Şifreleme (`SecurityHelper.cs`) ve oturum yönetimi (`Session.cs`)
- `DisKlinigiStokTakip/Models/` — Model klasörü
- `DisKlinigiStokTakip.slnx` — Visual Studio çözüm dosyası

## Veritabanı Tabloları (`dis_klinigi_db`)

- `kullanicilar`
- `kategoriler`
- `tedarikciler`
- `malzemeler`
- `stok_hareketleri`

## Kurulum ve Çalıştırma

1. **XAMPP** üzerinden **Apache** ve **MySQL** servislerini başlatın.
2. Tarayıcıdan `http://localhost/phpmyadmin` adresine gidip **`dis_klinigi_db`** adında yeni bir veritabanı oluşturun.
3. Oluşturduğunuz veritabanını seçip **İçe aktar (Import)** sekmesinden `database/dis_klinigi_db.sql` dosyasını yükleyin.
4. `DisKlinigiStokTakip.slnx` dosyasını Visual Studio ile açın.
5. Yerel MySQL ayarlarınız farklıysa `DisKlinigiStokTakip/Data/DbHelper.cs` içindeki bağlantı bilgisini güncelleyin.
6. **`F5`** ile projeyi başlatın.

## Varsayılan Giriş Bilgileri

- **Kullanıcı Adı:** `admin`
- **Şifre:** `1234`
- **Rol:** `Yonetici`
