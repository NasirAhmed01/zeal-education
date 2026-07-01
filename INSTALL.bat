@echo off
REM QUICK FIX DEPLOYMENT SCRIPT FOR WINDOWS
REM Run this from your project root directory

echo =============================================
echo ZEAL EDUCATION MANAGER - REDIRECT LOOP FIX
echo =============================================
echo.
echo WARNING: This will overwrite existing files!
echo Press any key to continue or CTRL+C to cancel...
pause > nul

REM Backup existing files
echo.
echo Creating backups...
set BACKUP_DIR=BACKUPS_%date:~-4,4%%date:~-10,2%%date:~-7,2%_%time:~0,2%%time:~3,2%%time:~6,2%
mkdir %BACKUP_DIR% 2>nul
copy Controllers\AccountController.cs %BACKUP_DIR%\ >nul
copy Controllers\HomeController.cs %BACKUP_DIR%\ >nul
copy Views\Shared\_Layout.cshtml %BACKUP_DIR%\ >nul
copy Views\Home\FacultyDashboard.cshtml %BACKUP_DIR%\ >nul
copy Views\Home\StudentDashboard.cshtml %BACKUP_DIR%\ >nul
echo Backups created in %BACKUP_DIR%\

REM Apply fixes
echo.
echo Applying fixes...
copy AccountController.cs Controllers\AccountController.cs >nul
copy HomeController.cs Controllers\HomeController.cs >nul
copy _Layout.cshtml Views\Shared\_Layout.cshtml >nul
copy FacultyDashboard.cshtml Views\Home\FacultyDashboard.cshtml >nul
copy StudentDashboard.cshtml Views\Home\StudentDashboard.cshtml >nul
echo Fixes applied!

REM Rebuild
echo.
echo Rebuilding project...
cd ..
dotnet clean
dotnet build

if %errorlevel% equ 0 (
    echo.
    echo =============================================
    echo BUILD SUCCESSFUL!
    echo =============================================
    echo.
    echo FIX DEPLOYMENT COMPLETE!
    echo.
    echo NEXT STEPS:
    echo 1. Run 'dotnet run' to start the application
    echo 2. Test login with: admin@zeal.com / Admin@123
    echo 3. Verify no redirect loops occur
    echo 4. Check TEST_RESULTS.md for full test scenarios
    echo.
    echo Documentation:
    echo - REDIRECT_LOOP_FIX_COMPLETE.md - Full technical explanation
    echo - TEST_RESULTS.md - Test scenarios and results
    echo.
) else (
    echo.
    echo =============================================
    echo BUILD FAILED!
    echo =============================================
    echo Please check the error messages above.
    echo You can restore backups from %BACKUP_DIR%\
    echo.
    exit /b 1
)

pause
