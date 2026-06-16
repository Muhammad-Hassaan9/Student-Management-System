# 🎓 Student Management System

<p align="center">
  <img src="https://img.shields.io/badge/C%23-.NET-blue" />
  <img src="https://img.shields.io/badge/Framework-Windows%20Forms-green" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-red" />
  <img src="https://img.shields.io/badge/IDE-Visual%20Studio-purple" />
</p>

## 📖 Overview

Student Management System is a desktop application developed using **C# .NET Windows Forms** and **SQL Server**. The project was developed as part of a Software Engineering assignment and provides a complete solution for managing student records, fees, results, and user accounts.

## ✨ Features

### 🔐 Authentication System
- User Registration
- User Login
- Username Validation
- Email Validation
- Password Confirmation
- Account Management

### ⚙️ Account Settings
- Update Full Name
- Update Username
- Update Email Address
- Change Password

### 👨‍🎓 Student Management
- Add Student Information
- Search Student Records
- Update Existing Records
- Registration Number Support

### 💰 Fee Management System
- Tuition Fee Management
- Lab Fee Management
- Library Fee Management
- Transport Fee Management
- Discount Calculation
- Tax Calculation
- Grand Total Calculation
- Search / Insert / Update Records

### 📊 Marks Management System
- Support for 5 Subjects
- Percentage Calculation
- Grade Generation
- Remarks Generation
- Search / Insert / Update Results

### 📝 Built-in Notepad
- New, Open, Save, Save As
- Cut, Copy, Paste
- Font Customization
- Color Customization
- Word Wrap
- Status Strip

## 🛠 Technologies Used

| Technology | Purpose |
|------------|----------|
| C# | Application Development |
| Windows Forms | User Interface |
| SQL Server | Database |
| SSMS | Database Management |
| ADO.NET | Database Connectivity |
| Visual Studio | Development Environment |

## 🗄 Database Structure

Database Name:

```sql
StudentManagementDB
```

Tables:

- Users
- Students
- StudentFees
- StudentMarks

## ⚙️ Installation Guide

### Clone Repository

```bash
git clone https://github.com/Muhammad-Hassaan9/Student-Management-System.git
```

### Install Requirements

- Visual Studio
- SQL Server
- SQL Server Management Studio (SSMS)

### Create Database

```sql
CREATE DATABASE StudentManagementDB;
GO
```

### Create Tables

Run all scripts from:

```text
SQL Scripts/
```

### Configure Connection String

Update the connection string according to your SQL Server instance.

## ▶ Running From Source Code

1. Open solution in Visual Studio.
2. Build Solution.
3. Press F5.

## 💻 Running Executable Version

Navigate to:

```text
Release/
```

Run:

```text
StudentManagementSystem.exe
```

Requirements:

- SQL Server Installed
- Database Created
- Tables Created
- Correct Connection String

## 🎯 Learning Outcomes

- Database Design
- CRUD Operations
- SQL Queries
- ADO.NET
- Windows Forms Development
- Exception Handling
- Debugging
- Problem Solving

## 🚀 Future Enhancements

- Attendance Management
- PDF Reports
- Backup & Restore
- Dashboard Analytics
- Email Notifications
- Improved Security

## 👨‍💻 Developer

**Muhammad Hassaan**

GitHub:
https://github.com/Muhammad-Hassaan9

## 📄 License

This project is developed for educational and learning purposes.
