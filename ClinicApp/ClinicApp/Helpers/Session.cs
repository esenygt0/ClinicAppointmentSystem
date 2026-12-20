namespace ClinicApp.Helpers
{
    // Giriş yapan kişinin bilgilerini uygulama boyunca tutar.
    public static class Session
    {
        public static int UserId { get; set; }        // Personel (Admin/Secretary/Doctor) için users.id
        public static int PatientId { get; set; }     // Hasta için patients.id
        public static string FullName { get; set; } = "";
        public static string Role { get; set; } = ""; // Admin, Secretary, Doctor veya Patient

        // "Çıkış Yap" düğmesine basıldı mı? (Pencerenin X ile kapatılmasından ayırmak için)
        public static bool LogoutRequested { get; set; }

        public static void Clear()
        {
            UserId = 0;
            PatientId = 0;
            FullName = "";
            Role = "";
            LogoutRequested = false;
        }
    }
}
