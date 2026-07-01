#!/bin/bash
# QUICK FIX DEPLOYMENT SCRIPT
# Run this from your project root directory

echo "🚨 ZEAL EDUCATION MANAGER - REDIRECT LOOP FIX"
echo "=============================================="
echo ""
echo "⚠️  WARNING: This will overwrite existing files!"
echo "Press ENTER to continue or CTRL+C to cancel..."
read

# Backup existing files
echo ""
echo "📦 Creating backups..."
mkdir -p BACKUPS_$(date +%Y%m%d_%H%M%S)
cp Controllers/AccountController.cs BACKUPS_$(date +%Y%m%d_%H%M%S)/
cp Controllers/HomeController.cs BACKUPS_$(date +%Y%m%d_%H%M%S)/
cp Views/Shared/_Layout.cshtml BACKUPS_$(date +%Y%m%d_%H%M%S)/
cp Views/Home/FacultyDashboard.cshtml BACKUPS_$(date +%Y%m%d_%H%M%S)/
cp Views/Home/StudentDashboard.cshtml BACKUPS_$(date +%Y%m%d_%H%M%S)/
echo "✅ Backups created in BACKUPS_$(date +%Y%m%d_%H%M%S)/"

# Apply fixes
echo ""
echo "🔧 Applying fixes..."
cp AccountController.cs ../Controllers/AccountController.cs
cp HomeController.cs ../Controllers/HomeController.cs
cp _Layout.cshtml ../Views/Shared/_Layout.cshtml
cp FacultyDashboard.cshtml ../Views/Home/FacultyDashboard.cshtml
cp StudentDashboard.cshtml ../Views/Home/StudentDashboard.cshtml
echo "✅ Fixes applied!"

# Rebuild
echo ""
echo "🔨 Rebuilding project..."
cd ..
dotnet clean
dotnet build

if [ $? -eq 0 ]; then
    echo ""
    echo "✅ BUILD SUCCESSFUL!"
    echo ""
    echo "🎉 FIX DEPLOYMENT COMPLETE!"
    echo ""
    echo "📋 NEXT STEPS:"
    echo "1. Run 'dotnet run' to start the application"
    echo "2. Test login with: admin@zeal.com / Admin@123"
    echo "3. Verify no redirect loops occur"
    echo "4. Check TEST_RESULTS.md for full test scenarios"
    echo ""
    echo "📄 Documentation:"
    echo "- REDIRECT_LOOP_FIX_COMPLETE.md - Full technical explanation"
    echo "- TEST_RESULTS.md - Test scenarios and results"
    echo ""
else
    echo ""
    echo "❌ BUILD FAILED!"
    echo "Please check the error messages above."
    echo "You can restore backups from BACKUPS_$(date +%Y%m%d_%H%M%S)/"
    exit 1
fi
