-- Adds fresh "Scheduled" appointments for tomorrow and the day after, so the
-- examination screen always has patients waiting during a demo.
-- Safe to run repeatedly: a slot that is already taken is skipped.
-- phpMyAdmin -> clinic_db -> Import (or SQL tab).
USE clinic_db;

INSERT IGNORE INTO appointments (patient_id, doctor_id, appointment_date, appointment_time, status, notes)
SELECT p.id, d.id, DATE_ADD(CURDATE(), INTERVAL v.day_offset DAY), v.slot, 'Scheduled', v.notes
FROM (
  SELECT '10000000001' AS nid, 'dr.kaya'  AS doc, 1 AS day_offset, '14:00' AS slot, 'Blood pressure follow-up' AS notes UNION ALL
  SELECT '10000000002', 'dr.kaya',  1, '14:30', 'Chest discomfort' UNION ALL
  SELECT '10000000003', 'dr.kaya',  1, '15:00', 'Palpitations' UNION ALL
  SELECT '10000000004', 'dr.kaya',  2, '14:00', 'Routine heart check' UNION ALL
  SELECT '10000000005', 'dr.demir', 1, '14:00', 'Persistent cough' UNION ALL
  SELECT '10000000006', 'dr.demir', 1, '14:30', 'Fatigue and dizziness' UNION ALL
  SELECT '10000000007', 'dr.demir', 1, '15:00', 'Stomach pain' UNION ALL
  SELECT '10000000008', 'dr.demir', 2, '14:00', 'Annual check-up' UNION ALL
  SELECT '10000000009', 'dr.yildiz', 1, '14:00', 'Frequent headaches' UNION ALL
  SELECT '10000000010', 'dr.sahin', 1, '14:00', 'Fever in child'
) v
JOIN patients p ON p.national_id = v.nid
JOIN users u    ON u.username   = v.doc
JOIN doctors d  ON d.user_id    = u.id;

SELECT COUNT(*) AS scheduled_appointments FROM appointments WHERE status='Scheduled';
