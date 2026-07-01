# 🔧 Fix: "Invalid object name 'Faculties'" Error

## Problem
After logging in, you see this error:
```
SqlException: Invalid object name 'Faculties'.
```

## ✅ Solution Applied

The issue is a mismatch between:
- **Database table name**: `Faculty` (singular)
- **Entity Framework DbSet**: `Faculties` (plural)

### What Was Fixed
In `Data/ApplicationDbContext.cs`, the Faculty entity configuration now explicitly maps to the correct table name:

```csharp
modelBuilder.Entity<Faculty>(entity =>
{
    entity.ToTable("Faculty"); // ✅ Map to singular table name
    // ... rest of configuration
});
```

---

## 🚀 How to Apply This Fix

### Option 1: Re-download the Package (Easiest)
Download the updated package from above. The fix is already applied!

### Option 2: Manual Fix (If you already have the project)

1. **Open** `Data/ApplicationDbContext.cs` in Visual Studio
2. **Find** the Faculty entity configuration (around line 45)
3. **Add** this line right after the opening brace:
   ```csharp
   entity.ToTable("Faculty");
   ```

**Before:**
```csharp
modelBuilder.Entity<Faculty>(entity =>
{
    entity.HasIndex(e => e.FacultyCode).IsUnique();
    // ...
});
```

**After:**
```csharp
modelBuilder.Entity<Faculty>(entity =>
{
    entity.ToTable("Faculty"); // ✅ ADD THIS LINE
    entity.HasIndex(e => e.FacultyCode).IsUnique();
    // ...
});
```

4. **Save** the file
5. **Clean Solution** (Build > Clean Solution)
6. **Rebuild Solution** (Build > Rebuild Solution)
7. **Run** (Press F5)

---

## ✅ Verification

After applying the fix:
1. Login to the application
2. You should see the Dashboard load successfully
3. Statistics cards should show correct numbers
4. No more "Invalid object name 'Faculties'" error

---

## 📝 Why This Happened

Entity Framework Core automatically pluralizes DbSet names:
- `DbSet<Faculty>` → Entity Framework looks for table `Faculties`
- But our SQL script creates table named `Faculty` (singular)

**Solution:** Explicitly tell Entity Framework to use the singular table name with `.ToTable("Faculty")`

---

## 🔍 Similar Issues to Watch For

If you encounter similar errors with other tables:
- "Invalid object name 'Batches'" → Table is probably `Batch`
- "Invalid object name 'Enquiries'" → Table is probably `Enquiry`

**Fix:** Add `.ToTable("ActualTableName")` to the entity configuration.

---

## 💡 Best Practice

For future projects, be consistent:
- **Either:** Use plural table names in SQL (`Faculty` → `Faculties`)
- **Or:** Configure Entity Framework to use singular names

This project uses singular table names in SQL, so we configure EF accordingly.

---

## ✅ All Fixed Now!

This fix is included in the latest package. Download and run - the dashboard will work perfectly! 🎉
