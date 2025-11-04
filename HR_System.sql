CREATE DATABASE  HR_System
USE HR_System 

CREATE TABLE Department(
DepartmentID				INT PRIMARY KEY IDENTITY(1,1),
DepartmentName				NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Users(
UserID						INT PRIMARY KEY IDENTITY(1,1),
UserName					NVARCHAR(50) NOT NULL,
UserPassword				NVARCHAR(50),
Email						NVARCHAR(50),
UserPhone					NVARCHAR(50),
UserRole					NVARCHAR(50) CHECK(UserRole IN ('Manager','Employee')),
JobTitle					NVARCHAR(50),
Salary						DECIMAL(10,2) ,
DepartmentID				INT FOREIGN KEY REFERENCES Department(DepartmentID)
);
GO

CREATE TABLE LeaveRequest (
RequestID					INT PRIMARY KEY IDENTITY(1,1),
UserID						INT FOREIGN KEY REFERENCES Users(UserID),
StartDate					DATE ,
LeaveType					NVARCHAR(50) CHECK(LeaveType IN ('Annual','Sick')),
RequestStatus				NVARCHAR(50) CHECK(RequestStatus IN ('Pending','Approved','Rejected'))
);
GO

INSERT INTO Department (DepartmentName) VALUES 
						('SD'),
						('MT')

INSERT INTO Users (UserName,UserPassword,Email,UserPhone,UserRole,JobTitle,Salary,DepartmentID) values
					('Ahmed','1234','ahmed@gmail.com',' 01024964129','Manager','Product Manager',600000.00,1),
					('Adham','1234','Adham@gmail.com','01024964129','Employee','Employee',10000,1),
					('Eyad','1234','Eyad@gmail.com','01024964129','Employee','Employee',10000,1),
					('Shino','1234','Shino@gmail.com','01024964129','Employee','Employee',10000,1)

INSERT INTO LeaveRequest (UserID,StartDate,LeaveType,RequestStatus) VALUES
						(2,'12-9-2023','Sick','Pending'),
						(3,'11-25-2025','Annual','Pending')


select * from Department
select * from Users
select * from LeaveRequest
delete from Users where UserID = 6
Drop table Department
Drop table Users
Drop table LeaveRequest