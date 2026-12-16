using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository
    {
        public DataTable GetDepartments()
        {
            return DbHelper.ExecuteQuery("SELECT id, name FROM departments ORDER BY name ASC");
        }

        public void AddDepartment(string name)
        {
            DbHelper.ExecuteNonQuery("INSERT INTO departments (name) VALUES (@name)", new MySqlParameter("@name", name));
        }

        public DataTable GetAllDoctors()
        {
            string sql = @"SELECT d.id AS 'ID', u.full_name AS 'Doktor Adı', dep.name AS 'Bölüm', 
                                  u.username AS 'Kullanıcı Adı', d.phone AS 'Telefon', d.department_id
                           FROM doctors d
                           JOIN users u ON d.user_id = u.id
                           JOIN departments dep ON d.department_id = dep.id
                           ORDER BY d.id DESC";
            return DbHelper.ExecuteQuery(sql);
        }

        public DataTable GetDoctorsByDepartment(int departmentId)
        {
            string sql = @"SELECT d.id, u.full_name 
                           FROM doctors d
                           JOIN users u ON d.user_id = u.id
                           WHERE d.department_id = @depId";
            return DbHelper.ExecuteQuery(sql, new MySqlParameter("@depId", departmentId));
        }

        public void AddDoctorWithUser(string fullName, string username, string passwordHash, int departmentId, string phone)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string userSql = @"INSERT INTO users (username, password_hash, full_name, role) 
                                           VALUES (@user, @pass, @name, 'Doctor'); SELECT LAST_INSERT_ID();";
                        int userId;
                        using (var cmdUser = new MySqlCommand(userSql, conn, trans))
                        {
                            cmdUser.Parameters.AddWithValue("@user", username);
                            cmdUser.Parameters.AddWithValue("@pass", passwordHash);
                            cmdUser.Parameters.AddWithValue("@name", fullName);
                            userId = Convert.ToInt32(cmdUser.ExecuteScalar());
                        }

                        string docSql = "INSERT INTO doctors (user_id, department_id, phone) VALUES (@uid, @did, @phone)";
                        using (var cmdDoc = new MySqlCommand(docSql, conn, trans))
                        {
                            cmdDoc.Parameters.AddWithValue("@uid", userId);
                            cmdDoc.Parameters.AddWithValue("@did", departmentId);
                            cmdDoc.Parameters.AddWithValue("@phone", phone);
                            cmdDoc.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}