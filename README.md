# Klinik Randevu ve Hasta Takip Sistemi

Visual Programming dersi dönem projesi. C# Windows Forms (.NET 9) ve MySQL ile yazılmış, MHRS benzeri bir klinik randevu sistemidir.

## Özellikler

- **Hasta Girişi:** Hastalar kendi hesabını oluşturur ("Kayıt Ol"), giriş yapar, doktor ve saat seçerek randevu alır, randevularını görür ve iptal eder. Muayene sonucu (tanı ve reçete) "Randevularım" sekmesinde görünür.
- **Doktor / Personel Girişi:** Admin, Sekreter ve Doktor rolleri ayrı bir sekmeden giriş yapar.
  - Admin: tüm menüler (hasta, doktor ve bölüm yönetimi, randevu, muayene, rapor)
  - Sekreter: hasta, doktor ve bölüm, randevu, rapor
  - Doktor: randevu, muayene ekranı (yalnızca kendi hastaları), rapor
- Aynı doktor sistemde hasta da olabilir: personel hesabı ile hasta hesabı ayrı tablolarda tutulur.
- Aynı doktor için aynı gün ve saatte çift randevu engellenir.
- Raporlar ekranından CSV çıktısı alınabilir.

## Kurulum

1. **XAMPP** kurun, Control Panel'den **Apache** ve **MySQL**'i başlatın.
2. `http://localhost/phpmyadmin` adresinde `clinic_db` adlı boş bir veritabanı oluşturun (sıralama: `utf8mb4_turkish_ci` veya `utf8mb4_uca1400_turkish_ai_ci`).
3. `clinic_db` seçiliyken **İçe Aktar** sekmesinden `database/clinic_db.sql` dosyasını yükleyin.
   - Veritabanını daha önce eski dosyayla kurduysanız, bunun yerine `database/migration_hasta_girisi.sql` dosyasını bir kez içe aktarın.
4. `ClinicApp/ClinicApp.sln` dosyasını Visual Studio ile açıp `F5` ile çalıştırın.

Bağlantı ayarı `ClinicApp/ClinicApp/Data/DbHelper.cs` içindedir (varsayılan XAMPP: kullanıcı `root`, şifre boş).

## Varsayılan giriş bilgileri

| Rol | Sekme | Kullanıcı adı | Şifre |
|---|---|---|---|
| Admin | Doktor / Personel Girişi | `admin` | `admin123` |
| Doktor | Doktor / Personel Girişi | Admin panelindeki "Doktor & Bölüm" ekranından eklenir | eklerken belirlenir |
| Hasta | Hasta Girişi | Giriş ekranındaki "Kayıt olun" bağlantısından oluşturulur | kayıtta belirlenir |

## Proje yapısı

```
ClinicApp/ClinicApp
  Data/      Veritabanı erişimi (DbHelper, *Repository sınıfları)
  Forms/     Ekranlar (LoginForm, MainForm, PatientPanelForm, ...)
  Helpers/   PasswordHasher (SHA-256), Session (giriş yapan kullanıcı)
  Models/    Patient, Doctor, Appointment, MedicalRecord
database/    clinic_db.sql ve güncelleme dosyaları
```
