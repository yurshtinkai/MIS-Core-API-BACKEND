-- =============================================
-- Clean up fake/test notifications
-- =============================================

USE NathanielDB;
GO

-- Option 1: Delete ALL notifications (fresh start)
DELETE FROM Notification;
GO

PRINT 'All notifications deleted successfully!';
GO

-- Option 2: Delete only notifications for non-existent job requests
-- Uncomment the lines below if you want to keep valid notifications

/*
DELETE FROM Notification
WHERE RelatedEntityType = 'JobRequest'
  AND RelatedEntityID NOT IN (SELECT JobRequestID FROM JobRequest);
GO

PRINT 'Invalid notifications deleted successfully!';
GO
*/
