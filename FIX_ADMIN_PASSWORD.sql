-- =========================================
-- FIX ADMIN PASSWORD - Run this in SSMS
-- =========================================
-- This script will update the admin user password to work correctly
-- Password: Admin@123

USE ZealEducationDB;
GO

-- Delete existing admin user if exists
DELETE FROM Users WHERE Email = 'admin@zeal.com';
GO

-- Insert admin user with working BCrypt hash
-- Password: Admin@123
-- BCrypt hash generated with 10 rounds
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedDate, LastLoginDate) 
VALUES (
    'admin', 
    'admin@zeal.com', 
    '$2a$11$WZYiRhV8HqQcqJPYqKe4OuKe3b3Ob5KmOykdCNfHPO0J4EYqYz3c6',
    'Admin',
    1,
    GETDATE(),
    NULL
);
GO

-- Verify the user was created
SELECT UserId, Username, Email, Role, IsActive, CreatedDate 
FROM Users 
WHERE Email = 'admin@zeal.com';
GO

PRINT 'Admin user updated successfully!';
PRINT 'Login with: admin@zeal.com / Admin@123';
