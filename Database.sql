CREATE DATABASE [Lab09_24-58515-2];
GO
USE [Lab09_24-58515-2];
GO
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(30) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Customer','Owner')),
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Active','Pending','Suspended'))
);
GO
INSERT INTO Users (Username,Email,PasswordHash,Role,Status)
VALUES ('admin','admin@food.com','b5IDGstcJl/3GKw7l9GDHQ==:C1C3qTffFtIdIIlxdgI+y/zDZcYf0Uy3An54by9YiFI=','Admin','Active');
INSERT INTO Users (Username,Email,PasswordHash,Role,Status)
VALUES ('customer1','customer1@food.com','lwIWAmdHaYyqbUtmUH2aRA==:fVkYcA4oxmHFL3MesdoB1oZrJFtN5HHLmHLzBUrZJpo=','Customer','Active');
INSERT INTO Users (Username,Email,PasswordHash,Role,Status)
VALUES ('owner1','owner1@food.com','92yu8+E7T5QWf7sJBvpMLA==:aCtotNdXpqWMVHECE2rkJZfEVsVCNE87+mXT2xKZvKE=','Owner','Active');
GO
SELECT * FROM Users;
