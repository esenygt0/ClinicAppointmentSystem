-- =====================================================================
-- Clinic Appointment System - demo data
--
-- Fills clinic_db with a realistic sample clinic so every screen has
-- something to show: departments, doctors, a secretary, patients,
-- appointments (past, today and upcoming) and examination records.
--
-- How to use: phpMyAdmin -> clinic_db -> SQL tab -> paste this file -> Go.
-- Safe to run more than once: it never creates duplicates and never
-- touches records you added yourself.
--
-- Appointment dates are relative to the day the script is run
-- (past visits before today, upcoming visits after today).
--
-- All people are fictional. ID numbers are fake and not valid ID numbers.
--
-- Demo accounts (password in brackets):
--   Staff tab   : admin (admin123), sekreter (sekreter123),
--                 dr.demir / dr.kaya / dr.arslan / dr.celik /
--                 dr.sahin / dr.yildiz / dr.aydin (doktor123)
--   Patient tab : ahmet.yilmaz / elif.kara / mert.ozkan (hasta123)
-- =====================================================================

SET NAMES utf8mb4;

-- ---------------------------------------------------------------------
-- 1. Departments
-- ---------------------------------------------------------------------
INSERT IGNORE INTO departments (name) VALUES
  ('Dahiliye'),
  ('Kardiyoloji'),
  ('Göz Hastalıkları'),
  ('Ortopedi'),
  ('Çocuk Sağlığı'),
  ('Nöroloji');

-- ---------------------------------------------------------------------
-- 2. Staff accounts (secretary + doctors)
--    Passwords are stored as SHA-256 hashes, exactly like the application.
-- ---------------------------------------------------------------------
INSERT IGNORE INTO users (username, password_hash, full_name, role) VALUES
  ('sekreter',  SHA2('sekreter123', 256), 'Fatma Öztürk',      'Secretary'),
  ('dr.demir',  SHA2('doktor123', 256),   'Dr. Ayşe Demir',    'Doctor'),
  ('dr.kaya',   SHA2('doktor123', 256),   'Dr. Mehmet Kaya',   'Doctor'),
  ('dr.arslan', SHA2('doktor123', 256),   'Dr. Zeynep Arslan', 'Doctor'),
  ('dr.celik',  SHA2('doktor123', 256),   'Dr. Ali Çelik',     'Doctor'),
  ('dr.sahin',  SHA2('doktor123', 256),   'Dr. Elif Şahin',    'Doctor'),
  ('dr.yildiz', SHA2('doktor123', 256),   'Dr. Can Yıldız',    'Doctor'),
  ('dr.aydin',  SHA2('doktor123', 256),   'Dr. Selin Aydın',   'Doctor');

-- ---------------------------------------------------------------------
-- 3. Doctors (link each doctor account to a department)
-- ---------------------------------------------------------------------
DROP TEMPORARY TABLE IF EXISTS tmp_doctors;
CREATE TEMPORARY TABLE tmp_doctors (
  username   varchar(50)  NOT NULL,
  department varchar(100) NOT NULL,
  phone      varchar(20)  NOT NULL
) DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

INSERT INTO tmp_doctors (username, department, phone) VALUES
  ('dr.demir',  'Dahiliye',         '0212 555 01 01'),
  ('dr.aydin',  'Dahiliye',         '0212 555 01 02'),
  ('dr.kaya',   'Kardiyoloji',      '0212 555 01 03'),
  ('dr.arslan', 'Göz Hastalıkları', '0212 555 01 04'),
  ('dr.celik',  'Ortopedi',         '0212 555 01 05'),
  ('dr.sahin',  'Çocuk Sağlığı',    '0212 555 01 06'),
  ('dr.yildiz', 'Nöroloji',         '0212 555 01 07');

INSERT INTO doctors (user_id, department_id, phone)
SELECT u.id, dep.id, t.phone
FROM tmp_doctors t
JOIN users u        ON u.username = t.username
JOIN departments dep ON dep.name   = t.department
WHERE NOT EXISTS (SELECT 1 FROM doctors d WHERE d.user_id = u.id);

DROP TEMPORARY TABLE tmp_doctors;

-- ---------------------------------------------------------------------
-- 4. Patients
--    The first three also have a patient-login account (password hasta123).
--    The others were "entered by the secretary" and have no account yet;
--    a patient can still register later with the same ID number and birth
--    date, and the account is linked to the existing record.
-- ---------------------------------------------------------------------
INSERT IGNORE INTO patients
  (national_id, username, password_hash, full_name, birth_date, gender, phone, address) VALUES
  ('10000000001', 'ahmet.yilmaz', SHA2('hasta123', 256), 'Ahmet Yılmaz',  '1985-03-14', 'Male',   '0532 100 00 01', 'Kadıköy, İstanbul'),
  ('10000000002', 'elif.kara',    SHA2('hasta123', 256), 'Elif Kara',     '1992-07-22', 'Female', '0533 100 00 02', 'Çankaya, Ankara'),
  ('10000000003', 'mert.ozkan',   SHA2('hasta123', 256), 'Mert Özkan',    '2001-11-05', 'Male',   '0535 100 00 03', 'Bornova, İzmir'),
  ('10000000004', NULL, NULL, 'Fatma Aksoy',    '1968-01-30', 'Female', '0536 100 00 04', 'Beşiktaş, İstanbul'),
  ('10000000005', NULL, NULL, 'Mustafa Doğan',  '1975-09-09', 'Male',   '0537 100 00 05', 'Konak, İzmir'),
  ('10000000006', NULL, NULL, 'Zehra Polat',    '1999-04-18', 'Female', '0538 100 00 06', 'Nilüfer, Bursa'),
  ('10000000007', NULL, NULL, 'Burak Erdem',    '1990-12-02', 'Male',   '0539 100 00 07', 'Yenimahalle, Ankara'),
  ('10000000008', NULL, NULL, 'Seda Güneş',     '1983-06-27', 'Female', '0542 100 00 08', 'Üsküdar, İstanbul'),
  ('10000000009', NULL, NULL, 'Emre Tunç',      '2015-08-11', 'Male',   '0543 100 00 09', 'Karşıyaka, İzmir'),
  ('10000000010', NULL, NULL, 'Defne Çınar',    '2018-02-25', 'Female', '0544 100 00 10', 'Maltepe, İstanbul'),
  ('10000000011', NULL, NULL, 'Hasan Bulut',    '1955-10-03', 'Male',   '0545 100 00 11', 'Seyhan, Adana'),
  ('10000000012', NULL, NULL, 'Merve Acar',     '1996-05-16', 'Female', '0546 100 00 12', 'Meram, Konya');

-- ---------------------------------------------------------------------
-- 5. Appointments and examination records
--    One helper table describes every visit; day_offset is relative to
--    today (negative = past). Past visits are Completed and get a record.
-- ---------------------------------------------------------------------
DROP TEMPORARY TABLE IF EXISTS tmp_visits;
CREATE TEMPORARY TABLE tmp_visits (
  national_id  char(11)     NOT NULL,
  doctor_user  varchar(50)  NOT NULL,
  day_offset   int          NOT NULL,
  slot         time         NOT NULL,
  status       varchar(20)  NOT NULL,
  notes        varchar(255) NULL,
  diagnosis    varchar(255) NULL,
  prescription text         NULL
) DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

INSERT INTO tmp_visits
  (national_id, doctor_user, day_offset, slot, status, notes, diagnosis, prescription) VALUES
-- Completed visits (with examination record)
('10000000001','dr.demir',  -30,'09:30','Completed','Öksürük ve ateş şikayeti','Üst solunum yolu enfeksiyonu','Parasetamol 500 mg gerektiğinde, bol sıvı, 5 gün istirahat'),
('10000000001','dr.kaya',   -12,'10:00','Completed','Baş ağrısı ve çarpıntı şikayeti','Esansiyel hipertansiyon','Ramipril 5 mg günde 1 kez, tuz kısıtlaması, 1 ay sonra kontrol'),
('10000000002','dr.yildiz', -20,'14:00','Completed','Sık tekrarlayan baş ağrısı','Gerilim tipi baş ağrısı','İbuprofen 400 mg gerektiğinde, düzenli uyku, ekran molaları'),
('10000000002','dr.arslan',  -9,'11:00','Completed','Gözlerde yanma ve kuruluk','Kuru göz sendromu','Suni gözyaşı damlası günde 4 kez'),
('10000000003','dr.celik',   -7,'15:30','Completed','Futbol sırasında ayak bileği burkulması','Ayak bileği burkulması (Evre 1)','Soğuk uygulama, elastik bandaj, 10 gün spor yapmama'),
('10000000004','dr.demir',  -15,'09:00','Completed','Sık susama ve idrara çıkma','Tip 2 diabetes mellitus','Metformin 1000 mg günde 2 kez, 3 ay sonra HbA1c kontrolü'),
('10000000005','dr.kaya',    -5,'13:30','Completed','Efor sırasında göğüs ağrısı','Stabil anjina şüphesi','Aspirin 100 mg günde 1 kez, efor testi planlandı'),
('10000000006','dr.aydin',   -3,'10:30','Completed','Halsizlik ve çabuk yorulma','Demir eksikliği anemisi','Demir sülfat 80 mg günde 1 kez, 3 ay sonra kan sayımı'),
('10000000007','dr.celik',  -18,'11:00','Completed','Bel ağrısı ve bacağa yayılan ağrı','Bel fıtığı şüphesi (L4-L5)','MR istendi, fizik tedavi, kas gevşetici'),
('10000000008','dr.arslan', -14,'16:00','Completed','Uzağı görmekte zorluk','Miyopi (-1.75)','Gözlük reçetesi verildi, yıllık kontrol'),
('10000000009','dr.sahin',  -10,'09:30','Completed','Kulak ağrısı ve ateş','Akut otitis media','Amoksisilin süspansiyon 7 gün, 10 gün sonra kontrol'),
('10000000010','dr.sahin',   -4,'11:30','Completed','Rutin büyüme kontrolü','Sağlıklı çocuk izlemi','D vitamini 400 IU günlük, 6 ay sonra kontrol'),
('10000000011','dr.yildiz', -22,'10:00','Completed','Zonklayıcı baş ağrısı ve ışık hassasiyeti','Migren','Sumatriptan 50 mg atak sırasında, ağrı günlüğü tutulması'),
('10000000012','dr.demir',   -6,'14:30','Completed','Mide yanması ve bulantı','Gastrit','Pantoprazol 40 mg sabah aç karnına, baharatlı gıdalardan kaçınma'),
-- Cancelled visits
('10000000003','dr.kaya',    -2,'09:00','Cancelled','Hasta iptal etti',NULL,NULL),
('10000000007','dr.yildiz',   2,'10:30','Cancelled','Hasta iptal etti',NULL,NULL),
-- Upcoming visits (Scheduled)
('10000000003','dr.celik',    1,'09:30','Scheduled','Ayak bileği kontrolü',NULL,NULL),
('10000000004','dr.demir',    1,'09:00','Scheduled','Şeker takibi',NULL,NULL),
('10000000011','dr.demir',    1,'10:00','Scheduled','Genel kontrol',NULL,NULL),
('10000000012','dr.demir',    1,'10:30','Scheduled','Mide şikayeti kontrolü',NULL,NULL),
('10000000008','dr.demir',    1,'11:00','Scheduled','Yorgunluk şikayeti',NULL,NULL),
('10000000005','dr.kaya',     1,'13:30','Scheduled','Efor testi sonucu',NULL,NULL),
('10000000001','dr.aydin',    3,'11:00','Scheduled','Yıllık kan tahlili sonuçları',NULL,NULL),
('10000000006','dr.aydin',    2,'09:30','Scheduled','Kan sayımı kontrolü',NULL,NULL),
('10000000002','dr.yildiz',   5,'14:00','Scheduled','Baş ağrısı kontrolü',NULL,NULL),
('10000000011','dr.yildiz',   6,'11:00','Scheduled','Migren kontrolü',NULL,NULL),
('10000000001','dr.kaya',     7,'10:00','Scheduled','Tansiyon kontrolü',NULL,NULL),
('10000000009','dr.sahin',    4,'09:30','Scheduled','Kulak kontrolü',NULL,NULL),
('10000000010','dr.sahin',    4,'10:00','Scheduled','Aşı takibi',NULL,NULL),
('10000000008','dr.arslan',   8,'15:00','Scheduled','Gözlük kontrolü',NULL,NULL),
('10000000012','dr.arslan',   9,'09:00','Scheduled','Göz kontrolü',NULL,NULL);

-- Appointments (only for patients that have none yet, so re-running is harmless)
INSERT IGNORE INTO appointments
  (patient_id, doctor_id, appointment_date, appointment_time, status, notes)
SELECT p.id, d.id, DATE_ADD(CURDATE(), INTERVAL v.day_offset DAY), v.slot, v.status, v.notes
FROM tmp_visits v
JOIN patients p ON p.national_id = v.national_id
JOIN users u    ON u.username    = v.doctor_user
JOIN doctors d  ON d.user_id     = u.id
WHERE NOT EXISTS (SELECT 1 FROM appointments a WHERE a.patient_id = p.id);

-- Examination records for the completed demo visits
INSERT IGNORE INTO medical_records (appointment_id, diagnosis, prescription, doctor_notes)
SELECT a.id, v.diagnosis, v.prescription, CONCAT('Şikayet: ', v.notes)
FROM tmp_visits v
JOIN patients p     ON p.national_id = v.national_id
JOIN users u        ON u.username    = v.doctor_user
JOIN doctors d      ON d.user_id     = u.id
JOIN appointments a ON a.patient_id  = p.id
                   AND a.doctor_id   = d.id
                   AND a.appointment_date = DATE_ADD(CURDATE(), INTERVAL v.day_offset DAY)
                   AND a.appointment_time = v.slot
WHERE v.status = 'Completed' AND a.status = 'Completed';

DROP TEMPORARY TABLE tmp_visits;

-- ---------------------------------------------------------------------
-- 6. Quick check (shows how many rows each table has)
-- ---------------------------------------------------------------------
SELECT 'departments' AS tablo, COUNT(*) AS satir FROM departments
UNION ALL SELECT 'users',           COUNT(*) FROM users
UNION ALL SELECT 'doctors',         COUNT(*) FROM doctors
UNION ALL SELECT 'patients',        COUNT(*) FROM patients
UNION ALL SELECT 'appointments',    COUNT(*) FROM appointments
UNION ALL SELECT 'medical_records', COUNT(*) FROM medical_records;
