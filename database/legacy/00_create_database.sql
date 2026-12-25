-- Creates the shared database if it does not exist.
-- Run against the master database.
IF DB_ID(N'RiversideGym') IS NULL
BEGIN
    CREATE DATABASE RiversideGym;
END
GO
