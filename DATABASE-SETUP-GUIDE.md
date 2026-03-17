# Database Setup and Migration Guide

## Overview
This guide provides step-by-step instructions for setting up the Job Request Management System database on a new environment using SQL Server Management Studio (SSMS).

## Prerequisites

### Software Requirements
- **SQL Server** (2019 or later recommended)
- **SQL Server Management Studio (SSMS)** (latest version)
- **Visual Studio 2022** (for backend development)

## Database Setup Methods

### Method 1: Fresh Database Setup (Recommended for New Installations)

#### Step 1: Create New Database
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Right-click on **Databases** → **New Database**
4. Enter database name: `MISCoreDB`
5. Click **OK** to create the database

#### Step 2: Manual Execute Migration Scripts
Execute the following SQL scripts in order:

1. **manually execute all this query script in order in SQL Server Management Studio (SSMS)**
   ```sql
   -- query-0001.sql 
   -- query-0002.sql
   -- query-0003.sql
   -- query-0004.sql
   -- query-0005-job-request-system.sql
   -- query-0006-notification-system.sql
   -- query-0007-add-photoproof-column.sql
   -- query-0008-update-photofile-column.sql
   ```

2. **Job Request System Setup**
   - File: `mis-core/MIS-Core-API/MIS-Core-API/DB/query-0005-job-request-system.sql`
   - This creates all tables for the job request management system

3. **Notification System Setup**
   - File: `mis-core/MIS-Core-API/MIS-Core-API/DB/query-0006-notification-system.sql`
   - This creates the notification system tables

#### Step 3: Verify Database Structure
After running all scripts, verify these tables exist:
- `Person`
- `User`
- `PersonUser`
- `Role`
- `UserRole`
- `Department`
- `JobRequest`
- `JobRequestCategory`
- `JobRequestPriority`
- `JobRequestStatus`
- `Notification`

### Method 2: Database Export/Import (For Existing Database)

#### Exporting Database from Development Environment

1. **Using SQL Server Management Studio:**
   - Right-click on your database (`MISCoreDB`)
   - Select **Tasks** → **Generate Scripts...**
   - Choose **Script entire database and all database objects**
   - In **Set Scripting Options**:
     - Click **Advanced** button
     - Set **Types of data to script** to **Data only** or **Schema and data**
     - Set **Script Indexes** to **True**
     - Set **Script Primary Keys** to **True**
     - Set **Script Foreign Keys** to **True**
   - Choose save location and click **Next**
   - Click **Next** to generate the script
   - Save the generated `.sql` file

2. **Alternative: Database Backup Method**
   - Right-click on your database
   - Select **Tasks** → **Back Up...**
   - Choose **Backup type**: Full
   - Set destination path
   - Click **OK** to create `.bak` file

#### Importing Database to New Environment

**Method A: Using Generated Script**
1. Open SSMS on the target machine
2. Create new database with same name
3. Open the generated `.sql` script
4. Execute the script against the new database

**Method B: Using Backup File**
1. Copy the `.bak` file to the target machine
2. In SSMS, right-click **Databases**
3. Select **Restore Database...**
4. Choose **Device** and browse to your `.bak` file
5. Click **OK** to restore

## Configuration Setup

### Backend Configuration

#### 1. Update Connection String
Edit `appsettings.Development.json` or `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=MISCoreDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Connection String Examples:**
- **Local SQL Server:** `Server=localhost;Database=MISCoreDB;Trusted_Connection=true;TrustServerCertificate=true;`
- **Named Instance:** `Server=localhost\\SQLEXPRESS;Database=MISCoreDB;Trusted_Connection=true;TrustServerCertificate=true;`
- **SQL Authentication:** `Server=localhost;Database=MISCoreDB;User Id=sa;Password=YourPassword;TrustServerCertificate=true;`

#### 2. Update AppSettings
Ensure these settings are configured:
```json
{
  "AppSettings": {
    "Secret": "your-jwt-secret-key-here-minimum-32-characters"
  }
}
```

### Frontend Configuration

#### 1. Update API Endpoint
Edit `.env` file:
```
VITE_API_BASE_URL=https://localhost:44387
```

#### 2. Install Dependencies
```bash
npm install
```

## Default User Accounts

### System Administrator
- **Username:** `sysadmin1`
- **Password:** `12345`
- **Role:** System Administrator

### Test Employee (if created)
- **Username:** `eroy123`
- **Password:** Auto-generated (displayed during creation)
- **Role:** Employee

## Database Migration Scripts

### Available Migration Files
1. `query-0005-job-request-system.sql` - Core job request system
2. `query-0006-notification-system.sql` - Notification system

### Manual Migration Process
1. Open SSMS
2. Connect to your database
3. Open the migration script file
4. Execute the script
5. Verify tables were created successfully

### Migration Script Execution Order
Always execute scripts in numerical order:
- query-0001.sql (if exists)
- query-0002.sql (if exists)
- query-0003.sql (if exists)
- query-0004.sql (if exists)
- query-0005-job-request-system.sql
- query-0006-notification-system.sql

## Troubleshooting

### Common Issues

#### 1. Connection String Issues
**Error:** Cannot connect to database
**Solution:** 
- Verify SQL Server is running
- Check server name and instance
- Ensure database exists
- Verify authentication method

#### 2. Permission Issues
**Error:** Login failed for user
**Solution:**
- Ensure user has appropriate permissions
- For Windows Authentication, ensure the application pool identity has access
- For SQL Authentication, verify username/password

#### 3. Port Issues
**Error:** Backend not accessible
**Solution:**
- Verify IIS Express is running on port 44387
- Check firewall settings
- Ensure HTTPS certificate is trusted

#### 4. Migration Script Errors
**Error:** Object already exists
**Solution:**
- Check if tables already exist
- Drop existing tables if recreating
- Ensure scripts are run in correct order

### Database Verification Queries

```sql
-- Check if all required tables exist
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Verify default admin user exists
SELECT u.Username, p.FirstName, p.LastName, r.RoleName
FROM [User] u
JOIN PersonUser pu ON u.UserID = pu.UserID
JOIN Person p ON pu.PersonID = p.PersonID
JOIN UserRole ur ON u.UserID = ur.UserID
JOIN Role r ON ur.RoleID = r.RoleID
WHERE u.Username = 'sysadmin1';

-- Check job request categories
SELECT * FROM JobRequestCategory;

-- Check job request priorities  
SELECT * FROM JobRequestPriority;

-- Check job request statuses
SELECT * FROM JobRequestStatus;
```

## Backup and Maintenance

### Regular Backup Schedule
1. **Daily Backups:** Automated full backup
2. **Weekly Backups:** Full backup with verification
3. **Monthly Backups:** Archive backup for long-term storage

### Backup Script Example
```sql
BACKUP DATABASE [MISCoreDB] 
TO DISK = 'C:\Backups\MISCoreDB_Full.bak'
WITH FORMAT, INIT, 
NAME = 'MISCoreDB-Full Database Backup', 
SKIP, NOREWIND, NOUNLOAD, STATS = 10;
```

### Maintenance Tasks
- **Update Statistics:** Weekly
- **Rebuild Indexes:** Monthly
- **Check Database Integrity:** Weekly

## Security Considerations

### Database Security
1. Use strong passwords for SQL authentication
2. Enable SQL Server authentication only if needed
3. Regularly update SQL Server patches
4. Implement proper firewall rules
5. Use encrypted connections (TrustServerCertificate=true)

### Application Security
1. Change default JWT secret key
2. Use HTTPS in production
3. Implement proper user role management
4. Regular security audits

## Production Deployment Checklist

- [ ] SQL Server installed and configured
- [ ] Database created with correct name
- [ ] All migration scripts executed successfully
- [ ] Connection string updated
- [ ] Default admin user verified
- [ ] Backend application deployed
- [ ] Frontend application built and deployed
- [ ] HTTPS certificates configured
- [ ] Firewall rules configured
- [ ] Backup strategy implemented
- [ ] Monitoring configured

## Support and Contact

For technical support or questions regarding database setup:
1. Check this documentation first
2. Verify all prerequisites are met
3. Review troubleshooting section
4. Contact the development team with specific error messages

## Version History

- **v1.0** - Initial database setup with job request system
- **v1.1** - Added notification system
- **v1.2** - Added user profile management

---

**Note:** Always test database setup in a development environment before deploying to production.