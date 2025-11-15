-- ===========================================
-- UserLevels
-- ===========================================
INSERT INTO UserLevels (Name, DiscountPercent, RequiredOrdersCount, CreatedAt)
VALUES 
('Bronze', 5.00, 0, GETUTCDATE()),
('Silver', 10.00, 10, GETUTCDATE()),
('Gold', 15.00, 25, GETUTCDATE()),
('Platinum', 20.00, 50, GETUTCDATE());

-- ===========================================
-- Users
-- ===========================================
INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, UserLevelId, Phone, IsActive, CreatedAt, RefreshToken)
VALUES
('admin@cargot.com', 'HASHED_PASSWORD', 'Admin', 'User', 1, NULL, '+70000000001', 1, GETUTCDATE(), 'asd'),
('manager@cargot.com', 'HASHED_PASSWORD', 'Manager', 'User', 2, NULL, '+70000000002', 1, GETUTCDATE(), 'asd'),
('driver1@cargot.com', 'HASHED_PASSWORD', 'John', 'Doe', 3, NULL, '+70000000003', 1, GETUTCDATE(), 'asd'),
('driver2@cargot.com', 'HASHED_PASSWORD', 'Jane', 'Smith', 3, NULL, '+70000000004', 1, GETUTCDATE(), 'asd');

-- ===========================================
-- DiscountPrograms
-- ===========================================
INSERT INTO DiscountPrograms (Name, [Percent], FixedAmount, MinOrdersCount, IsActive, StartDate, EndDate, CreatedAt)
VALUES
('Welcome10', 10.00, NULL, 0, 1, GETUTCDATE(), DATEADD(year,1,GETUTCDATE()), GETUTCDATE()),
('Loyalty20', 20.00, NULL, 20, 1, GETUTCDATE(), DATEADD(year,1,GETUTCDATE()), GETUTCDATE());

-- ===========================================
-- Clients
-- ===========================================
INSERT INTO Clients (FullName, CompanyName, Phone, Email, DiscountProgramId, CreatedAt)
VALUES
('Alice Johnson', 'AJ Logistics', '+70001112233', 'alice@ajlogistics.com', 1, GETUTCDATE()),
('Bob Williams', 'BW Transport', '+70001112234', 'bob@bwtransport.com', 2, GETUTCDATE()),
('Charlie Brown', 'CB Cargo', '+70001112235', 'charlie@cbc.com', NULL, GETUTCDATE());

-- ===========================================
-- Addresses
-- ===========================================
INSERT INTO Addresses (Street, City, PostalCode, Region, Country, Latitude, Longitude, CreatedAt)
VALUES
('123 Main St', 'Moscow', '101000', 'Moscow', 'Russia', 55.7558, 37.6173, GETUTCDATE()),
('456 Central Ave', 'Saint Petersburg', '190000', 'Saint Petersburg', 'Russia', 59.9343, 30.3351, GETUTCDATE()),
('789 Industrial Rd', 'Kazan', '420000', 'Tatarstan', 'Russia', 55.8304, 49.0661, GETUTCDATE());

-- ===========================================
-- VehicleTypes
-- ===========================================
INSERT INTO VehicleTypes (Name, MaxLoadKg, MaxVolumeM3, Description, CreatedAt)
VALUES
('Small Van', 1000, 8.00, 'Small van for light cargo', GETUTCDATE()),
('Medium Truck', 5000, 25.00, 'Truck for medium shipments', GETUTCDATE()),
('Large Truck', 10000, 50.00, 'Truck for heavy cargo', GETUTCDATE());

-- ===========================================
-- Vehicles
-- ===========================================
INSERT INTO Vehicles (PlateNumber, Model, VehicleTypeId, IsAvailable, CreatedAt)
VALUES
('A100AA77', 'Ford Transit', 1, 1, GETUTCDATE()),
('B200BB77', 'Mercedes Sprinter', 1, 1, GETUTCDATE()),
('C300CC77', 'Volvo FH', 3, 1, GETUTCDATE());

-- ===========================================
-- DriverLevels
-- ===========================================
INSERT INTO DriverLevels (Name, MinExperienceYears, BaseSalary, SalaryMultiplier, CreatedAt)
VALUES
('Junior', 0, 50000, 1.0, GETUTCDATE()),
('Middle', 3, 70000, 1.2, GETUTCDATE()),
('Senior', 5, 90000, 1.5, GETUTCDATE());

-- ===========================================
-- DriverProfiles
-- ===========================================
INSERT INTO DriverProfiles (UserId, DriverLevelId, ExperienceYears, CurrentSalary, LicenseNumber, LicenseExpiry, VehicleId, CreatedAt)
VALUES
(3, 1, 1, 50000, 'LIC123456', DATEADD(year,2,GETUTCDATE()), 1, GETUTCDATE()),
(4, 2, 4, 84000, 'LIC654321', DATEADD(year,2,GETUTCDATE()), 2, GETUTCDATE());

-- ===========================================
-- Orders
-- ===========================================
INSERT INTO Orders (OrderNumber, ClientId, StartPointId, EndPointId, VehicleTypeId, AssignedDriverId, WeightKg, VolumeM3, Status, Price, FinalPrice, ScheduledAt, CreatedAt)
VALUES
('ORD0001', 1, 1, 2, 1, 1, 500.00, 4.50, 1, 10000, 9000, DATEADD(day,1,GETUTCDATE()), GETUTCDATE()),
('ORD0002', 2, 2, 3, 2, 2, 3000.00, 20.00, 2, 25000, 20000, DATEADD(day,2,GETUTCDATE()), GETUTCDATE());

-- ===========================================
-- Payments
-- ===========================================
INSERT INTO Payments (OrderId, Amount, Method, Status, PaidAt, TransactionReference, CreatedAt)
VALUES
(1, 9000, 2, 2, GETUTCDATE(), 'TXN0001', GETUTCDATE()),
(2, 20000, 1, 1, NULL, 'TXN0002', GETUTCDATE());

-- ===========================================
-- Feedbacks
-- ===========================================
INSERT INTO Feedbacks (OrderId, ClientId, Rating, Comment, CreatedAt)
VALUES
(1, 1, 5, 'Fast and reliable delivery', GETUTCDATE()),
(2, 2, 4, 'Good service, slight delay', GETUTCDATE());

-- ===========================================
-- Invoices
-- ===========================================
INSERT INTO Invoices (OrderId, InvoiceNumber, Amount, IssuedAt, DueDate, CreatedAt)
VALUES
(1, 'INV0001', 9000, GETUTCDATE(), DATEADD(day,15,GETUTCDATE()), GETUTCDATE()),
(2, 'INV0002', 20000, GETUTCDATE(), DATEADD(day,15,GETUTCDATE()), GETUTCDATE());

-- ===========================================
-- SystemLogs
-- ===========================================
INSERT INTO SystemLogs (Level, Message, Detail, CreatedAt)
VALUES
('INFO', 'System initialized', 'Initial seed data inserted', GETUTCDATE());
