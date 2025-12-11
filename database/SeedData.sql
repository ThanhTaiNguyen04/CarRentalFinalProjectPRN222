-- =============================================
-- Car Rental System - Seed Data Script
-- =============================================

USE CarRentalDB;
GO

-- =============================================
-- Clear existing data (in reverse order of dependencies)
-- =============================================
PRINT 'Clearing existing data...';

DELETE FROM MaintenanceRecords;
DELETE FROM Notifications;
DELETE FROM Reviews;
DELETE FROM Payments;
DELETE FROM Bookings;
DELETE FROM DiscountCodes;
DELETE FROM CarImages;
DELETE FROM Cars;
DELETE FROM Users;
DELETE FROM CarCategories;

PRINT '✓ Existing data cleared';
GO

-- =============================================
-- 1. Seed Car Categories
-- =============================================
SET IDENTITY_INSERT CarCategories ON;

INSERT INTO CarCategories (CategoryId, CategoryName, Description) VALUES
(1, N'Sedan', N'Comfortable cars suitable for city driving and family trips'),
(2, N'SUV', N'Spacious vehicles perfect for family adventures and long trips'),
(3, N'Luxury', N'Premium vehicles with high-end features and exceptional comfort'),
(4, N'Sports', N'High-performance cars for driving enthusiasts');

SET IDENTITY_INSERT CarCategories OFF;

PRINT '✓ Inserted 4 car categories';
GO

-- =============================================
-- 2. Seed Users
-- =============================================
SET IDENTITY_INSERT Users ON;

-- Password for all users: "Password123!" (hashed with BCrypt)
INSERT INTO Users (UserId, FullName, Email, PasswordHash, PhoneNumber, Address, DateOfBirth, DriverLicenseNumber, Role, CreatedAt) VALUES
(1, N'Admin User', 'admin@carrental.com', '$2a$11$xQZJ8y9DGNKhH5.XvF9LPu7P1FKfYvXQZ3Q.MFhXzJ8YvF9LPu7P1', '0901234567', N'123 Admin Street, Hanoi', '1990-01-01', 'B1-123456', 'Admin', GETDATE()),
(2, N'Nguyễn Văn A', 'customer1@gmail.com', '$2a$11$xQZJ8y9DGNKhH5.XvF9LPu7P1FKfYvXQZ3Q.MFhXzJ8YvF9LPu7P1', '0912345678', N'456 Customer Road, Ho Chi Minh City', '1995-05-15', 'B2-789012', 'Customer', GETDATE()),
(3, N'Trần Thị B', 'customer2@gmail.com', '$2a$11$xQZJ8y9DGNKhH5.XvF9LPu7P1FKfYvXQZ3Q.MFhXzJ8YvF9LPu7P1', '0923456789', N'789 Nguyen Hue, Da Nang', '1992-08-20', 'B2-345678', 'Customer', GETDATE()),
(4, N'Lê Văn C', 'customer3@gmail.com', '$2a$11$xQZJ8y9DGNKhH5.XvF9LPu7P1FKfYvXQZ3Q.MFhXzJ8YvF9LPu7P1', '0934567890', N'321 Le Loi, Can Tho', '1998-03-10', 'B2-901234', 'Customer', GETDATE()),
(5, N'Phạm Thị D', 'customer4@gmail.com', '$2a$11$xQZJ8y9DGNKhH5.XvF9LPu7P1FKfYvXQZ3Q.MFhXzJ8YvF9LPu7P1', '0945678901', N'654 Tran Phu, Nha Trang', '1993-11-25', 'B2-567890', 'Customer', GETDATE());

SET IDENTITY_INSERT Users OFF;

PRINT '✓ Inserted 5 users (1 Admin & 4 Customers)';
PRINT '  Login: admin@carrental.com / Password123!';
PRINT '  Login: customer1@gmail.com / Password123!';
GO

-- =============================================
-- 3. Seed Cars
-- =============================================
SET IDENTITY_INSERT Cars ON;

INSERT INTO Cars (CarId, CategoryId, Brand, Model, Year, LicensePlate, Color, SeatingCapacity, TransmissionType, FuelType, Mileage, DailyRate, Status, Features, CreatedAt) VALUES
-- Sedan Category (10 cars)
(1, 1, 'Toyota', 'Camry', 2023, '30A-12345', 'White', 5, 'Automatic', 'Gasoline', 15000.00, 800000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","Cruise Control"]', GETDATE()),
(2, 1, 'Honda', 'Accord', 2023, '30A-22222', 'Blue', 5, 'Automatic', 'Gasoline', 18000.00, 850000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","Lane Assist"]', GETDATE()),
(3, 1, 'Mazda', '6', 2023, '30A-55555', 'Gray', 5, 'Automatic', 'Gasoline', 12000.00, 750000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","USB Port"]', GETDATE()),
(4, 1, 'Hyundai', 'Sonata', 2023, '30A-77777', 'Silver', 5, 'Automatic', 'Gasoline', 14000.00, 780000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","Android Auto"]', GETDATE()),
(5, 1, 'Kia', 'K5', 2024, '30A-88888', 'Red', 5, 'Automatic', 'Gasoline', 8000.00, 820000.00, 'Available', '["Air Conditioning","Bluetooth","Sunroof","Wireless Charging"]', GETDATE()),
(6, 1, 'Toyota', 'Corolla', 2023, '30A-99999', 'Black', 5, 'Automatic', 'Gasoline', 20000.00, 650000.00, 'Available', '["Air Conditioning","Bluetooth","USB Port","Backup Camera"]', GETDATE()),
(7, 1, 'Honda', 'Civic', 2024, '30A-10101', 'White', 5, 'Automatic', 'Gasoline', 10000.00, 700000.00, 'Available', '["Air Conditioning","Bluetooth","Apple CarPlay","Lane Keeping"]', GETDATE()),
(8, 1, 'Nissan', 'Altima', 2023, '30A-20202', 'Gray', 5, 'Automatic', 'Gasoline', 16000.00, 760000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","Cruise Control"]', GETDATE()),
(9, 1, 'Volkswagen', 'Jetta', 2023, '30A-30303', 'Blue', 5, 'Automatic', 'Gasoline', 13000.00, 790000.00, 'Available', '["Air Conditioning","Bluetooth","Backup Camera","Navigation"]', GETDATE()),
(10, 1, 'Subaru', 'Legacy', 2023, '30A-40404', 'Silver', 5, 'Automatic', 'Gasoline', 17000.00, 810000.00, 'Available', '["Air Conditioning","Bluetooth","AWD","EyeSight Safety"]', GETDATE()),

-- SUV Category (12 cars)
(11, 2, 'Honda', 'CR-V', 2022, '30B-67890', 'Black', 7, 'Automatic', 'Gasoline', 25000.00, 1200000.00, 'Available', '["Air Conditioning","Bluetooth","Sunroof","4WD","USB Port"]', GETDATE()),
(12, 2, 'Ford', 'Explorer', 2022, '30B-33333', 'Red', 7, 'Automatic', 'Gasoline', 30000.00, 1400000.00, 'Rented', '["Air Conditioning","Bluetooth","Sunroof","4WD","Third Row Seats"]', GETDATE()),
(13, 2, 'Toyota', 'Fortuner', 2023, '30B-50505', 'White', 7, 'Automatic', 'Diesel', 22000.00, 1300000.00, 'Available', '["Air Conditioning","Bluetooth","4WD","Leather Seats","Sunroof"]', GETDATE()),
(14, 2, 'Mazda', 'CX-5', 2024, '30B-60606', 'Blue', 5, 'Automatic', 'Gasoline', 12000.00, 1100000.00, 'Available', '["Air Conditioning","Bluetooth","Sunroof","Backup Camera","i-ACTIV AWD"]', GETDATE()),
(15, 2, 'Hyundai', 'Santa Fe', 2023, '30B-70707', 'Black', 7, 'Automatic', 'Gasoline', 18000.00, 1250000.00, 'Available', '["Air Conditioning","Bluetooth","Panoramic Sunroof","Third Row","Wireless Charging"]', GETDATE()),
(16, 2, 'Kia', 'Sorento', 2024, '30B-80808', 'Gray', 7, 'Automatic', 'Diesel', 15000.00, 1280000.00, 'Available', '["Air Conditioning","Bluetooth","Leather Seats","360 Camera","AWD"]', GETDATE()),
(17, 2, 'Nissan', 'X-Trail', 2023, '30B-90909', 'Silver', 7, 'Automatic', 'Gasoline', 20000.00, 1150000.00, 'Available', '["Air Conditioning","Bluetooth","4WD","Intelligent Mobility","USB Port"]', GETDATE()),
(18, 2, 'Mitsubishi', 'Outlander', 2023, '30B-11011', 'Red', 7, 'Automatic', 'Gasoline', 19000.00, 1180000.00, 'Available', '["Air Conditioning","Bluetooth","4WD","Third Row Seats","Backup Camera"]', GETDATE()),
(19, 2, 'Chevrolet', 'Tahoe', 2022, '30B-12012', 'Black', 8, 'Automatic', 'Gasoline', 35000.00, 1600000.00, 'Available', '["Air Conditioning","Bluetooth","4WD","Premium Sound","Navigation"]', GETDATE()),
(20, 2, 'Jeep', 'Grand Cherokee', 2023, '30B-13013', 'Green', 5, 'Automatic', 'Gasoline', 21000.00, 1450000.00, 'Available', '["Air Conditioning","Bluetooth","4WD","Off-Road Mode","Leather Seats"]', GETDATE()),
(21, 2, 'Subaru', 'Forester', 2024, '30B-14014', 'Blue', 5, 'Automatic', 'Gasoline', 11000.00, 1220000.00, 'Available', '["Air Conditioning","Bluetooth","AWD","EyeSight","X-Mode"]', GETDATE()),
(22, 2, 'Volkswagen', 'Tiguan', 2023, '30B-15015', 'White', 5, 'Automatic', 'Gasoline', 16000.00, 1190000.00, 'Available', '["Air Conditioning","Bluetooth","Panoramic Sunroof","4Motion AWD","Digital Cockpit"]', GETDATE()),

-- Luxury Category (8 cars)
(23, 3, 'Mercedes-Benz', 'E-Class', 2024, '30C-11111', 'Silver', 5, 'Automatic', 'Hybrid', 5000.00, 2500000.00, 'Available', '["Air Conditioning","Bluetooth","Leather Seats","Sunroof","Navigation System","Premium Sound"]', GETDATE()),
(24, 3, 'Audi', 'A6', 2024, '30C-66666', 'White', 5, 'Automatic', 'Hybrid', 6000.00, 2800000.00, 'Maintenance', '["Air Conditioning","Bluetooth","Leather Seats","Panoramic Sunroof","Virtual Cockpit"]', GETDATE()),
(25, 3, 'BMW', '5 Series', 2024, '30C-16016', 'Black', 5, 'Automatic', 'Hybrid', 7000.00, 2700000.00, 'Available', '["Air Conditioning","Bluetooth","Leather Seats","Heads-Up Display","Massage Seats"]', GETDATE()),
(26, 3, 'Lexus', 'ES 300h', 2024, '30C-17017', 'Pearl White', 5, 'Automatic', 'Hybrid', 4000.00, 2400000.00, 'Available', '["Air Conditioning","Bluetooth","Leather Seats","Mark Levinson Audio","Safety System"]', GETDATE()),
(27, 3, 'Mercedes-Benz', 'S-Class', 2024, '30C-18018', 'Black', 5, 'Automatic', 'Hybrid', 3000.00, 3500000.00, 'Available', '["Air Conditioning","Bluetooth","Nappa Leather","Burmester Audio","Massage Seats","MBUX"]', GETDATE()),
(28, 3, 'Audi', 'A8', 2024, '30C-19019', 'Gray', 5, 'Automatic', 'Hybrid', 4500.00, 3200000.00, 'Available', '["Air Conditioning","Bluetooth","Valcona Leather","Bang & Olufsen","Matrix LED","AI Suspension"]', GETDATE()),
(29, 3, 'BMW', '7 Series', 2024, '30C-20020', 'Blue', 5, 'Automatic', 'Hybrid', 5500.00, 3400000.00, 'Available', '["Air Conditioning","Bluetooth","Merino Leather","Bowers & Wilkins","Executive Lounge","Gesture Control"]', GETDATE()),
(30, 3, 'Lexus', 'LS 500h', 2024, '30C-21021', 'Silver', 5, 'Automatic', 'Hybrid', 3500.00, 3300000.00, 'Available', '["Air Conditioning","Bluetooth","Semi-Aniline Leather","Mark Levinson 3D","Kiriko Glass","Shiatsu Massage"]', GETDATE()),

-- Sports Category (8 cars)
(31, 4, 'BMW', 'M4', 2024, '30D-44444', 'Black', 4, 'Manual', 'Gasoline', 8000.00, 3000000.00, 'Available', '["Air Conditioning","Bluetooth","Sport Seats","Performance Mode","Navigation"]', GETDATE()),
(32, 4, 'Porsche', '911 Carrera', 2024, '30D-22022', 'Red', 4, 'Automatic', 'Gasoline', 5000.00, 4500000.00, 'Available', '["Air Conditioning","Bluetooth","Sport Chrono","PASM","Bose Audio"]', GETDATE()),
(33, 4, 'Audi', 'RS5', 2024, '30D-23023', 'Nardo Gray', 4, 'Automatic', 'Gasoline', 6000.00, 3800000.00, 'Available', '["Air Conditioning","Bluetooth","Quattro AWD","Sport Seats","Bang & Olufsen"]', GETDATE()),
(34, 4, 'Mercedes-AMG', 'C63', 2024, '30D-24024', 'Yellow', 4, 'Automatic', 'Gasoline', 7000.00, 3600000.00, 'Available', '["Air Conditioning","Bluetooth","AMG Performance Seats","Track Mode","Burmester"]', GETDATE()),
(35, 4, 'Nissan', 'GT-R', 2023, '30D-25025', 'Blue', 4, 'Automatic', 'Gasoline', 9000.00, 4200000.00, 'Available', '["Air Conditioning","Bluetooth","Launch Control","Brembo Brakes","Recaro Seats"]', GETDATE()),
(36, 4, 'Chevrolet', 'Corvette', 2024, '30D-26026', 'Red', 2, 'Automatic', 'Gasoline', 4000.00, 4000000.00, 'Available', '["Air Conditioning","Bluetooth","Performance Exhaust","Magnetic Ride","Head-Up Display"]', GETDATE()),
(37, 4, 'Ford', 'Mustang GT', 2024, '30D-27027', 'Orange', 4, 'Manual', 'Gasoline', 10000.00, 2800000.00, 'Available', '["Air Conditioning","Bluetooth","Performance Pack","Active Exhaust","Recaro Seats"]', GETDATE()),
(38, 4, 'Toyota', 'GR Supra', 2024, '30D-28028', 'White', 2, 'Automatic', 'Gasoline', 6500.00, 3500000.00, 'Available', '["Air Conditioning","Bluetooth","Sport Mode","Adaptive Suspension","JBL Audio"]', GETDATE());

SET IDENTITY_INSERT Cars OFF;

PRINT '✓ Inserted 38 cars (10 Sedan, 12 SUV, 8 Luxury, 8 Sports)';
GO

-- =============================================
-- 4. Seed Car Images
-- =============================================
SET IDENTITY_INSERT CarImages ON;

INSERT INTO CarImages (ImageId, CarId, ImageUrl, IsPrimary, DisplayOrder, UploadedAt) VALUES
-- Sedan Category Images (10 cars, 3 images each = 30 images)
(1, 1, '/images/cars/toyota-camry-1.jpg', 1, 1, GETDATE()),
(2, 1, '/images/cars/toyota-camry-2.jpg', 0, 2, GETDATE()),
(3, 1, '/images/cars/toyota-camry-3.jpg', 0, 3, GETDATE()),

(4, 2, '/images/cars/honda-accord-1.jpg', 1, 1, GETDATE()),
(5, 2, '/images/cars/honda-accord-2.jpg', 0, 2, GETDATE()),
(6, 2, '/images/cars/honda-accord-3.jpg', 0, 3, GETDATE()),

(7, 3, '/images/cars/mazda6-1.jpg', 1, 1, GETDATE()),
(8, 3, '/images/cars/mazda6-2.jpg', 0, 2, GETDATE()),
(9, 3, '/images/cars/mazda6-3.jpg', 0, 3, GETDATE()),

(10, 4, '/images/cars/hyundai-sonata-1.jpg', 1, 1, GETDATE()),
(11, 4, '/images/cars/hyundai-sonata-2.jpg', 0, 2, GETDATE()),
(12, 4, '/images/cars/hyundai-sonata-3.jpg', 0, 3, GETDATE()),

(13, 5, '/images/cars/kia-k5-1.jpg', 1, 1, GETDATE()),
(14, 5, '/images/cars/kia-k5-2.jpg', 0, 2, GETDATE()),
(15, 5, '/images/cars/kia-k5-3.jpg', 0, 3, GETDATE()),

(16, 6, '/images/cars/toyota-corolla-1.jpg', 1, 1, GETDATE()),
(17, 6, '/images/cars/toyota-corolla-2.jpg', 0, 2, GETDATE()),
(18, 6, '/images/cars/toyota-corolla-3.jpg', 0, 3, GETDATE()),

(19, 7, '/images/cars/honda-civic-1.jpg', 1, 1, GETDATE()),
(20, 7, '/images/cars/honda-civic-2.jpg', 0, 2, GETDATE()),
(21, 7, '/images/cars/honda-civic-3.jpg', 0, 3, GETDATE()),

(22, 8, '/images/cars/nissan-altima-1.jpg', 1, 1, GETDATE()),
(23, 8, '/images/cars/nissan-altima-2.jpg', 0, 2, GETDATE()),
(24, 8, '/images/cars/nissan-altima-3.jpg', 0, 3, GETDATE()),

(25, 9, '/images/cars/volkswagen-jetta-1.jpg', 1, 1, GETDATE()),
(26, 9, '/images/cars/volkswagen-jetta-2.jpg', 0, 2, GETDATE()),
(27, 9, '/images/cars/volkswagen-jetta-3.jpg', 0, 3, GETDATE()),

(28, 10, '/images/cars/subaru-legacy-1.jpg', 1, 1, GETDATE()),
(29, 10, '/images/cars/subaru-legacy-2.jpg', 0, 2, GETDATE()),
(30, 10, '/images/cars/subaru-legacy-3.jpg', 0, 3, GETDATE()),

-- SUV Category Images (12 cars, 3-4 images each = 40 images)
(31, 11, '/images/cars/honda-crv-1.jpg', 1, 1, GETDATE()),
(32, 11, '/images/cars/honda-crv-2.jpg', 0, 2, GETDATE()),
(33, 11, '/images/cars/honda-crv-3.jpg', 0, 3, GETDATE()),

(34, 12, '/images/cars/ford-explorer-1.jpg', 1, 1, GETDATE()),
(35, 12, '/images/cars/ford-explorer-2.jpg', 0, 2, GETDATE()),
(36, 12, '/images/cars/ford-explorer-3.jpg', 0, 3, GETDATE()),
(37, 12, '/images/cars/ford-explorer-4.jpg', 0, 4, GETDATE()),

(38, 13, '/images/cars/toyota-fortuner-1.jpg', 1, 1, GETDATE()),
(39, 13, '/images/cars/toyota-fortuner-2.jpg', 0, 2, GETDATE()),
(40, 13, '/images/cars/toyota-fortuner-3.jpg', 0, 3, GETDATE()),

(41, 14, '/images/cars/mazda-cx5-1.jpg', 1, 1, GETDATE()),
(42, 14, '/images/cars/mazda-cx5-2.jpg', 0, 2, GETDATE()),
(43, 14, '/images/cars/mazda-cx5-3.jpg', 0, 3, GETDATE()),

(44, 15, '/images/cars/hyundai-santafe-1.jpg', 1, 1, GETDATE()),
(45, 15, '/images/cars/hyundai-santafe-2.jpg', 0, 2, GETDATE()),
(46, 15, '/images/cars/hyundai-santafe-3.jpg', 0, 3, GETDATE()),
(47, 15, '/images/cars/hyundai-santafe-4.jpg', 0, 4, GETDATE()),

(48, 16, '/images/cars/kia-sorento-1.jpg', 1, 1, GETDATE()),
(49, 16, '/images/cars/kia-sorento-2.jpg', 0, 2, GETDATE()),
(50, 16, '/images/cars/kia-sorento-3.jpg', 0, 3, GETDATE()),

(51, 17, '/images/cars/nissan-xtrail-1.jpg', 1, 1, GETDATE()),
(52, 17, '/images/cars/nissan-xtrail-2.jpg', 0, 2, GETDATE()),
(53, 17, '/images/cars/nissan-xtrail-3.jpg', 0, 3, GETDATE()),

(54, 18, '/images/cars/mitsubishi-outlander-1.jpg', 1, 1, GETDATE()),
(55, 18, '/images/cars/mitsubishi-outlander-2.jpg', 0, 2, GETDATE()),
(56, 18, '/images/cars/mitsubishi-outlander-3.jpg', 0, 3, GETDATE()),

(57, 19, '/images/cars/chevrolet-tahoe-1.jpg', 1, 1, GETDATE()),
(58, 19, '/images/cars/chevrolet-tahoe-2.jpg', 0, 2, GETDATE()),
(59, 19, '/images/cars/chevrolet-tahoe-3.jpg', 0, 3, GETDATE()),
(60, 19, '/images/cars/chevrolet-tahoe-4.jpg', 0, 4, GETDATE()),

(61, 20, '/images/cars/jeep-grand-cherokee-1.jpg', 1, 1, GETDATE()),
(62, 20, '/images/cars/jeep-grand-cherokee-2.jpg', 0, 2, GETDATE()),
(63, 20, '/images/cars/jeep-grand-cherokee-3.jpg', 0, 3, GETDATE()),

(64, 21, '/images/cars/subaru-forester-1.jpg', 1, 1, GETDATE()),
(65, 21, '/images/cars/subaru-forester-2.jpg', 0, 2, GETDATE()),
(66, 21, '/images/cars/subaru-forester-3.jpg', 0, 3, GETDATE()),

(67, 22, '/images/cars/volkswagen-tiguan-1.jpg', 1, 1, GETDATE()),
(68, 22, '/images/cars/volkswagen-tiguan-2.jpg', 0, 2, GETDATE()),
(69, 22, '/images/cars/volkswagen-tiguan-3.jpg', 0, 3, GETDATE()),
(70, 22, '/images/cars/volkswagen-tiguan-4.jpg', 0, 4, GETDATE()),

-- Luxury Category Images (8 cars, 4 images each = 32 images)
(71, 23, '/images/cars/mercedes-eclass-1.jpg', 1, 1, GETDATE()),
(72, 23, '/images/cars/mercedes-eclass-2.jpg', 0, 2, GETDATE()),
(73, 23, '/images/cars/mercedes-eclass-3.jpg', 0, 3, GETDATE()),
(74, 23, '/images/cars/mercedes-eclass-4.jpg', 0, 4, GETDATE()),

(75, 24, '/images/cars/audi-a6-1.jpg', 1, 1, GETDATE()),
(76, 24, '/images/cars/audi-a6-2.jpg', 0, 2, GETDATE()),
(77, 24, '/images/cars/audi-a6-3.jpg', 0, 3, GETDATE()),
(78, 24, '/images/cars/audi-a6-4.jpg', 0, 4, GETDATE()),

(79, 25, '/images/cars/bmw-5series-1.jpg', 1, 1, GETDATE()),
(80, 25, '/images/cars/bmw-5series-2.jpg', 0, 2, GETDATE()),
(81, 25, '/images/cars/bmw-5series-3.jpg', 0, 3, GETDATE()),
(82, 25, '/images/cars/bmw-5series-4.jpg', 0, 4, GETDATE()),

(83, 26, '/images/cars/lexus-es300h-1.jpg', 1, 1, GETDATE()),
(84, 26, '/images/cars/lexus-es300h-2.jpg', 0, 2, GETDATE()),
(85, 26, '/images/cars/lexus-es300h-3.jpg', 0, 3, GETDATE()),
(86, 26, '/images/cars/lexus-es300h-4.jpg', 0, 4, GETDATE()),

(87, 27, '/images/cars/mercedes-sclass-1.jpg', 1, 1, GETDATE()),
(88, 27, '/images/cars/mercedes-sclass-2.jpg', 0, 2, GETDATE()),
(89, 27, '/images/cars/mercedes-sclass-3.jpg', 0, 3, GETDATE()),
(90, 27, '/images/cars/mercedes-sclass-4.jpg', 0, 4, GETDATE()),

(91, 28, '/images/cars/audi-a8-1.jpg', 1, 1, GETDATE()),
(92, 28, '/images/cars/audi-a8-2.jpg', 0, 2, GETDATE()),
(93, 28, '/images/cars/audi-a8-3.jpg', 0, 3, GETDATE()),
(94, 28, '/images/cars/audi-a8-4.jpg', 0, 4, GETDATE()),

(95, 29, '/images/cars/bmw-7series-1.jpg', 1, 1, GETDATE()),
(96, 29, '/images/cars/bmw-7series-2.jpg', 0, 2, GETDATE()),
(97, 29, '/images/cars/bmw-7series-3.jpg', 0, 3, GETDATE()),
(98, 29, '/images/cars/bmw-7series-4.jpg', 0, 4, GETDATE()),

(99, 30, '/images/cars/lexus-ls500h-1.jpg', 1, 1, GETDATE()),
(100, 30, '/images/cars/lexus-ls500h-2.jpg', 0, 2, GETDATE()),
(101, 30, '/images/cars/lexus-ls500h-3.jpg', 0, 3, GETDATE()),
(102, 30, '/images/cars/lexus-ls500h-4.jpg', 0, 4, GETDATE()),

-- Sports Category Images (8 cars, 4 images each = 32 images)
(103, 31, '/images/cars/bmw-m4-1.jpg', 1, 1, GETDATE()),
(104, 31, '/images/cars/bmw-m4-2.jpg', 0, 2, GETDATE()),
(105, 31, '/images/cars/bmw-m4-3.jpg', 0, 3, GETDATE()),
(106, 31, '/images/cars/bmw-m4-4.jpg', 0, 4, GETDATE()),

(107, 32, '/images/cars/porsche-911-1.jpg', 1, 1, GETDATE()),
(108, 32, '/images/cars/porsche-911-2.jpg', 0, 2, GETDATE()),
(109, 32, '/images/cars/porsche-911-3.jpg', 0, 3, GETDATE()),
(110, 32, '/images/cars/porsche-911-4.jpg', 0, 4, GETDATE()),

(111, 33, '/images/cars/audi-rs5-1.jpg', 1, 1, GETDATE()),
(112, 33, '/images/cars/audi-rs5-2.jpg', 0, 2, GETDATE()),
(113, 33, '/images/cars/audi-rs5-3.jpg', 0, 3, GETDATE()),
(114, 33, '/images/cars/audi-rs5-4.jpg', 0, 4, GETDATE()),

(115, 34, '/images/cars/mercedes-amg-c63-1.jpg', 1, 1, GETDATE()),
(116, 34, '/images/cars/mercedes-amg-c63-2.jpg', 0, 2, GETDATE()),
(117, 34, '/images/cars/mercedes-amg-c63-3.jpg', 0, 3, GETDATE()),
(118, 34, '/images/cars/mercedes-amg-c63-4.jpg', 0, 4, GETDATE()),

(119, 35, '/images/cars/nissan-gtr-1.jpg', 1, 1, GETDATE()),
(120, 35, '/images/cars/nissan-gtr-2.jpg', 0, 2, GETDATE()),
(121, 35, '/images/cars/nissan-gtr-3.jpg', 0, 3, GETDATE()),
(122, 35, '/images/cars/nissan-gtr-4.jpg', 0, 4, GETDATE()),

(123, 36, '/images/cars/chevrolet-corvette-1.jpg', 1, 1, GETDATE()),
(124, 36, '/images/cars/chevrolet-corvette-2.jpg', 0, 2, GETDATE()),
(125, 36, '/images/cars/chevrolet-corvette-3.jpg', 0, 3, GETDATE()),
(126, 36, '/images/cars/chevrolet-corvette-4.jpg', 0, 4, GETDATE()),

(127, 37, '/images/cars/ford-mustang-1.jpg', 1, 1, GETDATE()),
(128, 37, '/images/cars/ford-mustang-2.jpg', 0, 2, GETDATE()),
(129, 37, '/images/cars/ford-mustang-3.jpg', 0, 3, GETDATE()),
(130, 37, '/images/cars/ford-mustang-4.jpg', 0, 4, GETDATE()),

(131, 38, '/images/cars/toyota-supra-1.jpg', 1, 1, GETDATE()),
(132, 38, '/images/cars/toyota-supra-2.jpg', 0, 2, GETDATE()),
(133, 38, '/images/cars/toyota-supra-3.jpg', 0, 3, GETDATE()),
(134, 38, '/images/cars/toyota-supra-4.jpg', 0, 4, GETDATE());

SET IDENTITY_INSERT CarImages OFF;

PRINT '✓ Inserted 134 car images (30 Sedan + 40 SUV + 32 Luxury + 32 Sports)';
GO

-- =============================================
-- 5. Seed Discount Codes
-- =============================================
SET IDENTITY_INSERT DiscountCodes ON;

INSERT INTO DiscountCodes (DiscountCodeId, Code, Description, DiscountType, DiscountValue, MinimumRentalAmount, MaximumDiscountAmount, ValidFrom, ValidTo, UsageLimit, UsedCount, IsActive, CreatedAt) VALUES
(1, 'WELCOME10', N'10% discount for new customers', 'Percentage', 10.00, 500000.00, 200000.00, '2024-01-01', '2025-12-31', 100, 5, 1, GETDATE()),
(2, 'SUMMER2024', N'Summer special - 150,000 VND off', 'Fixed', 150000.00, 1000000.00, NULL, '2024-06-01', '2024-09-30', 50, 12, 1, GETDATE()),
(3, 'WEEKEND20', N'Weekend special - 20% off', 'Percentage', 20.00, 800000.00, 300000.00, '2024-01-01', '2025-12-31', 200, 8, 1, GETDATE()),
(4, 'LUXURY50', N'Luxury car discount - 500,000 VND off', 'Fixed', 500000.00, 2000000.00, NULL, '2024-01-01', '2025-12-31', 30, 3, 1, GETDATE()),
(5, 'MONTHLY15', N'Monthly rental discount - 15% off', 'Percentage', 15.00, 5000000.00, 1000000.00, '2024-01-01', '2025-12-31', 50, 2, 1, GETDATE());

SET IDENTITY_INSERT DiscountCodes OFF;

PRINT '✓ Inserted 5 discount codes';
GO

-- =============================================
-- 6. Seed Bookings
-- =============================================
SET IDENTITY_INSERT Bookings ON;

INSERT INTO Bookings (BookingId, UserId, CarId, DiscountCodeId, BookingCode, PickupDate, ReturnDate, PickupLocation, ReturnLocation, TotalCost, Status, SpecialRequests, CreatedAt) VALUES
(1, 2, 1, 1, 'BK20241201001', '2024-12-10 09:00:00', '2024-12-13 18:00:00', N'Tan Son Nhat Airport', N'Tan Son Nhat Airport', 2160000.00, 'Confirmed', N'Need baby seat', '2024-12-01 10:30:00'),
(2, 3, 2, NULL, 'BK20241202001', '2024-12-15 10:00:00', '2024-12-20 10:00:00', N'Da Nang Airport', N'Da Nang Airport', 6000000.00, 'Pending', NULL, '2024-12-02 14:20:00'),
(3, 2, 3, 4, 'BK20241203001', '2024-12-08 08:00:00', '2024-12-11 20:00:00', N'Hanoi Hotel', N'Hanoi Hotel', 7000000.00, 'Completed', N'VIP customer', '2024-11-28 09:15:00'),
(4, 4, 5, 2, 'BK20241204001', '2024-12-05 07:00:00', '2024-12-09 19:00:00', N'Nha Trang Center', N'Nha Trang Airport', 5450000.00, 'Completed', NULL, '2024-11-25 16:45:00'),
(5, 5, 7, NULL, 'BK20241205001', '2024-12-20 09:00:00', '2024-12-23 18:00:00', N'Can Tho Airport', N'Can Tho Airport', 2250000.00, 'Pending', N'Pickup at terminal 2', '2024-12-05 11:00:00'),
(6, 3, 6, NULL, 'BK20241206001', '2024-12-12 10:00:00', '2024-12-14 10:00:00', N'HCMC District 1', N'HCMC District 1', 6000000.00, 'Confirmed', N'Special occasion rental', '2024-12-03 08:30:00');

SET IDENTITY_INSERT Bookings OFF;

PRINT '✓ Inserted 6 bookings';
GO

-- =============================================
-- 7. Seed Payments
-- =============================================
SET IDENTITY_INSERT Payments ON;

INSERT INTO Payments (PaymentId, BookingId, Amount, PaymentMethod, PaymentStatus, TransactionId, PaymentDate, Notes) VALUES
(1, 1, 2160000.00, 'Credit Card', 'Completed', 'TXN20241201001', '2024-12-01 10:35:00', N'Visa ending in 4532'),
(2, 3, 7000000.00, 'Bank Transfer', 'Completed', 'TXN20241128001', '2024-11-28 15:20:00', N'VCB transfer'),
(3, 4, 5450000.00, 'Credit Card', 'Completed', 'TXN20241125001', '2024-11-25 16:50:00', N'MasterCard ending in 7890'),
(4, 2, 6000000.00, 'Cash', 'Pending', NULL, '2024-12-02 14:25:00', N'Pay on pickup'),
(5, 6, 6000000.00, 'Bank Transfer', 'Completed', 'TXN20241203001', '2024-12-03 09:15:00', N'Techcombank transfer');

SET IDENTITY_INSERT Payments OFF;

PRINT '✓ Inserted 5 payments';
GO

-- =============================================
-- 8. Seed Reviews
-- =============================================
SET IDENTITY_INSERT Reviews ON;

INSERT INTO Reviews (ReviewId, BookingId, UserId, CarId, Rating, Comment, CreatedAt) VALUES
(1, 3, 2, 3, 5, N'Excellent luxury car! Very comfortable and well-maintained. The service was outstanding.', '2024-12-12 10:00:00'),
(2, 4, 4, 5, 4, N'Great family SUV with plenty of space. Minor issue with GPS but overall good experience.', '2024-12-10 14:30:00'),
(3, 3, 2, 3, 5, N'Perfect for business trips. Highly recommended!', '2024-12-11 21:00:00'),
(4, 1, 2, 1, 4, N'Good sedan, clean and reliable. Baby seat was provided as requested.', '2024-12-13 19:00:00');

SET IDENTITY_INSERT Reviews OFF;

PRINT '✓ Inserted 4 reviews';
GO

-- =============================================
-- 9. Seed Notifications
-- =============================================
SET IDENTITY_INSERT Notifications ON;

INSERT INTO Notifications (NotificationId, UserId, Title, Message, NotificationType, IsRead, CreatedAt) VALUES
(1, 2, N'Booking Confirmed', N'Your booking BK20241201001 has been confirmed. Toyota Camry will be ready on Dec 10.', 'Booking', 1, '2024-12-01 10:35:00'),
(2, 2, N'Payment Successful', N'Payment of 2,160,000 VND received for booking BK20241201001.', 'Payment', 1, '2024-12-01 10:36:00'),
(3, 3, N'Booking Received', N'We received your booking BK20241202001. Waiting for payment confirmation.', 'Booking', 0, '2024-12-02 14:20:00'),
(4, 2, N'Booking Completed', N'Thank you for using our service! Please rate your experience.', 'Booking', 1, '2024-12-11 20:30:00'),
(5, 4, N'Booking Completed', N'Your rental period has ended. Hope you enjoyed the Ford Explorer!', 'Booking', 1, '2024-12-09 19:30:00'),
(6, 5, N'Special Offer', N'Weekend discount available! Use code WEEKEND20 for 20% off.', 'Promotion', 0, '2024-12-05 08:00:00'),
(7, 3, N'Payment Confirmed', N'Payment received for booking BK20241206001. Your BMW M4 is ready!', 'Payment', 1, '2024-12-03 09:20:00');

SET IDENTITY_INSERT Notifications OFF;

PRINT '✓ Inserted 7 notifications';
GO

-- =============================================
-- 10. Seed Maintenance Records
-- =============================================
SET IDENTITY_INSERT MaintenanceRecords ON;

INSERT INTO MaintenanceRecords (MaintenanceId, CarId, MaintenanceType, Description, MaintenanceDate, Cost, NextMaintenanceDate, PerformedBy, CreatedAt) VALUES
(1, 1, N'Oil Change', N'Regular oil change and filter replacement', '2024-11-15 10:00:00', 800000.00, '2025-02-15 10:00:00', N'AutoService Center', '2024-11-15 10:30:00'),
(2, 2, N'Tire Replacement', N'Replaced all 4 tires with new Michelin', '2024-10-20 14:00:00', 12000000.00, '2026-10-20 14:00:00', N'Tire Pro Shop', '2024-10-20 15:00:00'),
(3, 3, N'Annual Service', N'Complete annual service including brake check, fluid top-up', '2024-09-10 09:00:00', 15000000.00, '2025-09-10 09:00:00', N'Mercedes Service Center', '2024-09-10 16:00:00'),
(4, 8, N'Transmission Service', N'Transmission fluid change and inspection', '2024-12-05 08:00:00', 8000000.00, '2025-12-05 08:00:00', N'Audi Service Center', '2024-12-05 12:00:00'),
(5, 5, N'Brake Pad Replacement', N'Front and rear brake pads replaced', '2024-11-01 11:00:00', 6000000.00, '2025-11-01 11:00:00', N'Ford Service Center', '2024-11-01 14:00:00');

SET IDENTITY_INSERT MaintenanceRecords OFF;

PRINT '✓ Inserted 5 maintenance records';
GO

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '========================================';
PRINT 'Seed Data Completed Successfully!';
PRINT '========================================';
PRINT 'Categories: 4 (Sedan, SUV, Luxury, Sports)';
PRINT 'Users: 5 (1 Admin, 4 Customers)';
PRINT 'Cars: 38 (10 Sedan, 12 SUV, 8 Luxury, 8 Sports)';
PRINT 'Car Images: 134';
PRINT 'Discount Codes: 5';
PRINT 'Bookings: 6';
PRINT 'Payments: 5';
PRINT 'Reviews: 4';
PRINT 'Notifications: 7';
PRINT 'Maintenance Records: 5';
PRINT '';
PRINT 'Default Login Credentials:';
PRINT '  Admin: admin@carrental.com / Password123!';
PRINT '  Customer: customer1@gmail.com / Password123!';
PRINT '========================================';
GO
