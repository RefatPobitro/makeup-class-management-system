# Makeup Class Management System - Setup Guide

## প্রয়োজনীয় সফটওয়্যার

### ১. Microsoft SQL Server Express
- **ডাউনলোড লিংক**: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- **ভার্সন**: SQL Server 2019 Express বা তার পরবর্তী
- **ইনস্টলেশন**: 
  - ডাউনলোড করে রান করুন
  - "Basic" ইনস্টলেশন সিলেক্ট করুন
  - ইনস্টলেশন শেষ হওয়া পর্যন্ত অপেক্ষা করুন

### ২. SQL Server Management Studio (SSMS)
- **ডাউনলোড লিংক**: https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms
- **ইনস্টলেশন**:
  - ডাউনলোড করে রান করুন
  - ডিফল্ট সেটিংস দিয়ে ইনস্টল করুন

### ৩. Microsoft Visual Studio
- **ডাউনলোড লিংক**: https://visualstudio.microsoft.com/downloads/
- **ভার্সন**: Visual Studio 2019 বা 2022 Community Edition
- **ইনস্টলেশন**:
  - .NET Desktop Development workload সিলেক্ট করুন
  - Windows Forms App Development সিলেক্ট করুন

## ডাটাবেস সেটআপ

### ১. SQL Server Express চালু করুন
- Start Menu থেকে "SQL Server Configuration Manager" খুলুন
- "SQL Server Services" এ গিয়ে "SQL Server (SQLEXPRESS)" চালু করুন

### ২. ডাটাবেস তৈরি করুন
- SSMS খুলুন
- Server name: `.\SQLEXPRESS` (Windows Authentication)
- Connect করুন
- File → Open → File → `Database/CreateDatabase.sql` সিলেক্ট করুন
- Execute (F5) বাটনে ক্লিক করুন

### ৩. অথবা Batch File ব্যবহার করুন
- `Database/SetupDatabase.bat` ফাইল ডাবল ক্লিক করুন
- কমান্ড প্রম্পটে Enter করুন

## প্রজেক্ট রান করার নিয়ম

### ১. Visual Studio এ প্রজেক্ট খুলুন
- Visual Studio খুলুন
- File → Open → Project/Solution
- `MakeupClassManagementSystem.sln` সিলেক্ট করুন

### ২. NuGet Packages রিস্টোর করুন
- Tools → NuGet Package Manager → Package Manager Console
- `Update-Package -reinstall` কমান্ড রান করুন

### ৩. প্রজেক্ট বিল্ড করুন
- Build → Build Solution (Ctrl+Shift+B)
- কোন এরর থাকলে ঠিক করুন

### ৪. প্রজেক্ট রান করুন
- F5 বাটনে ক্লিক করুন অথবা Debug → Start Debugging

## লগইন তথ্য

### Admin User
- **Username**: shoriful0404
- **Password**: 0404

### Sample Teachers
- **Username**: teacher1, **Password**: 123456
- **Username**: teacher2, **Password**: 123456
- **Username**: teacher3, **Password**: 123456

### Sample Students
- **Username**: student1, **Password**: 123456
- **Username**: student2, **Password**: 123456
- **Username**: student3, **Password**: 123456

## ফিচারসমূহ

### Admin Panel
- ✅ User Management (সকল ইউজার দেখানো)
- ✅ New User Approval (নতুন ইউজার অনুমোদন)
- ✅ User Activation/Deactivation
- ✅ User Deletion

### Teacher Panel
- ✅ My Courses (শিক্ষকের কোর্সসমূহ)
- ✅ View Enrolled Students (নিবন্ধিত ছাত্র দেখানো)
- ✅ Book Schedule (শিডিউল বুকিং)
- ✅ Post Notices (নোটিশ পোস্ট)

### Student Panel
- ✅ My Courses (ছাত্রের কোর্সসমূহ)
- ✅ View Schedule (শিডিউল দেখানো)
- ✅ View Notices (নোটিশ দেখানো)

## সমস্যা সমাধান

### ১. Database Connection Error
```
Error: Database connection failed
Solution: 
- SQL Server Express চালু আছে কিনা দেখুন
- Connection string ঠিক আছে কিনা দেখুন
- Windows Authentication ব্যবহার করুন
```

### ২. Build Error
```
Error: Missing references
Solution:
- NuGet packages রিস্টোর করুন
- System.Data.SqlClient reference যোগ করুন
```

### ৩. Runtime Error
```
Error: Could not load file or assembly
Solution:
- Visual Studio Restart করুন
- Clean Solution → Rebuild Solution করুন
```

### ৪. Database Not Found
```
Error: Database 'MakeupClassManagementDB' does not exist
Solution:
- CreateDatabase.sql স্ক্রিপ্ট রান করুন
- অথবা SetupDatabase.bat ব্যবহার করুন
```

## ডাটাবেস কানেকশন সেটিংস

### Connection String
```csharp
Server=.\SQLEXPRESS;Database=MakeupClassManagementDB;Integrated Security=True;
```

### পরিবর্তন করার নিয়ম
- `DatabaseConnection.cs` ফাইলে connection string পরিবর্তন করুন
- Server name পরিবর্তন করুন যদি আলাদা সার্ভার ব্যবহার করেন
- Database name পরিবর্তন করুন যদি আলাদা নাম দিতে চান

## টেকনিক্যাল স্পেসিফিকেশন

### প্রজেক্ট স্ট্রাকচার
```
MakeupClassManagementSystem/
├── Admin Panel/
│   ├── Admin_Dashboard_Form.cs
│   ├── User_List_Form.cs
│   └── New_Registered_Form.cs
├── Teacher Panel/
│   ├── Teacher_Dashboard.cs
│   ├── My_Course_Form.cs
│   ├── Book_Schedule_Form.cs
│   └── Notice_Form.cs
├── Student Panel/
│   ├── Student_Dashboard_Form.cs
│   ├── St_MyCourses_Form.cs
│   └── View_Notice_Form.cs
├── Database/
│   ├── CreateDatabase.sql
│   ├── DatabaseConnection.cs
│   └── SetupDatabase.bat
├── Models/
│   ├── User.cs
│   ├── Course.cs
│   ├── Schedule.cs
│   └── Notice.cs
└── Forms/
    ├── Login_Form.cs
    └── SignIn_Form.cs
```

### ডাটাবেস টেবিল
- **Users**: ইউজার তথ্য
- **Teachers**: শিক্ষক তথ্য
- **Students**: ছাত্র তথ্য
- **Courses**: কোর্স তথ্য
- **TeacherCourses**: শিক্ষক-কোর্স সম্পর্ক
- **StudentCourses**: ছাত্র-কোর্স সম্পর্ক
- **Schedules**: শিডিউল তথ্য
- **Notices**: নোটিশ তথ্য
- **Attendance**: উপস্থিতি তথ্য

### স্টোরড প্রসিডিউর
- `sp_UserLogin`: ইউজার লগইন
- `sp_GetTeacherCourses`: শিক্ষকের কোর্স
- `sp_GetStudentCourses`: ছাত্রের কোর্স
- `sp_GetSchedules`: শিডিউল
- `sp_GetNotices`: নোটিশ
- `sp_GetAllUsers`: সকল ইউজার
- `sp_GetPendingUsers`: অপেক্ষমান ইউজার

## সাপোর্ট

কোন সমস্যা হলে:
1. Error message কপি করে রাখুন
2. Database connection টেস্ট করুন
3. Visual Studio Restart করুন
4. প্রজেক্ট Clean → Rebuild করুন

## আপডেট লগ

### Version 1.0 (Current)
- ✅ Complete database schema
- ✅ User authentication system
- ✅ Admin approval workflow
- ✅ Teacher course management
- ✅ Student course viewing
- ✅ Schedule management
- ✅ Notice system
- ✅ Modern UI design
- ✅ Error handling
- ✅ Database connection management 