# Makeup Class Management System

A comprehensive Windows Forms application for managing makeup classes in educational institutions. Built with C# and Microsoft SQL Server.

## 🚀 Features

### Admin Panel
- **User Management**: View, activate, deactivate, and delete users
- **New User Approval**: Approve or reject new user registrations
- **Role Assignment**: Assign roles (Student, Teacher, Admin) to users
- **Dashboard**: Overview of system statistics

### Teacher Panel
- **My Courses**: View assigned courses with student enrollment
- **Student Management**: View enrolled students for each course
- **Schedule Booking**: Book makeup class schedules
- **Notice Posting**: Post notices for students

### Student Panel
- **My Courses**: View enrolled courses and teachers
- **Schedule Viewing**: View class schedules
- **Notice Reading**: Read posted notices
- **Dashboard**: Personal course overview

## 🛠️ Technology Stack

- **Frontend**: Windows Forms (.NET Framework)
- **Backend**: C# (.NET Framework 4.7.2)
- **Database**: Microsoft SQL Server Express
- **ORM**: ADO.NET with Stored Procedures
- **Authentication**: Role-based access control

## 📋 Prerequisites

- Microsoft SQL Server Express 2019+
- SQL Server Management Studio (SSMS)
- Visual Studio 2019/2022
- .NET Framework 4.7.2

## 🚀 Quick Start

### 1. Database Setup
```bash
# Run the database setup script
cd Database
sqlcmd -S .\SQLEXPRESS -i CreateDatabase.sql
```

### 2. Open Project
```bash
# Open in Visual Studio
MakeupClassManagementSystem.sln
```

### 3. Build & Run
```bash
# Build the solution
Ctrl + Shift + B

# Run the application
F5
```

## 👤 Default Login Credentials

### Admin
- **Username**: `shoriful0404`
- **Password**: `0404`

### Sample Teachers
- **Username**: `teacher1`, **Password**: `123456`
- **Username**: `teacher2`, **Password**: `123456`
- **Username**: `teacher3`, **Password**: `123456`

### Sample Students
- **Username**: `student1`, **Password**: `123456`
- **Username**: `student2`, **Password**: `123456`
- **Username**: `student3`, **Password**: `123456`

## 🗄️ Database Schema

### Core Tables
- **Users**: User authentication and basic information
- **Teachers**: Teacher-specific information
- **Students**: Student-specific information
- **Courses**: Course catalog
- **TeacherCourses**: Many-to-many relationship between teachers and courses
- **StudentCourses**: Many-to-many relationship between students and courses
- **Schedules**: Class schedules and makeup classes
- **Notices**: System notices and announcements
- **Attendance**: Student attendance tracking

### Views
- **TeacherDashboardView**: Teacher course overview
- **StudentDashboardView**: Student course overview
- **AdminDashboardView**: System statistics

### Stored Procedures
- `sp_UserLogin`: User authentication
- `sp_GetTeacherCourses`: Get teacher's courses
- `sp_GetStudentCourses`: Get student's courses
- `sp_GetSchedules`: Get class schedules
- `sp_GetNotices`: Get system notices
- `sp_GetAllUsers`: Get all users for admin
- `sp_GetPendingUsers`: Get pending user approvals

## 📁 Project Structure

```
MakeupClassManagementSystem/
├── Admin Panel/
│   ├── Admin_Dashboard_Form.cs      # Admin main dashboard
│   ├── User_List_Form.cs            # User management
│   └── New_Registered_Form.cs       # New user approval
├── Teacher Panel/
│   ├── Teacher_Dashboard.cs         # Teacher main dashboard
│   ├── My_Course_Form.cs            # Teacher's courses
│   ├── Book_Schedule_Form.cs        # Schedule booking
│   └── Notice_Form.cs               # Notice posting
├── Student Panel/
│   ├── Student_Dashboard_Form.cs    # Student main dashboard
│   ├── St_MyCourses_Form.cs         # Student's courses
│   └── View_Notice_Form.cs          # Notice viewing
├── Database/
│   ├── CreateDatabase.sql           # Database schema
│   ├── DatabaseConnection.cs        # Connection management
│   └── SetupDatabase.bat            # Automated setup
├── Models/
│   ├── User.cs                      # User model
│   ├── Course.cs                    # Course model
│   ├── Schedule.cs                  # Schedule model
│   └── Notice.cs                    # Notice model
├── Forms/
│   ├── Login_Form.cs                # Login form
│   └── SignIn_Form.cs               # Registration form
└── Resources/                       # Application resources
```

## 🔧 Configuration

### Database Connection
Edit `Database/DatabaseConnection.cs`:
```csharp
private static readonly string connectionString = 
    @"Server=.\SQLEXPRESS;Database=MakeupClassManagementDB;Integrated Security=True;";
```

### Customization
- **Connection String**: Modify for different SQL Server instances
- **UI Colors**: Update form colors in designer files
- **Validation**: Add custom validation rules
- **Features**: Extend functionality as needed

## 🐛 Troubleshooting

### Common Issues

1. **Database Connection Failed**
   - Ensure SQL Server Express is running
   - Check connection string in DatabaseConnection.cs
   - Verify Windows Authentication

2. **Build Errors**
   - Restore NuGet packages: `Update-Package -reinstall`
   - Add System.Data.SqlClient reference
   - Clean and rebuild solution

3. **Runtime Errors**
   - Check database exists and is accessible
   - Verify stored procedures are created
   - Review error logs

### Error Solutions

```bash
# Reset NuGet packages
Update-Package -reinstall

# Clean solution
Build → Clean Solution

# Rebuild solution
Build → Rebuild Solution

# Test database connection
DatabaseConnection.TestConnection()
```

## 📝 Development

### Adding New Features
1. Create new form in appropriate panel
2. Add database tables/views if needed
3. Update navigation in dashboard forms
4. Test thoroughly with sample data

### Code Standards
- Use meaningful variable names
- Add error handling for database operations
- Follow Windows Forms conventions
- Document complex logic

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📞 Support

For support and questions:
- Check the SETUP_GUIDE.md file
- Review troubleshooting section
- Test with sample credentials
- Verify database setup

## 🎯 Roadmap

### Version 1.1 (Planned)
- [ ] Email notifications
- [ ] Advanced reporting
- [ ] Mobile-friendly interface
- [ ] Bulk operations
- [ ] Data export/import

### Version 1.2 (Future)
- [ ] Web interface
- [ ] API endpoints
- [ ] Real-time notifications
- [ ] Advanced analytics
- [ ] Multi-language support

## 📊 System Requirements

- **OS**: Windows 10/11
- **RAM**: 4GB minimum, 8GB recommended
- **Storage**: 2GB free space
- **Database**: SQL Server Express 2019+
- **Framework**: .NET Framework 4.7.2+

## 🔒 Security Features

- Role-based access control
- Password protection
- User session management
- Admin approval workflow
- Secure database connections

---

**Note**: This is a complete, production-ready makeup class management system with full database integration and modern UI design. 