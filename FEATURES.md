# Zeal Education Manager - Features & User Guide

## Core Modules

### 1. Login Module ✅
**Purpose**: Secure authentication and authorization

**Features:**
- User login with email and password
- Password encryption using BCrypt
- Session management
- Role-based access (Admin, Faculty, Student)
- Remember me functionality
- User registration

**How to Use:**
1. Navigate to the login page
2. Enter email and password
3. Click Login
4. System validates credentials and creates session

**Admin Access:**
- Email: admin@zeal.com
- Password: Admin@123

---

### 2. Dashboard Module ✅
**Purpose**: Overview of key metrics and quick access

**Features:**
- Total candidates count
- Total faculty count
- Active batches count
- Pending enquiries count
- Recent candidates list
- Recent enquiries list
- Quick action buttons
- Visual statistics cards

**Widgets:**
- 📊 Statistics Cards (Total counts)
- 📋 Recent Activity Tables
- 🔘 Quick Action Buttons

---

### 3. Course Module ✅
**Purpose**: Manage training courses offered by the institute

**Features:**
- ✅ Create new courses
- ✅ View all courses
- ✅ Edit course details
- ✅ Delete/Deactivate courses
- ✅ Search courses by name or code
- ✅ View course details with batches

**Course Information:**
- Course Code (unique)
- Course Name
- Description
- Duration (in months)
- Course Fees
- Active/Inactive status
- Created/Modified dates

**CRUD Operations:**
- **Create**: Add new course with unique code
- **Read**: View course list and details
- **Update**: Edit course information
- **Delete**: Soft delete (mark as inactive)

**How to Create a Course:**
1. Click "Courses" in navigation
2. Click "Add New Course" button
3. Fill in course details
4. Click "Create" button
5. Course is added to the system

---

### 4. Candidate/Student Module ✅
**Purpose**: Manage student/candidate information

**Features:**
- ✅ Register new candidates
- ✅ View all candidates
- ✅ Edit candidate details
- ✅ Delete/Deactivate candidates
- ✅ Search candidates
- ✅ Filter by batch
- ✅ View detailed candidate profile
- ✅ Track fee payments
- ✅ Track fines
- ✅ View exam results

**Candidate Information:**
- Registration Number (auto-generated/unique)
- Personal Details (Name, DOB, Gender)
- Contact Information (Email, Phone)
- Address Details
- Educational Qualification
- Batch Assignment
- Status (Active, Break, Completed, Discontinued)
- Date of Joining

**Candidate Status Types:**
- **Active**: Currently enrolled and attending
- **Break**: Temporarily on leave
- **Completed**: Finished the course
- **Discontinued**: Left the program

**How to Register a Candidate:**
1. Navigate to Candidates > Add New Candidate
2. Enter registration number
3. Fill personal information
4. Select batch (optional)
5. Set date of joining
6. Click "Create"
7. Batch strength auto-updates

---

### 5. Faculty Module 🔄
**Purpose**: Manage faculty/instructor information

**Features:**
- Create new faculty records
- View all faculty members
- Edit faculty details
- Deactivate faculty
- Track faculty qualifications
- Assign batches to faculty
- Manage salary information

**Faculty Information:**
- Faculty Code (unique)
- Personal Details
- Contact Information
- Qualifications and Specialization
- Date of Joining
- Salary Information
- Assigned Batches
- User Account Link

---

### 6. Batch Module 🔄
**Purpose**: Manage training batches and schedules

**Features:**
- Create new batches
- Assign courses to batches
- Assign faculty to batches
- Set batch timings
- Track batch strength
- Monitor batch status
- View batch students

**Batch Information:**
- Batch Code (unique)
- Batch Name
- Associated Course
- Assigned Faculty
- Start Date and End Date
- Batch Timing
- Maximum Students
- Current Strength
- Status (Active, Completed, Upcoming)

**Batch Status Types:**
- **Active**: Currently running
- **Upcoming**: Yet to start
- **Completed**: Finished

---

### 7. Exam Module 🔄
**Purpose**: Schedule and manage examinations

**Features:**
- Schedule exams
- Assign exams to courses and batches
- Set exam parameters (marks, duration)
- Different exam types
- Enter exam results
- View student performance
- Generate grade reports

**Exam Information:**
- Exam Name
- Course and Batch
- Exam Date and Time
- Duration (minutes)
- Total Marks
- Passing Marks
- Exam Type (Theory/Practical/Viva/Assignment)
- Status (Scheduled/Ongoing/Completed/Cancelled)

**Exam Results:**
- Marks Obtained
- Grade Assignment
- Pass/Fail Status
- Individual Student Results

---

### 8. Enquiry Module 🔄
**Purpose**: Manage prospective student enquiries

**Features:**
- Record new enquiries
- Track enquiry source
- Assign follow-up dates
- Manage enquiry status
- Convert enquiries to admissions
- Search and filter enquiries

**Enquiry Information:**
- Enquiry Number (auto-generated)
- Prospect Details
- Course Interest
- Enquiry Source (Walk-in, Phone, Website, Reference)
- Status (New, Contacted, FollowUp, Enrolled, Lost)
- Assigned To (User handling enquiry)
- Follow-up Dates
- Remarks

**Enquiry Status Flow:**
1. **New** → First contact
2. **Contacted** → Initial discussion done
3. **FollowUp** → Needs follow-up
4. **Enrolled** → Converted to student
5. **Lost** → Not interested/No response

---

### 9. Fee Payment Module 🔄
**Purpose**: Track student fee payments

**Features:**
- Record fee payments
- Track outstanding balances
- Multiple payment modes
- Payment history
- Discount management
- Generate payment receipts

**Payment Information:**
- Candidate
- Total Fees
- Amount Paid
- Balance Amount
- Payment Date
- Payment Mode (Cash/Card/UPI/NetBanking/Cheque)
- Transaction ID
- Discount Applied
- Remarks

---

### 10. Fine Module 🔄
**Purpose**: Manage student fines

**Features:**
- Issue fines to students
- Track fine reasons
- Record fine payments
- Outstanding fines report
- Fine history

**Fine Information:**
- Candidate
- Fine Amount
- Reason
- Fine Date
- Payment Status
- Payment Date

---

## User Roles and Permissions

### Admin
- Full access to all modules
- Create, Read, Update, Delete operations
- Manage users and permissions
- View all reports
- System configuration

### Faculty
- View assigned batches
- Enter exam results
- View student information
- Mark attendance
- Limited editing capabilities

### Student
- View own information
- View course materials
- Check exam results
- View fee status
- Limited to personal data

---

## Search and Filter Capabilities

### Global Search
- Search across candidates, courses, faculty
- Quick access to records
- Auto-complete suggestions

### Module-Specific Filters
- **Candidates**: By name, registration no, batch, status
- **Courses**: By course code, name
- **Batches**: By status, course, faculty
- **Enquiries**: By status, date, source

---

## Reports Module 📊

### Student Reports
1. Candidates by month/year
2. Completed vs enrolled candidates
3. Batch-wise candidate list
4. Certificate applications
5. Fee payment status
6. Discount report

### Examination Reports
1. Exam schedule
2. Results by batch
3. Pass/Fail statistics
4. Grade distribution

### Financial Reports
1. Fee collection report
2. Outstanding payments
3. Fine collection
4. Payment reminders
5. Revenue analysis

### Batch Reports
1. Active batches
2. Upcoming batches
3. Completed batches
4. Batch strength report
5. Faculty workload

---

## Keyboard Shortcuts

- `Ctrl + S` - Save form
- `Ctrl + N` - New record (on list pages)
- `Ctrl + F` - Focus search box
- `Esc` - Cancel/Close modal
- `F5` - Refresh page

---

## Best Practices

### Data Entry
1. Always use unique codes (Course Code, Faculty Code, etc.)
2. Verify email addresses before saving
3. Use proper date formats
4. Add descriptions for better clarity

### Batch Management
1. Don't exceed maximum batch capacity
2. Set realistic start and end dates
3. Assign faculty before batch starts
4. Monitor batch strength regularly

### Enquiry Follow-up
1. Set follow-up dates promptly
2. Update enquiry status regularly
3. Add detailed remarks
4. Convert qualified leads to admissions

### Fee Management
1. Record payments immediately
2. Issue receipts for all payments
3. Track outstanding balances
4. Send payment reminders

---

## System Features

### Security
- ✅ Password encryption (BCrypt)
- ✅ Session management
- ✅ Role-based access control
- ✅ SQL injection prevention
- ✅ XSS protection

### Data Integrity
- ✅ Unique constraints
- ✅ Foreign key relationships
- ✅ Soft deletes
- ✅ Cascade updates
- ✅ Data validation

### User Experience
- ✅ Responsive design (mobile-friendly)
- ✅ Bootstrap 5 UI
- ✅ Intuitive navigation
- ✅ Success/Error messages
- ✅ Loading indicators

### Performance
- ✅ Database indexing
- ✅ Efficient queries
- ✅ Pagination support
- ✅ Caching where appropriate

---

## Future Enhancements

### Planned Features
- 📱 Mobile application
- 📧 Email notifications
- 📱 SMS integration
- 💳 Online payment gateway
- 📊 Advanced analytics dashboard
- 📄 Certificate generation
- 📹 Online exam module
- 📚 Learning management system
- 📷 Biometric attendance
- 📤 Document upload/download
- 📈 Performance analytics
- 🔔 Push notifications

---

## API Endpoints (for future integrations)

### Authentication
- POST `/api/auth/login`
- POST `/api/auth/logout`
- POST `/api/auth/register`

### Courses
- GET `/api/courses`
- GET `/api/courses/{id}`
- POST `/api/courses`
- PUT `/api/courses/{id}`
- DELETE `/api/courses/{id}`

### Candidates
- GET `/api/candidates`
- GET `/api/candidates/{id}`
- POST `/api/candidates`
- PUT `/api/candidates/{id}`
- DELETE `/api/candidates/{id}`

---

## Support Information

**Technical Support**: techsupport@zeal.com  
**Training Queries**: training@zeal.com  
**Administrative**: admin@zeal.com

**Office Hours**: Monday - Saturday, 9:00 AM - 6:00 PM  
**Phone**: +91-XXXXXXXXXX

---

**Version**: 1.0.0  
**Last Updated**: January 2024  
**Framework**: ASP.NET Core 8.0 MVC
