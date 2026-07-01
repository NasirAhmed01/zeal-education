-- ========================================
-- MAKE ANY USER AN ADMIN
-- ========================================
-- Use this after registering a new user through the app
-- Replace 'youremail@example.com' with your actual email

USE ZealEducationDB;
GO

-- Option 1: Make specific user admin
UPDATE Users 
SET Role = 'Admin'
WHERE Email = 'testadmin@zeal.com';  -- CHANGE THIS EMAIL
GO

-- Verify the change
SELECT UserId, Username, Email, Role, IsActive 
FROM Users 
WHERE Email = 'testadmin@zeal.com';  -- CHANGE THIS EMAIL
GO

-- Option 2: See all users
SELECT UserId, Username, Email, Role, IsActive, CreatedDate 
FROM Users
ORDER BY CreatedDate DESC;
GO

-- Option 3: Make the most recently created user admin
UPDATE Users 
SET Role = 'Admin'
WHERE UserId = (SELECT TOP 1 UserId FROM Users ORDER BY CreatedDate DESC);
GO

PRINT '========================================';
PRINT 'User updated to Admin role!';
PRINT 'You can now login with that account.';
PRINT '========================================';
