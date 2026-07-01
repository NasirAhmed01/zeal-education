# 📦 MANUAL INSTALLATION GUIDE

## Quick Start (Automated)

### For Linux/Mac:
```bash
cd DEPLOYMENT_PACKAGE
chmod +x INSTALL.sh
./INSTALL.sh
```

### For Windows:
```batch
cd DEPLOYMENT_PACKAGE
INSTALL.bat
```

---

## Manual Installation (Step-by-Step)

### Step 1: Backup Your Files

Create a backup folder:
```bash
mkdir BACKUPS_BEFORE_FIX
```

Copy your current files:
```bash
cp Controllers/AccountController.cs BACKUPS_BEFORE_FIX/
cp Controllers/HomeController.cs BACKUPS_BEFORE_FIX/
cp Views/Shared/_Layout.cshtml BACKUPS_BEFORE_FIX/
cp Views/Home/FacultyDashboard.cshtml BACKUPS_BEFORE_FIX/
cp Views/Home/StudentDashboard.cshtml BACKUPS_BEFORE_FIX/
```

---

### Step 2: Copy Fixed Files

From the DEPLOYMENT_PACKAGE folder, copy files to your project:

#### Controllers:
```bash
cp DEPLOYMENT_PACKAGE/AccountController.cs YOUR_PROJECT/Controllers/
cp DEPLOYMENT_PACKAGE/HomeController.cs YOUR_PROJECT/Controllers/
```

#### Views:
```bash
cp DEPLOYMENT_PACKAGE/_Layout.cshtml YOUR_PROJECT/Views/Shared/
cp DEPLOYMENT_PACKAGE/FacultyDashboard.cshtml YOUR_PROJECT/Views/Home/
cp DEPLOYMENT_PACKAGE/StudentDashboard.cshtml YOUR_PROJECT/Views/Home/
```

---

### Step 3: Clean and Rebuild

```bash
cd YOUR_PROJECT
dotnet clean
dotnet build
```

**Expected output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

### Step 4: Run and Test

```bash
dotnet run
```

Navigate to: `https://localhost:5001` (or your configured port)

---

## 🧪 Verification Steps

### Test 1: Admin Login
1. Go to login page
2. Enter: `admin@zeal.com` / `Admin@123`
3. **Expected:** Lands on Admin Dashboard (no loop)

### Test 2: Student Login
1. Logout
2. Enter: `student@zeal.com` / `Student@123`
3. **Expected:** Lands on Student Dashboard (no loop)

### Test 3: Navigation
1. Click navbar brand logo
2. **Expected:** Stays on correct dashboard (no redirect)

### Test 4: Logout
1. Click Logout
2. **Expected:** Returns to login page with success message

---

## 📋 File Checklist

Make sure these files are updated:

- [ ] `Controllers/AccountController.cs`
- [ ] `Controllers/HomeController.cs`
- [ ] `Views/Shared/_Layout.cshtml`
- [ ] `Views/Home/FacultyDashboard.cshtml`
- [ ] `Views/Home/StudentDashboard.cshtml`

---

## 🔍 What Changed?

### AccountController.cs
- ✅ Added `await HttpContext.Session.CommitAsync()` before redirect
- ✅ Direct role-based redirect after login
- ✅ Database update happens before session

### HomeController.cs
- ✅ Better session validation (checks both UserId and Role)
- ✅ Role verification in each dashboard action
- ✅ Graceful handling of null Faculty/Candidate records

### _Layout.cshtml
- ✅ Role-aware navbar brand link
- ✅ Role-based menu filtering
- ✅ No more hardcoded Home/Index in logo

### FacultyDashboard.cshtml
- ✅ Null safety with error message display
- ✅ Friendly UI when profile not found
- ✅ No NullReferenceException

### StudentDashboard.cshtml
- ✅ Null safety with error message display
- ✅ Friendly UI when profile not found
- ✅ No NullReferenceException

---

## ⚠️ Troubleshooting

### Issue: Build Errors

**Solution:**
```bash
# Clear bin/obj folders
rm -rf bin obj
dotnet restore
dotnet build
```

---

### Issue: Session Still Not Working

**Checklist:**
1. Session middleware is in Program.cs? ✅
2. `app.UseSession()` called before `app.UseAuthorization()`? ✅
3. Session timeout set (30 minutes)? ✅
4. Browser cookies enabled? ✅

---

### Issue: Still Getting Redirect Loop

**Checklist:**
1. All 5 files copied correctly? ✅
2. Project rebuilt with `dotnet clean` then `dotnet build`? ✅
3. Browser cache cleared? ✅
4. Cookies deleted? ✅
5. Using correct credentials? ✅

---

## 🆘 Rollback Instructions

If something goes wrong:

```bash
# Restore from backups
cp BACKUPS_BEFORE_FIX/AccountController.cs Controllers/
cp BACKUPS_BEFORE_FIX/HomeController.cs Controllers/
cp BACKUPS_BEFORE_FIX/_Layout.cshtml Views/Shared/
cp BACKUPS_BEFORE_FIX/FacultyDashboard.cshtml Views/Home/
cp BACKUPS_BEFORE_FIX/StudentDashboard.cshtml Views/Home/

# Rebuild
dotnet clean
dotnet build
dotnet run
```

---

## 📚 Documentation Files

After installation, read these for details:

1. **REDIRECT_LOOP_FIX_COMPLETE.md**
   - Complete technical explanation
   - Root cause analysis
   - Line-by-line code changes

2. **TEST_RESULTS.md**
   - 12 comprehensive test scenarios
   - Expected vs actual results
   - Viva preparation notes

---

## ✅ Installation Complete!

If all tests pass, your application is now:

- ✅ Free from redirect loops
- ✅ Session-stable
- ✅ Role-aware navigation
- ✅ Graceful error handling
- ✅ Production-ready
- ✅ Viva-ready

**Good luck with your semester evaluation! 🎓**

---

**Support:** If issues persist, check the documentation files or contact your technical supervisor.
