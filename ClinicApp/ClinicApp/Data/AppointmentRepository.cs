using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ClinicApp.Models;

namespace ClinicApp.Data
{
    public class AppointmentRepository
    {
        public DataTable GetAll()
        {
            string sql = @"SELECT a.id AS 'ID', p.full_name AS 'Patient', u.full_name AS 'Doctor',
                                  dep.name AS 'Department', a.appointment_date AS 'Date',
                                  a.appointment_time AS 'Time', a.status AS 'Status', a.notes AS 'Notes'
                           FROM appointments a
                           JOIN patients p ON a.patient_id = p.id
                           JOIN doctors d ON a.doctor_id = d.id
                           JOIN users u ON d.user_id = u.id
                           JOIN departments dep ON d.department_id = dep.id
                           ORDER BY a.appointment_date DESC, a.appointment_time ASC";
            return DbHelper.ExecuteQuery(sql);
        }

        // YENİ: Doktor giriş yaptığında sadece kendi hastalarının randevularını görsün.
        public DataTable GetByDoctorUser(int userId)
        {
            string sql = @"SELECT a.id AS 'ID', p.full_name AS 'Patient', u.full_name AS 'Doctor',
                                  dep.name AS 'Department', a.appointment_date AS 'Date',
                                  a.appointment_time AS 'Time', a.status AS 'Status', a.notes AS 'Notes'
                           FROM appointments a
                           JOIN patients p ON a.patient_id = p.id
                           JOIN doctors d ON a.doctor_id = d.id
                           JOIN users u ON d.user_id = u.id
                           JOIN departments dep ON d.department_id = dep.id
                           WHERE d.user_id = @uid
                           ORDER BY a.appointment_date DESC, a.appointment_time ASC";
            return DbHelper.ExecuteQuery(sql, new MySqlParameter("@uid", userId));
        }

        // YENİ: Hastanın kendi randevuları (muayene sonucu varsa tanı ve reçete de gelir).
        public DataTable GetByPatient(int patientId)
        {
            string sql = @"SELECT a.id AS 'ID', dep.name AS 'Department', u.full_name AS 'Doctor',
                                  a.appointment_date AS 'Date', a.appointment_time AS 'Time',
                                  a.status AS 'Status', mr.diagnosis AS 'Diagnosis', mr.prescription AS 'Prescription'
                           FROM appointments a
                           JOIN doctors d ON a.doctor_id = d.id
                           JOIN users u ON d.user_id = u.id
                           JOIN departments dep ON d.department_id = dep.id
                           LEFT JOIN medical_records mr ON mr.appointment_id = a.id
                           WHERE a.patient_id = @pid
                           ORDER BY a.appointment_date DESC, a.appointment_time DESC";
            return DbHelper.ExecuteQuery(sql, new MySqlParameter("@pid", patientId));
        }

        // YENİ: Doktorun o gün dolu olan saatleri ("09:00" biçiminde).
        public List<string> GetBookedTimes(int doctorId, DateTime date)
        {
            string sql = @"SELECT TIME_FORMAT(appointment_time, '%H:%i') AS t FROM appointments
                           WHERE doctor_id=@did AND appointment_date=@date AND status != 'Cancelled'";
            DataTable dt = DbHelper.ExecuteQuery(sql,
                new MySqlParameter("@did", doctorId),
                new MySqlParameter("@date", date.ToString("yyyy-MM-dd")));

            var list = new List<string>();
            foreach (DataRow row in dt.Rows)
                list.Add(row["t"].ToString()!);
            return list;
        }

        public void Add(Appointment app)
        {
            // Veritabanında (doctor_id, appointment_date, appointment_time) UNIQUE tanımlı.
            // Yine de önceden kontrol edip kullanıcıya Türkçe anlaşılır uyarı verelim:
            string checkSql = @"SELECT COUNT(*) FROM appointments
                                WHERE doctor_id=@did AND appointment_date=@date AND appointment_time=@time AND status != 'Cancelled'";
            int count = Convert.ToInt32(DbHelper.ExecuteScalar(checkSql,
                new MySqlParameter("@did", app.DoctorId),
                new MySqlParameter("@date", app.AppointmentDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@time", app.AppointmentTime)));

            if (count > 0)
                throw new Exception("The selected doctor already has an appointment at this date and time!");

            // İptal edilmiş bir randevu aynı saati tutuyorsa UNIQUE kuralı yeni kaydı engellerdi.
            // ON DUPLICATE KEY UPDATE ile o iptal kaydı yeni randevuya dönüştürülür.
            string sql = @"INSERT INTO appointments (patient_id, doctor_id, appointment_date, appointment_time, status, notes)
                           VALUES (@pid, @did, @date, @time, 'Scheduled', @notes)
                           ON DUPLICATE KEY UPDATE patient_id=@pid, status='Scheduled', notes=@notes";
            DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@pid", app.PatientId),
                new MySqlParameter("@did", app.DoctorId),
                new MySqlParameter("@date", app.AppointmentDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@time", app.AppointmentTime),
                new MySqlParameter("@notes", app.Notes));
        }

        public void UpdateStatus(int appointmentId, string status)
        {
            DbHelper.ExecuteNonQuery("UPDATE appointments SET status=@st WHERE id=@id",
                new MySqlParameter("@st", status),
                new MySqlParameter("@id", appointmentId));
        }

        // YENİ: Hasta yalnızca KENDİ ve henüz yapılmamış (Scheduled) randevusunu iptal edebilir.
        public void CancelByPatient(int appointmentId, int patientId)
        {
            int rows = DbHelper.ExecuteNonQuery(
                "UPDATE appointments SET status='Cancelled' WHERE id=@id AND patient_id=@pid AND status='Scheduled'",
                new MySqlParameter("@id", appointmentId),
                new MySqlParameter("@pid", patientId));

            if (rows == 0)
                throw new Exception("This appointment cannot be cancelled (it may already be cancelled or completed).");
        }

        public void SaveMedicalRecord(MedicalRecord rec)
        {
            string sql = @"INSERT INTO medical_records (appointment_id, diagnosis, prescription, doctor_notes)
                           VALUES (@aid, @diag, @presc, @notes)
                           ON DUPLICATE KEY UPDATE diagnosis=@diag, prescription=@presc, doctor_notes=@notes";
            DbHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@aid", rec.AppointmentId),
                new MySqlParameter("@diag", rec.Diagnosis),
                new MySqlParameter("@presc", rec.Prescription),
                new MySqlParameter("@notes", rec.DoctorNotes));

            UpdateStatus(rec.AppointmentId, "Completed");
        }
    }
}
