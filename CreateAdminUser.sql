-- Manual Admin User Creation Script
-- Run this in SQL Server Management Studio or your database tool if login doesn't work

-- IMPORTANT: This script creates an admin user with BCrypt hashed password
-- Email: admin@zeal.com
-- Password: Admin@123

-- First, check if admin user already exists
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@zeal.com')
BEGIN
    -- Insert admin user
    -- The password hash below is for "Admin@123"
    INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedDate)
    VALUES (
        'admin',
        'admin@zeal.com',
        '$2a$11$NqZ9hYCZQxJ5LJ5rW8BkLuK8KqH7f8jZvL9HqA2Yd5F7wN8xQ1K2C',
        'Admin',
        1,
        GETDATE()
    );
    PRINT 'Admin user created successfully!';
END
ELSE
BEGIN
    -- Update existing admin user password
    UPDATE Users 
    SET PasswordHash = '$2a$11$NqZ9hYCZQxJ5LJ5rW8BkLuK8KqH7f8jZvL9HqA2Yd5F7wN8xQ1K2C',
        IsActive = 1,
        Role = 'Admin'
    WHERE Email = 'admin@zeal.com';
    PRINT 'Admin user password reset successfully!';
END

-- Insert student user if doesn't exist
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'student@zeal.com')
BEGIN
    INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedDate)
    VALUES (
        'student',
        'student@zeal.com',
        '$2a$11$vH5kZQ8xY9hH7fZ8wN9qLuP7kQ2hZ3jYvM8hR1yD4f6wO7xP0kN1B',
        'Student',
        1,
        GETDATE()
    );
    PRINT 'Student user created successfully!';
END

-- Verify users
SELECT UserId, Username, Email, Role, IsActive, CreatedDate 
FROM Users 
WHERE Email IN ('admin@zeal.com', 'student@zeal.com');
