-- Creatre a Database
CREATE DATABASE StudentsDB;
GO -- Separate in Batches

-- Switch to the newly created database to create a table
USE StudentsDB;
GO

-- Create a Table (ID , NAME , AGE)
CREATE TABLE Student
(
	Id INT IDENTITY( 1 , 1 ),
	Name NVARCHAR(100) NOT NULL,
	AGE INT NOT NULL
);

