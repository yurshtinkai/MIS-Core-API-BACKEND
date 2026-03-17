USE MISCoreDB;
GO

-- Create Notification Table
CREATE TABLE [dbo].[Notification] (
    [NotificationID] INT IDENTITY(1,1) NOT NULL,
    [RecipientPersonUserID] INT NOT NULL,
    [SenderPersonUserID] INT NULL,
    [NotificationType] NVARCHAR(50) NOT NULL,
    [Title] NVARCHAR(200) NOT NULL,
    [Message] NVARCHAR(1000) NOT NULL,
    [RelatedEntityType] NVARCHAR(50) NULL,
    [RelatedEntityID] INT NULL,
    [IsRead] BIT NOT NULL DEFAULT 0,
    [DateCreated] DATETIME NOT NULL DEFAULT GETDATE(),
    [DateRead] DATETIME NULL,
    [ActionUrl] NVARCHAR(500) NULL,
    [Priority] NVARCHAR(20) NOT NULL DEFAULT 'Normal',
    [IsActive] BIT NOT NULL DEFAULT 1,
    CONSTRAINT [PK_Notification] PRIMARY KEY CLUSTERED ([NotificationID] ASC),
    CONSTRAINT [FK_Notification_RecipientPersonUser] FOREIGN KEY([RecipientPersonUserID]) 
        REFERENCES [dbo].[PersonUser] ([PersonUserID]),
    CONSTRAINT [FK_Notification_SenderPersonUser] FOREIGN KEY([SenderPersonUserID]) 
        REFERENCES [dbo].[PersonUser] ([PersonUserID])
);
GO

-- Create Indexes for better performance
CREATE NONCLUSTERED INDEX [IX_Notification_Recipient_IsRead]
ON [dbo].[Notification] ([RecipientPersonUserID], [IsRead], [DateCreated] DESC);
GO

PRINT 'Notification table created successfully!';
GO
