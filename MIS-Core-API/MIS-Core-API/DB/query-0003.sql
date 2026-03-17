USE MISCoreDB;
GO

CREATE TABLE DocumentMapping (
    DocumentMappingID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    DocumentTypeID INT 
        CONSTRAINT FK_DocumentMapping_DocumentType 
        FOREIGN KEY REFERENCES DocumentType(DocumentTypeID),
    DivisionID INT 
        CONSTRAINT FK_DocumentMapping_Division 
        FOREIGN KEY REFERENCES Division(DivisionID),
    PersonID INT 
        CONSTRAINT FK_DocumentMapping_Person 
        FOREIGN KEY REFERENCES Person(PersonID)
);

CREATE TABLE OfficeType (
    OfficeTypeID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(30) NOT NULL,
    IsActive BIT
);

CREATE TABLE Document (
    DocumentID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    DocumentTransactionNo NVARCHAR(30) NOT NULL,
    DocumentTypeID INT 
        CONSTRAINT FK_Document_DocumentType 
        FOREIGN KEY REFERENCES DocumentType(DocumentTypeID),
    DocumentStatusID INT 
        CONSTRAINT FK_Document_DocumentStatus 
        FOREIGN KEY REFERENCES DocumentStatus(DocumentStatusID),
    Sender NVARCHAR(200) NOT NULL,
    SendingOfficeTypeID INT 
        CONSTRAINT FK_Document_SendingOfficeType 
        FOREIGN KEY REFERENCES OfficeType(OfficeTypeID),
    SendingOfficeID INT NULL,
    DocumentTitle NVARCHAR(100) NOT NULL,
    ReceivedAt DATETIME NULL,
    ReceivedByUserID INT 
        CONSTRAINT FK_ReceivedDocument_User
        FOREIGN KEY REFERENCES [User](UserID),
    UpdatedAt DATETIME NULL,
    UpdatedByUserID INT 
        CONSTRAINT FK_UpdateDocument_User
        FOREIGN KEY REFERENCES [User](UserID),
    ReceivingOfficeTypeID INT 
        CONSTRAINT FK_Document_ReceivingOfficeType 
        FOREIGN KEY REFERENCES OfficeType(OfficeTypeID),
    ReceivingOfficeID INT NULL,
    DateTransmitted DATETIME NULL,
    TransmittedToUserID INT
        CONSTRAINT FK_TransmittedDocument_User
        FOREIGN KEY REFERENCES [User](UserID),
    IsArchived BIT
);

CREATE TABLE DocumentAttachment (
    DocumentAttachmentID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    DocumentID INT 
        CONSTRAINT FK_DocumentAttachment_Document 
        FOREIGN KEY REFERENCES Document(DocumentID),
    AttachmentFilePath NVARCHAR(300) NOT NULL
);

CREATE TABLE LocalContactNo (
    LocalContactNoID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OfficeID INT NULL,
    OfficeTypeID INT 
        CONSTRAINT FK_LocalContactNo_OfficeType 
        FOREIGN KEY REFERENCES OfficeType(OfficeTypeID),
    LocalContactNo NVARCHAR(10) NOT NULL
);

CREATE TABLE OfficeContactNo (
    OfficeContactNoID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OfficeID INT NULL,
    OfficeTypeID INT 
        CONSTRAINT FK_OfficeContactNo_OfficeType 
        FOREIGN KEY REFERENCES OfficeType(OfficeTypeID),
    ContactNo NVARCHAR(50) NOT NULL
);

CREATE TABLE OfficeEmailAdd (
    OfficeEmailAddID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    OfficeID INT NULL,
    OfficeTypeID INT 
        CONSTRAINT FK_OfficeEmailAdd_OfficeType 
        FOREIGN KEY REFERENCES OfficeType(OfficeTypeID),
    EmailAddress NVARCHAR(100) NOT NULL
);
GO