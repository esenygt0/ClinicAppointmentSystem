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
    }
}