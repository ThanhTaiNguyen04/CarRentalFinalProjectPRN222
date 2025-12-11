-- Add customer information and location fields to Bookings table
USE CarRentalDB;
GO

-- Add new columns
ALTER TABLE Bookings
ADD 
    CustomerName NVARCHAR(100) NULL,
    CustomerPhone NVARCHAR(20) NULL,
    CustomerEmail NVARCHAR(100) NULL,
    PickupLocation NVARCHAR(500) NULL,
    ReturnLocation NVARCHAR(500) NULL;
GO

-- Update existing bookings with default values from Users table
UPDATE b
SET 
    b.CustomerName = u.FullName,
    b.CustomerEmail = u.Email,
    b.PickupLocation = c.Location,
    b.ReturnLocation = c.Location
FROM Bookings b
INNER JOIN Users u ON b.UserId = u.UserId
INNER JOIN Cars c ON b.CarId = c.CarId;
GO

PRINT 'Successfully added customer information and location fields to Bookings table';
GO
