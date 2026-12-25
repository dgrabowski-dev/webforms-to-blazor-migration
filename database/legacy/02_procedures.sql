-- Legacy stored procedures, called by the Web Forms app through ADO.NET.
-- The modern app does not call these. The integration tests use them to
-- prove that the old and new code read and write the same data.

CREATE OR ALTER PROCEDURE dbo.usp_Member_Search
    @Term NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MemberId, FirstName, LastName, Email, Phone, MembershipType, JoinedOn, IsActive
    FROM dbo.Members
    WHERE @Term IS NULL
       OR @Term = N''
       OR FirstName LIKE N'%' + @Term + N'%'
       OR LastName  LIKE N'%' + @Term + N'%'
       OR Email     LIKE N'%' + @Term + N'%'
    ORDER BY LastName, FirstName, MemberId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Member_Get
    @MemberId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MemberId, FirstName, LastName, Email, Phone, MembershipType, JoinedOn, IsActive
    FROM dbo.Members
    WHERE MemberId = @MemberId;
END
GO

-- Inserts when @MemberId is NULL, otherwise updates. Returns the member id.
CREATE OR ALTER PROCEDURE dbo.usp_Member_Save
    @MemberId       INT = NULL,
    @FirstName      NVARCHAR(50),
    @LastName       NVARCHAR(50),
    @Email          NVARCHAR(256),
    @Phone          NVARCHAR(30) = NULL,
    @MembershipType NVARCHAR(20),
    @IsActive       BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MemberId IS NULL
    BEGIN
        INSERT INTO dbo.Members (FirstName, LastName, Email, Phone, MembershipType, IsActive)
        VALUES (@FirstName, @LastName, @Email, @Phone, @MembershipType, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS MemberId;
    END
    ELSE
    BEGIN
        UPDATE dbo.Members
        SET FirstName = @FirstName,
            LastName = @LastName,
            Email = @Email,
            Phone = @Phone,
            MembershipType = @MembershipType,
            IsActive = @IsActive
        WHERE MemberId = @MemberId;

        SELECT @MemberId AS MemberId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Class_ListUpcoming
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.ClassId, c.Name, c.Instructor, c.StartsAt, c.DurationMinutes, c.Capacity,
           (SELECT COUNT(*) FROM dbo.Bookings b WHERE b.ClassId = c.ClassId AND b.Cancelled = 0) AS BookedCount
    FROM dbo.Classes c
    WHERE c.StartsAt >= GETDATE()
    ORDER BY c.StartsAt;
END
GO

-- Known legacy weakness, kept on purpose: the capacity check and the insert are
-- not atomic, so two simultaneous bookings can overfill a class. To be fixed when
-- the Classes module moves to the modern app.
CREATE OR ALTER PROCEDURE dbo.usp_Booking_Create
    @ClassId  INT,
    @MemberId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Capacity INT = (SELECT Capacity FROM dbo.Classes WHERE ClassId = @ClassId);
    DECLARE @Booked INT = (SELECT COUNT(*) FROM dbo.Bookings WHERE ClassId = @ClassId AND Cancelled = 0);

    IF @Capacity IS NULL
        THROW 50001, N'Class not found.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Bookings WHERE ClassId = @ClassId AND MemberId = @MemberId AND Cancelled = 0)
        THROW 50002, N'This member is already booked on the class.', 1;

    IF @Booked >= @Capacity
        THROW 50003, N'The class is full.', 1;

    INSERT INTO dbo.Bookings (ClassId, MemberId) VALUES (@ClassId, @MemberId);
END
GO
