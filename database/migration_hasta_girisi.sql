-- HASTA GİRİŞİ İÇİN GÜNCELLEME
-- Veritabanını (clinic_db) daha önce kurduysanız bu dosyayı bir kez çalıştırın.
-- phpMyAdmin > clinic_db > İçe Aktar (Import) ile yükleyebilirsiniz.
-- Dosyayı tekrar çalıştırmak zarar vermez.
-- (clinic_db.sql dosyasını sıfırdan içe aktaranlar bunu çalıştırmak zorunda değil.)

ALTER TABLE `patients`
  ADD COLUMN IF NOT EXISTS `username` varchar(50) DEFAULT NULL AFTER `national_id`;

ALTER TABLE `patients`
  ADD COLUMN IF NOT EXISTS `password_hash` varchar(64) DEFAULT NULL AFTER `username`;

ALTER TABLE `patients`
  ADD UNIQUE INDEX IF NOT EXISTS `username` (`username`);
