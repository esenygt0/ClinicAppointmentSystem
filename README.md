# Clinic Appointment and Patient Tracking System

A Windows desktop application for managing a clinic, similar in spirit to Turkey's MHRS appointment system. Patients create their own accounts and book appointments online, while doctors and staff manage patients, appointments and examinations from a separate login.

Developed as the term project for the **Visual Programming** course (C#, Windows Forms, MySQL).

## Features

**Patient login**
- Self-service registration ("Register as a patient") with ID number, personal details, username and password
- Book an appointment by choosing a department, a doctor and a date. Only the free time slots of that doctor are listed
- View your own appointments, cancel upcoming ones, and read the diagnosis and prescription after an examination
- Download the prescription of a completed appointment as a PDF ("Download Prescription (PDF)")

**Doctor / staff login (separate tab)**
- Three roles with role-based menus:

| Role | Available screens |
|---|---|
| Admin | Patients, Doctors and Departments, Appointments, Examination, Reports |
| Secretary | Patients, Doctors and Departments, Appointments, Reports |
| Doctor | Appointments, Examination (only their own patients), Reports |

- Patient records: add, update, delete and search by name or ID number
- Doctor and department management (creating a doctor also creates the login account)
- Examination screen: the doctor records a diagnosis, prescription and notes, which completes the appointment
- Reports: totals for patients, doctors and appointments, plus appointment counts per department and doctor, with CSV export

**Other**
- Double booking is prevented: a doctor cannot have two appointments at the same date and time
- Doctor accounts and patient accounts are stored separately, so a doctor can also be a patient with a different account
- Passwords are stored as SHA-256 hashes, never as plain text
- Database queries that use user input are parameterized to prevent SQL injection

## Technology

- C# on .NET 9, Windows Forms
- MySQL / MariaDB (XAMPP) with the `MySql.Data` driver
- Visual Studio 2022 or later
- Windows 10 or 11 (the prescription PDF uses the built-in "Microsoft Print to PDF" printer)

## Setup

1. Install **XAMPP** and start **Apache** and **MySQL** from the XAMPP Control Panel.
2. Open `http://localhost/phpmyadmin` and create an empty database named `clinic_db` (collation `utf8mb4_turkish_ci` or any Turkish collation).
3. Select `clinic_db`, open the **Import** tab and import `database/clinic_db.sql`.
   - If you created the database earlier with an older version of this file, import `database/migration_hasta_girisi.sql` once instead. It adds the patient login columns and is safe to run again.
4. *(Optional, recommended for demos)* Import `database/demo_data.sql` the same way. It adds 6 departments, 7 doctors, 12 patients and about 30 appointments with diagnoses and prescriptions, so every screen has data. It can be imported more than once without creating duplicates. If you imported an earlier (Turkish-text) version of the demo data, import `database/translate_demo_data_to_english.sql` once to convert it.
5. Open `ClinicApp/ClinicApp.sln` in Visual Studio and press `F5`.

The connection settings are in `ClinicApp/ClinicApp/Data/DbHelper.cs` (default XAMPP: user `root`, empty password).

## Default accounts

| Role | Login tab | Username | Password |
|---|---|---|---|
| Admin | Doctor / Staff Login | `admin` | `admin123` |

Accounts added by `database/demo_data.sql` (optional):

| Role | Login tab | Username | Password |
|---|---|---|---|
| Secretary | Doctor / Staff Login | `sekreter` | `sekreter123` |
| Doctors (Internal Medicine, Cardiology, Ophthalmology, Orthopedics, Pediatrics, Neurology) | Doctor / Staff Login | `dr.demir`, `dr.aydin`, `dr.kaya`, `dr.arslan`, `dr.celik`, `dr.sahin`, `dr.yildiz` | `doktor123` |
| Patients | Patient Login | `ahmet.yilmaz`, `elif.kara`, `mert.ozkan` | `hasta123` |

Without the demo data, doctors are created by the admin in the "Doctors & Departments" screen and patients register with the link on the login screen.

## Project structure

```
ClinicApp/ClinicApp
  Data/      Database access (DbHelper and the repository classes)
  Forms/     Screens (English user interface) (LoginForm, MainForm, PatientPanelForm, PatientRegisterForm, ...)
  Helpers/   PasswordHasher (SHA-256), Session (logged-in user), UiStyle (shared look)
  Models/    Patient, Doctor, Appointment, MedicalRecord
database/    clinic_db.sql, demo_data.sql and update scripts
```

## Database overview

`users` (staff accounts and roles), `departments`, `doctors` (linked to a user and a department), `patients` (with optional login credentials), `appointments` (patient, doctor, date, time, status: Scheduled, Completed or Cancelled) and `medical_records` (diagnosis, prescription and notes for an appointment).

## Possible improvements

- Password reset for patients and salted password hashing (for example PBKDF2 or bcrypt)
- Per-doctor working hours instead of fixed time slots
- E-mail or SMS reminders for upcoming appointments
