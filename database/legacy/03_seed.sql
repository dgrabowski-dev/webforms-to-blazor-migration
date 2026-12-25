-- Fictional sample data. Runs only when the tables are empty.

IF NOT EXISTS (SELECT 1 FROM dbo.Members)
BEGIN
    INSERT INTO dbo.Members (FirstName, LastName, Email, Phone, MembershipType, JoinedOn, IsActive)
    VALUES
        (N'Aisha',   N'Khan',      N'aisha.khan@example.com',      N'07700 900101', N'Premium',  DATEADD(MONTH, -30, GETDATE()), 1),
        (N'Callum',  N'Fraser',    N'callum.fraser@example.com',   N'07700 900102', N'Standard', DATEADD(MONTH, -24, GETDATE()), 1),
        (N'Morag',   N'Robertson', N'morag.robertson@example.com', NULL,            N'Standard', DATEADD(MONTH, -20, GETDATE()), 0),
        (N'Tomasz',  N'Nowak',     N'tomasz.nowak@example.com',    N'07700 900104', N'Student',  DATEADD(MONTH, -14, GETDATE()), 1),
        (N'Eilidh',  N'Thomson',   N'eilidh.thomson@example.com',  N'07700 900105', N'Premium',  DATEADD(MONTH, -12, GETDATE()), 1),
        (N'Jamie',   N'Wilson',    N'jamie.wilson@example.com',    NULL,            N'Standard', DATEADD(MONTH, -9,  GETDATE()), 1),
        (N'Priya',   N'Patel',     N'priya.patel@example.com',     N'07700 900107', N'Student',  DATEADD(MONTH, -7,  GETDATE()), 1),
        (N'Ross',    N'Anderson',  N'ross.anderson@example.com',   N'07700 900108', N'Standard', DATEADD(MONTH, -6,  GETDATE()), 1),
        (N'Sofia',   N'Rossi',     N'sofia.rossi@example.com',     N'07700 900109', N'Premium',  DATEADD(MONTH, -4,  GETDATE()), 1),
        (N'Kenneth', N'Johnson',   N'kenneth.johnson@example.com', NULL,            N'Standard', DATEADD(MONTH, -3,  GETDATE()), 1),
        (N'Niamh',   N'Wilson',    N'niamh.wilson@example.com',    N'07700 900111', N'Student',  DATEADD(MONTH, -2,  GETDATE()), 1),
        (N'Oluwaseun', N'Adeyemi', N'seun.adeyemi@example.com',    N'07700 900112', N'Standard', DATEADD(DAY,   -10, GETDATE()), 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Classes)
BEGIN
    INSERT INTO dbo.Classes (Name, Instructor, StartsAt, DurationMinutes, Capacity)
    VALUES
        (N'Morning Spin',      N'Kirsty Bell',   DATEADD(HOUR, 7,  CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), 45, 12),
        (N'Strength Basics',   N'Gary Mitchell', DATEADD(HOUR, 18, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS DATE) AS DATETIME)), 60, 8),
        (N'Yoga Flow',         N'Leila Haddad',  DATEADD(HOUR, 9,  CAST(CAST(DATEADD(DAY, 2, GETDATE()) AS DATE) AS DATETIME)), 60, 15),
        (N'HIIT Lunch Express',N'Gary Mitchell', DATEADD(HOUR, 12, CAST(CAST(DATEADD(DAY, 3, GETDATE()) AS DATE) AS DATETIME)), 30, 2),
        (N'Pilates',           N'Leila Haddad',  DATEADD(HOUR, 19, CAST(CAST(DATEADD(DAY, 4, GETDATE()) AS DATE) AS DATETIME)), 50, 10);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Bookings)
BEGIN
    INSERT INTO dbo.Bookings (ClassId, MemberId)
    SELECT c.ClassId, m.MemberId
    FROM (VALUES (N'Morning Spin', N'aisha.khan@example.com'),
                 (N'Morning Spin', N'callum.fraser@example.com'),
                 (N'Yoga Flow', N'eilidh.thomson@example.com'),
                 (N'HIIT Lunch Express', N'priya.patel@example.com'),
                 (N'HIIT Lunch Express', N'ross.anderson@example.com')) AS s (ClassName, Email)
    JOIN dbo.Classes c ON c.Name = s.ClassName
    JOIN dbo.Members m ON m.Email = s.Email;
END
GO
