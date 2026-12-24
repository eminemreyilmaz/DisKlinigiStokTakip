namespace DisKlinigiStokTakip.Helpers
{
    public static class Session
    {
        public static int KullaniciId { get; set; }
        public static string AdSoyad { get; set; } = string.Empty;
        public static string KullaniciAdi { get; set; } = string.Empty;
        public static string Rol { get; set; } = string.Empty;

        public static bool YoneticiMi => Rol == "Yonetici";

        public static void Temizle()
        {
            KullaniciId = 0;
            AdSoyad = string.Empty;
            KullaniciAdi = string.Empty;
            Rol = string.Empty;
        }
    }
}