@echo off
echo ========================================
echo Makeup Class Management System
echo Database Setup Script
echo ========================================
echo.

echo Checking SQL Server connection...
sqlcmd -S .\SQLEXPRESS -Q "SELECT @@VERSION" >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: Cannot connect to SQL Server Express
    echo Please ensure SQL Server Express is installed and running
    echo.
    echo To start SQL Server Express:
    echo 1. Open SQL Server Configuration Manager
    echo 2. Go to SQL Server Services
    echo 3. Start "SQL Server (SQLEXPRESS)"
    echo.
    pause
    exit /b 1
)

echo SQL Server connection successful!
echo.

echo Creating database and tables...
sqlcmd -S .\SQLEXPRESS -i CreateDatabase.sql
if %errorlevel% neq 0 (
    echo ERROR: Failed to create database
    echo Please check the CreateDatabase.sql file
    pause
    exit /b 1
)

echo.
echo ========================================
echo Database setup completed successfully!
echo ========================================
echo.
echo Default login credentials:
echo.
echo Admin:
echo   Username: shoriful0404
echo   Password: 0404
echo.
echo Teachers:
echo   Username: teacher1, teacher2, teacher3
echo   Password: 123456
echo.
echo Students:
echo   Username: student1, student2, student3
echo   Password: 123456
echo.
echo You can now run the application in Visual Studio
echo.
pause 