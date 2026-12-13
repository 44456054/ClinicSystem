-- =====================================================
--  نظام إدارة العيادة - Clinic Management System
--  إنشاء قاعدة البيانات والجداول والبيانات التجريبية
-- =====================================================

IF DB_ID('ClinicDB') IS NULL
    CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

-- حذف الجداول إن كانت موجودة (الجدول الفرعي أولاً بسبب المفتاح الأجنبي)
IF OBJECT_ID('dbo.Appointments', 'U') IS NOT NULL DROP TABLE dbo.Appointments;
IF OBJECT_ID('dbo.Patients', 'U') IS NOT NULL DROP TABLE dbo.Patients;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- =====================================================
-- جدول المستخدمين (لتسجيل الدخول)
-- =====================================================
CREATE TABLE Users (
    UserID    INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(50)  NOT NULL,
    FullName  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL CHECK (Role IN (N'مدير', N'موظف'))
);
GO

INSERT INTO Users (Username, Password, FullName, Role) VALUES
('admin',     '1234', N'مدير النظام',    N'مدير'),
('reception', '1234', N'موظف الاستقبال', N'موظف');
GO

-- =====================================================
-- الجدول الأول: المرضى (Patients)
-- =====================================================
CREATE TABLE Patients (
    PatientID   INT IDENTITY(1,1) PRIMARY KEY,            -- المفتاح الأساسي PK
    FullName    NVARCHAR(100) NOT NULL,
    Phone       NVARCHAR(10)  NOT NULL UNIQUE,
    Gender      NVARCHAR(10)  NOT NULL CHECK (Gender IN (N'ذكر', N'أنثى')),
    BirthDate   DATE          NOT NULL
);
GO

-- =====================================================
-- الجدول الثاني: المواعيد (Appointments)
-- =====================================================
CREATE TABLE Appointments (
    AppointmentID   INT IDENTITY(1,1) PRIMARY KEY,        -- المفتاح الأساسي PK
    PatientID       INT NOT NULL,                         -- المفتاح الأجنبي FK
    AppointmentDate DATETIME      NOT NULL,
    Department      NVARCHAR(50)  NOT NULL,
    Fee             DECIMAL(10,2) NOT NULL CHECK (Fee >= 0),
    Status          NVARCHAR(20)  NOT NULL DEFAULT N'محجوز'
                    CHECK (Status IN (N'محجوز', N'مكتمل', N'ملغي')),
    CONSTRAINT FK_Appointments_Patients
        FOREIGN KEY (PatientID) REFERENCES Patients(PatientID)
);
GO

-- =====================================================
-- بيانات تجريبية
-- =====================================================
INSERT INTO Patients (FullName, Phone, Gender, BirthDate) VALUES
(N'أحمد محمد العتيبي',   '0551234567', N'ذكر',  '1990-04-12'),
(N'سارة عبدالله الغامدي', '0562345678', N'أنثى', '1998-09-23'),
(N'خالد سعد الزهراني',    '0503456789', N'ذكر',  '1985-01-30'),
(N'نورة فهد القحطاني',    '0544567890', N'أنثى', '2012-06-15'),
(N'فيصل ناصر الحارثي',    '0595678901', N'ذكر',  '1976-11-02'),
(N'ريم سلطان الشهري',     '0536789012', N'أنثى', '2001-03-08'),
(N'عبدالرحمن علي المالكي', '0557890123', N'ذكر',  '2016-12-19'),
(N'هند ماجد الثبيتي',     '0568901234', N'أنثى', '1993-07-27');
GO

INSERT INTO Appointments (PatientID, AppointmentDate, Department, Fee, Status) VALUES
(1, '2026-11-02 09:30', N'الباطنية', 250.00, N'مكتمل'),
(2, '2026-11-03 10:00', N'الجلدية',  300.00, N'مكتمل'),
(3, '2026-11-05 11:15', N'العظام',   400.00, N'مكتمل'),
(4, '2026-11-08 08:45', N'الأطفال',  200.00, N'مكتمل'),
(5, '2026-11-10 13:00', N'الباطنية', 250.00, N'ملغي'),
(6, '2026-11-15 09:00', N'الأسنان',  350.00, N'مكتمل'),
(7, '2026-11-20 10:30', N'الأطفال',  200.00, N'مكتمل'),
(1, '2026-11-25 12:00', N'العيون',   280.00, N'مكتمل'),
(8, '2026-12-01 09:45', N'الجلدية',  300.00, N'ملغي'),
(2, '2026-12-15 11:00', N'الأسنان',  350.00, N'محجوز'),
(3, '2026-12-18 14:00', N'العظام',   400.00, N'محجوز'),
(6, '2026-12-20 10:15', N'الباطنية', 250.00, N'محجوز');
GO

-- استعلام للتأكد (ربط الجدولين بـ JOIN)
SELECT a.AppointmentID, p.FullName, a.AppointmentDate, a.Department, a.Fee, a.Status
FROM Appointments a
INNER JOIN Patients p ON a.PatientID = p.PatientID
ORDER BY a.AppointmentDate;
