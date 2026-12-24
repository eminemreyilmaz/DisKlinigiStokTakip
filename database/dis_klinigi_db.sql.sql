-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Anamakine: 127.0.0.1
-- Üretim Zamanı: 24 Ara 2026, 00:27:00
-- Sunucu sürümü: 10.11.20-MariaDB
-- PHP Sürümü: 8.6.1

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Veritabanı: `dis_klinigi_db`
--

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kategoriler`
--

CREATE TABLE `kategoriler` (
  `id` int(11) NOT NULL,
  `kategori_adi` varchar(80) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `kategoriler`
--

INSERT INTO `kategoriler` (`id`, `kategori_adi`) VALUES
(2, 'Anestezi'),
(5, 'Cerrahi ve Frez'),
(1, 'Dolgu ve Restoratif'),
(3, 'Sarf ve Koruyucu'),
(4, 'Sterilizasyon');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `kullanicilar`
--

CREATE TABLE `kullanicilar` (
  `id` int(11) NOT NULL,
  `ad_soyad` varchar(100) NOT NULL,
  `kullanici_adi` varchar(50) NOT NULL,
  `sifre_hash` varchar(64) NOT NULL,
  `rol` enum('Yonetici','Personel') NOT NULL DEFAULT 'Personel',
  `aktif` tinyint(1) NOT NULL DEFAULT 1,
  `olusturma_tarihi` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `kullanicilar`
--

INSERT INTO `kullanicilar` (`id`, `ad_soyad`, `kullanici_adi`, `sifre_hash`, `rol`, `aktif`, `olusturma_tarihi`) VALUES
(1, 'Dt. Ahmet Yılmaz', 'admin', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'Yonetici', 1, '2026-12-22 03:01:31'),
(2, 'Ayşe Demir', 'asistan', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'Personel', 1, '2026-12-22 03:01:31');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `malzemeler`
--

CREATE TABLE `malzemeler` (
  `id` int(11) NOT NULL,
  `malzeme_kodu` varchar(30) NOT NULL,
  `ad` varchar(120) NOT NULL,
  `kategori_id` int(11) NOT NULL,
  `tedarikci_id` int(11) DEFAULT NULL,
  `birim` varchar(20) NOT NULL,
  `lot_no` varchar(40) DEFAULT NULL,
  `son_kullanma_tarihi` date DEFAULT NULL,
  `guncel_stok` int(11) NOT NULL DEFAULT 0,
  `kritik_stok` int(11) NOT NULL DEFAULT 5,
  `birim_fiyat` decimal(10,2) NOT NULL DEFAULT 0.00
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `malzemeler`
--

INSERT INTO `malzemeler` (`id`, `malzeme_kodu`, `ad`, `kategori_id`, `tedarikci_id`, `birim`, `lot_no`, `son_kullanma_tarihi`, `guncel_stok`, `kritik_stok`, `birim_fiyat`) VALUES
(1, 'MLZ-001', 'Kompozit Dolgu A2 (4g)', 1, 1, 'Şırınga', 'LOT-2601A', '2027-06-20', 18, 5, 420.00),
(2, 'MLZ-002', 'Artikain Anestezik Ampul', 2, 1, 'Kutu', 'LOT-2512B', '2027-01-03', 3, 6, 380.00),
(3, 'MLZ-003', 'Pudrasız Nitril Eldiven (M)', 3, 2, 'Kutu', 'LOT-2603C', '2027-12-22', 3, 10, 145.00),
(4, 'MLZ-004', 'Sterilizasyon Rulosu 10cm', 4, 2, 'Rulo', 'LOT-2508D', '2026-12-17', 7, 3, 210.00),
(5, 'MLZ-005', 'Elmas Rond Frez Seti', 5, 1, 'Set', 'LOT-2602E', NULL, 9, 4, 310.00),
(6, 'MLZ-006', 'Diş İpi', 2, NULL, 'Adet', NULL, '2027-06-24', 4, 5, 290.00);

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `stok_hareketleri`
--

CREATE TABLE `stok_hareketleri` (
  `id` int(11) NOT NULL,
  `malzeme_id` int(11) NOT NULL,
  `kullanici_id` int(11) NOT NULL,
  `hareket_tipi` enum('GIRIS','CIKIS') NOT NULL,
  `miktar` int(11) NOT NULL,
  `aciklama` varchar(255) DEFAULT NULL,
  `tarih` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `stok_hareketleri`
--

INSERT INTO `stok_hareketleri` (`id`, `malzeme_id`, `kullanici_id`, `hareket_tipi`, `miktar`, `aciklama`, `tarih`) VALUES
(1, 2, 1, 'GIRIS', 1, NULL, '2026-12-24 01:30:23'),
(2, 2, 1, 'CIKIS', 2, NULL, '2026-12-24 01:31:03');

-- --------------------------------------------------------

--
-- Tablo için tablo yapısı `tedarikciler`
--

CREATE TABLE `tedarikciler` (
  `id` int(11) NOT NULL,
  `firma_adi` varchar(120) NOT NULL,
  `yetkili_kisi` varchar(80) DEFAULT NULL,
  `telefon` varchar(25) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `adres` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Tablo döküm verisi `tedarikciler`
--

INSERT INTO `tedarikciler` (`id`, `firma_adi`, `yetkili_kisi`, `telefon`, `email`, `adres`) VALUES
(1, 'Anadolu Dental Depo', 'Mehmet Kaya', '0362 555 10 20', 'siparis@anadoludental.example', 'Samsun'),
(2, 'Karadeniz Medikal', 'Zeynep Aksoy', '0212 555 30 40', 'satis@karadenizmed.example', 'İstanbul'),
(4, 'emin firma', 'emre', '05327576432', 'emre@gmail.com', 'trabzon');

--
-- Dökümü yapılmış tablolar için indeksler
--

--
-- Tablo için indeksler `kategoriler`
--
ALTER TABLE `kategoriler`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `kategori_adi` (`kategori_adi`);

--
-- Tablo için indeksler `kullanicilar`
--
ALTER TABLE `kullanicilar`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `kullanici_adi` (`kullanici_adi`);

--
-- Tablo için indeksler `malzemeler`
--
ALTER TABLE `malzemeler`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `malzeme_kodu` (`malzeme_kodu`),
  ADD KEY `kategori_id` (`kategori_id`),
  ADD KEY `tedarikci_id` (`tedarikci_id`);

--
-- Tablo için indeksler `stok_hareketleri`
--
ALTER TABLE `stok_hareketleri`
  ADD PRIMARY KEY (`id`),
  ADD KEY `malzeme_id` (`malzeme_id`),
  ADD KEY `kullanici_id` (`kullanici_id`);

--
-- Tablo için indeksler `tedarikciler`
--
ALTER TABLE `tedarikciler`
  ADD PRIMARY KEY (`id`);

--
-- Dökümü yapılmış tablolar için AUTO_INCREMENT değeri
--

--
-- Tablo için AUTO_INCREMENT değeri `kategoriler`
--
ALTER TABLE `kategoriler`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- Tablo için AUTO_INCREMENT değeri `kullanicilar`
--
ALTER TABLE `kullanicilar`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Tablo için AUTO_INCREMENT değeri `malzemeler`
--
ALTER TABLE `malzemeler`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- Tablo için AUTO_INCREMENT değeri `stok_hareketleri`
--
ALTER TABLE `stok_hareketleri`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Tablo için AUTO_INCREMENT değeri `tedarikciler`
--
ALTER TABLE `tedarikciler`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Dökümü yapılmış tablolar için kısıtlamalar
--

--
-- Tablo kısıtlamaları `malzemeler`
--
ALTER TABLE `malzemeler`
  ADD CONSTRAINT `malzemeler_ibfk_1` FOREIGN KEY (`kategori_id`) REFERENCES `kategoriler` (`id`),
  ADD CONSTRAINT `malzemeler_ibfk_2` FOREIGN KEY (`tedarikci_id`) REFERENCES `tedarikciler` (`id`) ON DELETE SET NULL;

--
-- Tablo kısıtlamaları `stok_hareketleri`
--
ALTER TABLE `stok_hareketleri`
  ADD CONSTRAINT `stok_hareketleri_ibfk_1` FOREIGN KEY (`malzeme_id`) REFERENCES `malzemeler` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `stok_hareketleri_ibfk_2` FOREIGN KEY (`kullanici_id`) REFERENCES `kullanicilar` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
