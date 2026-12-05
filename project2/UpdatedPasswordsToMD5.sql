-- ===========================================================
-- UPDATE ALL EXISTING PASSWORDS TO MD5 HASHES
-- ===========================================================
-- Run this in SSMS BEFORE testing the updated login page.
--
-- After the code change, Login.aspx.vb now hashes the typed
-- password with MD5 before comparing to the database.
-- Any account still storing a plain-text password will
-- fail to log in until its password is updated here.
--
-- MD5 hash of "admin123" = 0192023a7bbd73250516f069df18b500
-- You can verify at: https://www.md5hashgenerator.com
-- ===========================================================

USE LoginAppDB
GO

-- Update the admin test account
-- Plain password was: admin123
-- MD5 hash is:         0192023a7bbd73250516f069df18b500
UPDATE Users
SET Password = '0192023a7bbd73250516f069df18b500'
WHERE Username = 'admin'

GO

-- ===========================================================
-- UPDATE ALL OTHER PLAIN-TEXT ACCOUNTS
-- ===========================================================
-- If you registered other users before adding MD5 hashing,
-- their plain-text passwords also need updating.
--
-- Option A: Reset ALL accounts to a known temporary password.
-- Everyone logs in with "TempPass1" then changes it.
--
-- MD5 of "TempPass1" = 5adc4f190f8d78e296d71feb16b28cfe
-- (Uncomment the lines below to run this)

-- UPDATE Users
-- SET Password = '5adc4f190f8d78e296d71feb16b28cfe'
-- WHERE Username <> 'admin'
-- GO

-- ===========================================================
-- VERIFY: check the passwords were updated
-- ===========================================================
SELECT UserID, Username,
       LEFT(Password, 10) + '...' AS PasswordPreview,
       LEN(Password) AS HashLength   -- Should be 32 for MD5
FROM Users
ORDER BY UserID
GO

-- Expected output:
-- UserID | Username | PasswordPreview      | HashLength
-- -------|----------|----------------------|-----------
-- 1      | admin    | 0192023a7b...        | 32
