# Quick Setup Guide

## For New Installation (5 Minutes)

### 1. Database Setup
1. Open **SQL Server Management Studio**
2. Create new database: `MISCoreDB`
3. Execute all the query script in order:


### 2. Backend Configuration
Edit `mis-core/MIS-Core-API/MIS-Core-API/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MISCoreDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### 3. Frontend Configuration
Edit `Job-Request-Management-System/.env`:
```
VITE_API_BASE_URL=https://localhost:44387
```

### 4. Run Application
1. **Backend:** Open Visual Studio → Run MIS-Core-API project
2. **Frontend:** 
   ```bash
   cd Job-Request-Management-System
   npm install
   npm run dev
   ```

### 5. Default Login
- **Username:** `sysadmin1`
- **Password:** `12345`

## For Database Export/Import

### Export Database
1. Right-click database in SSMS
2. **Tasks** → **Generate Scripts**
3. Select **Schema and data**
4. Save the `.sql` file

### Import Database
1. Create new database
2. Open the exported `.sql` file
3. Execute against new database

---

**Need help?** See [DATABASE-SETUP-GUIDE.md](./DATABASE-SETUP-GUIDE.md) for detailed instructions.