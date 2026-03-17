USE MISCoreDB;
GO

CREATE TABLE Department (
    DepartmentID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(300) NOT NULL,
    DepartmentCode NVARCHAR(20) NULL,
    DepartmentHead NVARCHAR(100) NULL,
    IsActive BIT
);

CREATE TABLE Division (
    DivisionID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    DivisionName NVARCHAR(300) NOT NULL,
    DivisionHead NVARCHAR(100) NULL,
    DepartmentID INT 
        CONSTRAINT FK_Division_Department 
        FOREIGN KEY REFERENCES Department(DepartmentID),
    IsActive BIT
);

CREATE TABLE NationalOffice (
    NationalOfficeID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OfficeName NVARCHAR(300) NOT NULL,
    OfficeCode NVARCHAR(20) NULL,
    OfficeHead NVARCHAR(100) NULL,
    IsActive BIT
);

CREATE TABLE Barangay (
    BarangayID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    BarangayName NVARCHAR(100) NOT NULL,
    BarangayCaptain NVARCHAR(100) NOT NULL,
    ContactNo NVARCHAR(30) NULL,
    IsActive BIT
);

CREATE TABLE School (
    SchoolID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    SchoolName NVARCHAR(300) NOT NULL,
    SchoolCode NVARCHAR(20) NULL,
    ContactPerson NVARCHAR(100) NULL,
    ContactNo NVARCHAR(50) NULL,
    EmailAddress NVARCHAR(100) NULL,
    IsActive BIT
);

CREATE TABLE ExternalOffice (
    ExternalOfficeID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OfficeName NVARCHAR(300) NOT NULL,
    ContactPerson NVARCHAR(100) NULL,
    ContactNo NVARCHAR(50) NULL,
    EmailAddress NVARCHAR(100) NULL,
    IsActive BIT
);

CREATE TABLE Person (
    PersonID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Salutation NVARCHAR(10) NULL,
    LastName NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
	MiddleName NVARCHAR(100),
	Gender NVARCHAR(20),
	Age INT,
    BirthDate DATE NULL,
	CellphoneNo NVARCHAR(20),
	EmailAddress NVARCHAR(50),
    PhotoFile NVARCHAR(300) NULL,
	IsActive BIT
);

CREATE TABLE [User] (
    UserID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    [Password] NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME NULL,
    CreatedByUserID INT 
        CONSTRAINT FK_CreateUser_User
        FOREIGN KEY REFERENCES [User](UserID),
    LastLogin DATETIME NULL,
    UpdatedAt DATETIME NULL,
    UpdatedByUserID INT 
        CONSTRAINT FK_UpdateUser_User
        FOREIGN KEY REFERENCES [User](UserID),
    IsActive BIT
);

CREATE TABLE [Role] (
    RoleID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL,
    RoleCode NVARCHAR(30) NOT NULL,
    IsActive BIT
);

CREATE TABLE PersonUser (
    PersonUserID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,   
    PersonID INT 
        CONSTRAINT FK_PersonUser_Person 
        FOREIGN KEY REFERENCES Person(PersonID),
    UserID INT 
        CONSTRAINT FK_PersonUser_User 
        FOREIGN KEY REFERENCES [User](UserID)  
);

CREATE TABLE PersonDepartment (
    PersonDepartmentID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,   
    PersonID INT 
        CONSTRAINT FK_PersonDepartment_Person 
        FOREIGN KEY REFERENCES Person(PersonID),
    DepartmentID INT 
        CONSTRAINT FK_PersonDepartment_Department 
        FOREIGN KEY REFERENCES Department(DepartmentID)  
);

CREATE TABLE UserRole (
    UserRoleID INT NOT NULL IDENTITY(1,1) PRIMARY KEY, 
    UserID INT 
        CONSTRAINT FK_UserRole_User 
        FOREIGN KEY REFERENCES [User](UserID),
    RoleID INT 
        CONSTRAINT FK_UserRole_Role 
        FOREIGN KEY REFERENCES [Role](RoleID),  
);

CREATE TABLE DocumentType (
    DocumentTypeID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL,
    FlowType NVARCHAR(30) NOT NULL,
    IsActive BIT
);

CREATE TABLE DocumentStatus (
    DocumentStatusID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(30) NOT NULL,
    IsActive BIT
);
GO