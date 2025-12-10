USE master;
GO

IF EXISTS(SELECT 1 FROM sys.databases WHERE [name] = 'HOUR_Zadanie')
BEGIN
    ALTER DATABASE HOUR_Zadanie SET single_user with rollback immediate
    DROP DATABASE HOUR_Zadanie
END
GO

CREATE DATABASE HOUR_Zadanie ON
(NAME = HOUR_Zadanie_dat,
    FILENAME = 'c:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\HOUR_Zadanie.mdf',
    SIZE = 10,
    MAXSIZE = 50,
    FILEGROWTH = 5)
LOG ON
(NAME = HOUR_Zadanie_log,
    FILENAME = 'c:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\HOUR_Zadanie.ldf',
    SIZE = 5 MB,
    MAXSIZE = 25 MB,
    FILEGROWTH = 5 MB);
GO

ALTER DATABASE HOUR_Zadanie COLLATE Slovak_CI_AS