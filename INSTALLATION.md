# Zeal Education Manager - Installation & Setup Guide

## Step-by-Step Installation Instructions

### 1. Prerequisites Installation

#### Install Visual Studio 2022
1. Download Visual Studio 2022 Community Edition from https://visualstudio.microsoft.com/
2. During installation, select these workloads:
   - ASP.NET and web development
   - .NET desktop development
3. Click Install and wait for completion

#### Install SQL Server Express 2022
1. Download from https://www.microsoft.com/en-us/sql-server/sql-server-downloads
2. Choose "Download Express" edition
3. Run the installer and select "Basic" installation
4. Note down the server name (usually: `.\SQLEXPRESS` or `localhost\SQLEXPRESS`)

#### Install SQL Server Management Studio (SSMS)
1. Download from https://aka.ms/ssmsfullsetup
2. Install with default settings
3. Launch SSMS and connect to your SQL Server Express instance

### 2. Database Setup

#### Method 1: Using SQL Script (Recommended)
1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server Express instance
3. Open the `DatabaseSchema.sql` file from the project
4. Execute the script (F5 or click Execute)
5. Verify the database `ZealEducationDB` is created

#### Method 2: Using Entity Framework Migrations
1. Open the project in Visual Studio
2. Open Package Manager Console: Tools > NuGet Package Manager > Package Manager Console
3. Run these commands:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```

### 3. Project Setup

#### Open the Project
1. Extract the project files to a folder (e.g., `C:\Projects\ZealEducationManager`)
2. Open Visual Studio 2022
3. Click File > Open > Project/Solution
4. Navigate to the project folder and select `ZealEducationManager.csproj`

#### Configure Connection String
1. Open `appsettings.json`
2. Update the connection string if needed:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ZealEducationDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
3. If your SQL Server instance name is different, update accordingly

#### Restore NuGet Packages
1. Right-click on the solution in Solution Explorer
2. Click "Restore NuGet Packages"
3. Wait for all packages to download

### 4. Required NuGet Packages

The following packages are required (already in .csproj file):
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- Microsoft.EntityFrameworkCore.Tools (8.0.0)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.0)
- BCrypt.Net-Next (4.0.3) - for password hashing

To manually install if needed:
1. Tools > NuGet Package Manager > Manage NuGet Packages for Solution
2. Browse and install each package listed above

### 5. Build and Run

#### Build the Project
1. Click Build > Build Solution (or press Ctrl+Shift+B)
2. Check the Output window for any errors
3. Resolve any errors before proceeding

#### Run the Application
1. Press F5 or click the green "Play" button in Visual Studio
2. The application will open in your default browser
3. You should see the login page

### 6. First Login

#### Default Admin Credentials
- **Email**: admin@zeal.com
- **Password**: Admin@123

#### Test the Application
1. Login with admin credentials
2. Explore the dashboard
3. Try creating a new course
4. Add a candidate
5. Test all CRUD operations

## Troubleshooting

### Common Issues and Solutions

#### Issue 1: Cannot connect to SQL Server
**Solution:**
1. Verify SQL Server Express service is running:
   - Open Services (Win+R > services.msc)
   - Find "SQL Server (SQLEXPRESS)"
   - Ensure it's running
2. Check connection string in appsettings.json
3. Try connecting with SSMS first

#### Issue 2: Database does not exist
**Solution:**
1. Run the DatabaseSchema.sql script manually in SSMS
2. Or use Entity Framework migrations:
   ```
   Update-Database
   ```

#### Issue 3: NuGet package restore fails
**Solution:**
1. Clear NuGet cache: Tools > Options > NuGet Package Manager > Clear All NuGet Cache(s)
2. Restart Visual Studio
3. Restore packages again

#### Issue 4: BCrypt errors
**Solution:**
Install BCrypt.Net-Next package:
```
Install-Package BCrypt.Net-Next
```

#### Issue 5: Port already in use
**Solution:**
1. Right-click project > Properties
2. Go to Debug > General
3. Change the port number in Launch Profiles

### Verifying Installation

Run these checks to ensure everything is working:

1. ✅ SQL Server Express is running
2. ✅ Database `ZealEducationDB` exists
3. ✅ Project builds without errors
4. ✅ Application runs and login page appears
5. ✅ Can login with admin credentials
6. ✅ Dashboard loads with statistics
7. ✅ Can navigate to all modules (Courses, Candidates, etc.)

## Project Structure

```
ZealEducationManager/
├── Controllers/           # MVC Controllers
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── CoursesController.cs
│   └── CandidatesController.cs
├── Models/               # Entity Models
│   ├── User.cs
│   ├── Course.cs
│   ├── Candidate.cs
│   ├── Faculty.cs
│   └── ...
├── Views/                # Razor Views
│   ├── Home/
│   ├── Account/
│   ├── Courses/
│   └── Shared/
├── ViewModels/           # View Models
│   ├── LoginViewModel.cs
│   └── DashboardViewModel.cs
├── Data/                 # Database Context
│   └── ApplicationDbContext.cs
├── wwwroot/             # Static Files
│   ├── css/
│   ├── js/
│   └── images/
├── appsettings.json     # Configuration
└── Program.cs           # Application Entry Point
```

## Next Steps

After successful installation:

1. **Explore the Dashboard**: Familiarize yourself with the UI
2. **Add Sample Data**: Create courses, faculty, batches
3. **Test CRUD Operations**: Try creating, reading, updating, deleting records
4. **Customize**: Modify according to your requirements
5. **Add Features**: Implement additional modules as needed

## Development Tips

### Adding New Features
1. Create a new Model in Models folder
2. Add DbSet to ApplicationDbContext
3. Create a new migration: `Add-Migration FeatureName`
4. Update database: `Update-Database`
5. Create Controller with CRUD actions
6. Create Views for Index, Create, Edit, Details, Delete

### Database Changes
After modifying models:
```
Add-Migration MigrationName
Update-Database
```

### Debugging
- Use breakpoints in Visual Studio (F9)
- Check the Output window for errors
- Use Developer Tools in browser (F12)
- Check SQL Server logs in SSMS

## Support

For issues or questions:
1. Check the Troubleshooting section above
2. Review error messages carefully
3. Check database connectivity
4. Verify all packages are installed
5. Ensure .NET 8.0 SDK is installed

## Additional Resources

- ASP.NET Core Documentation: https://docs.microsoft.com/aspnet/core/
- Entity Framework Core: https://docs.microsoft.com/ef/core/
- Bootstrap 5: https://getbootstrap.com/docs/5.3/
- SQL Server Express: https://www.microsoft.com/sql-server/

---

**Version**: 1.0.0  
**Last Updated**: January 2024  
**Framework**: ASP.NET Core 8.0
