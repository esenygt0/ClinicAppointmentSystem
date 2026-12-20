using System;
using System.Data;
using MySql.Data.MySqlClient;
using ClinicApp.Models;

namespace ClinicApp.Data
{
    public class PatientRepository
    {
        public DataTable GetAll()
        {
            string sql = "SELECT id AS 'ID', national_id AS 'TC Kimlik', full_name AS 'Ad Soyad', birth_date AS 'Doğum Tarihi', gender AS 'Cinsiyet', phone AS 'Telefon', address AS 'Adres' FROM patients ORDER BY id DESC";
            return DbHelper.ExecuteQuery(sql);
        }

        public DataTable Search(string keyword)
        {
            string sql = "SELECT id AS 'ID', national_id AS 'TC Kimlik', full_name AS 'Ad Soyad', birth_date AS 'Doğum Tarihi', gender AS 'Cinsiyet', phone AS 'Telefon', address AS 'Adres' FROM patients WHERE full_name LIKE @kw OR national_id LIKE @kw ORDER BY id DESC";
            return DbHelper.ExecuteQuery(sql, new MySqlParameter("@kw", $"%{keyword}%"));
        }

        public void Add(Patient p)
        {
            string sql = @"INSERT INTO patients (national_id, full_name, birth_date, gender, phone, address)
                           VALUES (@nid, @name, @bdate, @gender, @phone, @addr)";
            DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@nid", p.NationalId),
                new MySqlParameter("@name", p.FullName),
                new MySqlParameter("@bdate", p.BirthDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@gender", p.Gender),
                new MySqlParameter("@phone", p.Phone),
                new MySqlParameter("@addr", p.Address));
        }

        public void Update(Patient p)
        {
            string sql = @"UPDATE patients SET national_id=@nid, full_name=@name, birth_date=@bdate,
                           gender=@gender, phone=@phone, address=@addr WHERE id=@id";
            DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@id", p.Id),
                new MySqlParameter("@nid", p.NationalId),
                new MySqlParameter("@name", p.FullName),
                new MySqlParameter("@bdate", p.BirthDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@gender", p.Gender),
                new MySqlParameter("@phone", p.Phone),
                new MySqlParameter("@addr", p.Address));
        }

        public void Delete(int id)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM patients WHERE id=@id", new MySqlParameter("@id", id));
        }

        // ---------------- HASTA GİRİŞİ (YENİ) ----------------

        public bool UsernameExists(string username)
        {
            object? result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM patients WHERE username=@u",
                new MySqlParameter("@u", username));
            return Convert.ToInt32(result) > 0;
        }

        // Kullanıcı adı ve şifre (hash) doğruysa hastanın id ve adını döner, yanlışsa boş tablo döner.
        public DataTable Authenticate(string username, string passwordHash)
        {
            return DbHelper.ExecuteQuery(
                "SELECT id, full_name FROM patients WHERE username=@u AND password_hash=@p",
                new MySqlParameter("@u", username),
                new MySqlParameter("@p", passwordHash));
        }

        // Hasta kendi kendine kayıt olur.
        // Sekreter hastayı daha önce kaydetmişse (aynı TC) ve henüz hesabı yoksa,
        // doğum tarihi tutuyorsa mevcut kayda hesap bağlanır; aksi halde yeni kayıt açılır.
        public void Register(Patient p, string username, string passwordHash)
        {
            if (UsernameExists(username))
                throw new Exception("Bu kullanıcı adı başka biri tarafından kullanılıyor. Lütfen başka bir kullanıcı adı seçin.");

            DataTable existing = DbHelper.ExecuteQuery(
                "SELECT id, birth_date, username FROM patients WHERE national_id=@nid",
                new MySqlParameter("@nid", p.NationalId));

            if (existing.Rows.Count > 0)
            {
                DataRow row = existing.Rows[0];

                if (row["username"] != DBNull.Value)
                    throw new Exception("Bu TC kimlik numarasıyla zaten bir hesap oluşturulmuş. Giriş yapmayı deneyin.");

                DateTime savedBirth = Convert.ToDateTime(row["birth_date"]);
                if (savedBirth.Date != p.BirthDate.Date)
                    throw new Exception("Bu TC kimlik numarası klinikte kayıtlı, ancak doğum tarihi uyuşmuyor. Lütfen bilgilerinizi kontrol edin.");

                DbHelper.ExecuteNonQuery(
                    "UPDATE patients SET username=@u, password_hash=@p WHERE id=@id",
                    new MySqlParameter("@u", username),
                    new MySqlParameter("@p", passwordHash),
                    new MySqlParameter("@id", Convert.ToInt32(row["id"])));
                return;
            }

            string sql = @"INSERT INTO patients (national_id, username, password_hash, full_name, birth_date, gender, phone, address)
                           VALUES (@nid, @u, @p, @name, @bdate, @gender, @phone, @addr)";
            DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@nid", p.NationalId),
                new MySqlParameter("@u", username),
                new MySqlParameter("@p", passwordHash),
                new MySqlParameter("@name", p.FullName),
                new MySqlParameter("@bdate", p.BirthDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@gender", p.Gender),
                new MySqlParameter("@phone", p.Phone),
                new MySqlParameter("@addr", p.Address));
        }
    }
}
