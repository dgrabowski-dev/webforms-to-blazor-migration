-- Legacy schema, owned by the Web Forms application.
-- These tables pre-date EF Core. The modern app reads and writes them,
-- but its migrations must never create, alter or drop them.

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Members
    (
        MemberId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Members PRIMARY KEY,
        FirstName       NVARCHAR(50)  NOT NULL,
        LastName        NVARCHAR(50)  NOT NULL,
        Email           NVARCHAR(256) NOT NULL,
        Phone           NVARCHAR(30)  NULL,
        MembershipType  NVARCHAR(20)  NOT NULL CONSTRAINT DF_Members_MembershipType DEFAULT (N'Standard'),
        JoinedOn        DATETIME      NOT NULL CONSTRAINT DF_Members_JoinedOn DEFAULT (GETDATE()),
        IsActive        BIT           NOT NULL CONSTRAINT DF_Members_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.Classes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Classes
    (
        ClassId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Classes PRIMARY KEY,
        Name            NVARCHAR(100) NOT NULL,
        Instructor      NVARCHAR(100) NOT NULL,
        StartsAt        DATETIME      NOT NULL,
        DurationMinutes INT           NOT NULL,
        Capacity        INT           NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Bookings
    (
        BookingId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bookings PRIMARY KEY,
        ClassId     INT      NOT NULL CONSTRAINT FK_Bookings_Classes REFERENCES dbo.Classes (ClassId),
        MemberId    INT      NOT NULL CONSTRAINT FK_Bookings_Members REFERENCES dbo.Members (MemberId),
        BookedAt    DATETIME NOT NULL CONSTRAINT DF_Bookings_BookedAt DEFAULT (GETDATE()),
        Cancelled   BIT      NOT NULL CONSTRAINT DF_Bookings_Cancelled DEFAULT (0)
    );
END
GO
