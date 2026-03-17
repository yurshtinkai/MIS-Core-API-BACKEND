USE MISCoreDB;
GO

-- Category Table (Types of requests: Hardware, Software, Network, etc.)
CREATE TABLE JobRequestCategory (
    CategoryID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    CategoryCode NVARCHAR(20) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL,
    SortOrder INT DEFAULT 0,
    IsActive BIT DEFAULT 1
);

-- Priority Table (Critical, High, Medium, Low)
CREATE TABLE JobRequestPriority (
    PriorityID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    PriorityName NVARCHAR(50) NOT NULL,
    PriorityCode NVARCHAR(20) NOT NULL UNIQUE,
    PriorityLevel INT NOT NULL,
    Color NVARCHAR(20) NULL,
    TargetResponseHours INT NOT NULL,
    TargetResolutionHours INT NOT NULL,
    IsActive BIT DEFAULT 1
);

-- Status Table (Pending, Approved, In Progress, Completed, etc.)
CREATE TABLE JobRequestStatus (
    StatusID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL,
    StatusCode NVARCHAR(20) NOT NULL UNIQUE,
    StatusGroup NVARCHAR(50) NULL, 
    Color NVARCHAR(20) NULL, 
    IsTerminal BIT DEFAULT 0, 
    SortOrder INT DEFAULT 0,
    IsActive BIT DEFAULT 1
);

CREATE TABLE JobRequest (
    JobRequestID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    RequestNumber NVARCHAR(50) NOT NULL UNIQUE, 
    RequestTitle NVARCHAR(255) NOT NULL,
    RequestDescription NVARCHAR(MAX) NOT NULL,
    
    -- Requester Information (Person = Employee)
    RequestedByPersonUserID INT NOT NULL
        CONSTRAINT FK_JobRequest_RequestedBy_PersonUser
        FOREIGN KEY REFERENCES PersonUser(PersonUserID),
    DepartmentID INT NOT NULL
        CONSTRAINT FK_JobRequest_Department
        FOREIGN KEY REFERENCES Department(DepartmentID),
    DivisionID INT NULL
        CONSTRAINT FK_JobRequest_Division
        FOREIGN KEY REFERENCES Division(DivisionID),
    
    -- Assignment (IT Staff)
    AssignedToPersonUserID INT NULL
        CONSTRAINT FK_JobRequest_AssignedTo_PersonUser
        FOREIGN KEY REFERENCES PersonUser(PersonUserID),
    DateAssigned DATETIME NULL,
    
    -- Classification
    CategoryID INT NOT NULL
        CONSTRAINT FK_JobRequest_Category
        FOREIGN KEY REFERENCES JobRequestCategory(CategoryID),
    PriorityID INT NOT NULL
        CONSTRAINT FK_JobRequest_Priority
        FOREIGN KEY REFERENCES JobRequestPriority(PriorityID),
    StatusID INT NOT NULL
        CONSTRAINT FK_JobRequest_Status
        FOREIGN KEY REFERENCES JobRequestStatus(StatusID),
    
    -- Dates
    DateCreated DATETIME DEFAULT GETDATE(),
    DateUpdated DATETIME NULL,
    DateStarted DATETIME NULL,
    DateCompleted DATETIME NULL,
    TargetCompletionDate DATETIME NULL,
    
    -- Additional Information
    Remarks NVARCHAR(MAX) NULL,
    ActionTaken NVARCHAR(MAX) NULL
);


-- Attachment Table (Files uploaded with requests)
CREATE TABLE JobRequestAttachment (
    AttachmentID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    JobRequestID INT NOT NULL
        CONSTRAINT FK_JobRequestAttachment_JobRequest
        FOREIGN KEY REFERENCES JobRequest(JobRequestID) ON DELETE CASCADE,
    FileName NVARCHAR(255) NOT NULL,
    FilePath NVARCHAR(500) NOT NULL,
    FileSize BIGINT NULL, 
    FileType NVARCHAR(100) NULL, 
    UploadedByPersonUserID INT NOT NULL
        CONSTRAINT FK_JobRequestAttachment_PersonUser
        FOREIGN KEY REFERENCES PersonUser(PersonUserID),
    UploadedAt DATETIME DEFAULT GETDATE()
);

-- StatusHistory Table (Track status changes)
CREATE TABLE JobRequestStatusHistory (
    StatusHistoryID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    JobRequestID INT NOT NULL
        CONSTRAINT FK_JobRequestStatusHistory_JobRequest
        FOREIGN KEY REFERENCES JobRequest(JobRequestID) ON DELETE CASCADE,
    PreviousStatusID INT NULL
        CONSTRAINT FK_JobRequestStatusHistory_PreviousStatus
        FOREIGN KEY REFERENCES JobRequestStatus(StatusID),
    NewStatusID INT NOT NULL
        CONSTRAINT FK_JobRequestStatusHistory_NewStatus
        FOREIGN KEY REFERENCES JobRequestStatus(StatusID),
    ChangedByPersonUserID INT NOT NULL
        CONSTRAINT FK_JobRequestStatusHistory_PersonUser
        FOREIGN KEY REFERENCES PersonUser(PersonUserID),
    ChangedAt DATETIME DEFAULT GETDATE(),
    Comments NVARCHAR(MAX) NULL
);

-- ApprovalHistory Table (Track approvals/rejections)
CREATE TABLE JobRequestApprovalHistory (
    ApprovalHistoryID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    JobRequestID INT NOT NULL
        CONSTRAINT FK_JobRequestApprovalHistory_JobRequest
        FOREIGN KEY REFERENCES JobRequest(JobRequestID) ON DELETE CASCADE,
    ApprovedByPersonUserID INT NOT NULL
        CONSTRAINT FK_JobRequestApprovalHistory_PersonUser
        FOREIGN KEY REFERENCES PersonUser(PersonUserID),
    ApprovalStatus NVARCHAR(20) NOT NULL,
    Comments NVARCHAR(MAX) NULL,
    ApprovedAt DATETIME DEFAULT GETDATE()
);


CREATE INDEX IX_JobRequest_RequestedBy ON JobRequest(RequestedByPersonUserID);
CREATE INDEX IX_JobRequest_AssignedTo ON JobRequest(AssignedToPersonUserID);
CREATE INDEX IX_JobRequest_Status ON JobRequest(StatusID);
CREATE INDEX IX_JobRequest_Priority ON JobRequest(PriorityID);
CREATE INDEX IX_JobRequest_Category ON JobRequest(CategoryID);
CREATE INDEX IX_JobRequest_Department ON JobRequest(DepartmentID);
CREATE INDEX IX_JobRequest_DateCreated ON JobRequest(DateCreated);
CREATE INDEX IX_JobRequest_RequestNumber ON JobRequest(RequestNumber);

CREATE INDEX IX_JobRequestStatusHistory_JobRequest ON JobRequestStatusHistory(JobRequestID);
CREATE INDEX IX_JobRequestAttachment_JobRequest ON JobRequestAttachment(JobRequestID);


INSERT INTO JobRequestCategory (CategoryName, CategoryCode, Description, SortOrder, IsActive) VALUES
('Hardware Support', 'HARDWARE', 'Computer hardware issues, repairs, and replacements', 1, 1),
('Software Support', 'SOFTWARE', 'Software installation, updates, and troubleshooting', 2, 1),
('Network & Connectivity', 'NETWORK', 'Network issues, internet connectivity, and Wi-Fi problems', 3, 1),
('Account & Access', 'ACCESS', 'User account creation, password resets, and access permissions', 4, 1),
('Email & Communication', 'EMAIL', 'Email setup, issues, and communication tools', 5, 1),
('Printer & Peripherals', 'PRINTER', 'Printer setup, issues, and peripheral devices', 6, 1),
('System Maintenance', 'MAINTENANCE', 'System updates, backups, and routine maintenance', 7, 1),
('Training & Consultation', 'TRAINING', 'IT training requests and technical consultation', 8, 1),
('Other', 'OTHER', 'Other IT-related requests not covered above', 9, 1);


INSERT INTO JobRequestPriority (PriorityName, PriorityCode, PriorityLevel, Color, TargetResponseHours, TargetResolutionHours, IsActive) VALUES
('Critical', 'CRITICAL', 1, '#dc2626', 1, 4, 1),      
('High', 'HIGH', 2, '#f59e0b', 2, 8, 1),              
('Medium', 'MEDIUM', 3, '#3b82f6', 4, 24, 1),        
('Low', 'LOW', 4, '#10b981', 8, 72, 1);              


INSERT INTO JobRequestStatus (StatusName, StatusCode, StatusGroup, Color, IsTerminal, SortOrder, IsActive) VALUES
('Pending Approval', 'PENDING_APPROVAL', 'pending', '#f59e0b', 0, 1, 1),
('Approved', 'APPROVED', 'active', '#3b82f6', 0, 2, 1),
('Assigned', 'ASSIGNED', 'active', '#8b5cf6', 0, 3, 1),
('In Progress', 'IN_PROGRESS', 'active', '#06b6d4', 0, 4, 1),
('On Hold', 'ON_HOLD', 'active', '#f97316', 0, 5, 1),
('Completed', 'COMPLETED', 'completed', '#10b981', 1, 6, 1),
('Rejected', 'REJECTED', 'cancelled', '#ef4444', 1, 7, 1),
('Cancelled', 'CANCELLED', 'cancelled', '#6b7280', 1, 8, 1);

INSERT INTO [dbo].[Role] (RoleName, RoleCode, IsActive)
VALUES ('Employee', 'employee', 1);

GO

PRINT 'Job Request Management System tables created successfully!';
PRINT 'Categories: 9 records inserted';
PRINT 'Priorities: 4 records inserted';
PRINT 'Statuses: 8 records inserted';
