# IQ Test App

A comprehensive IQ testing application built with C# WinForms and SQL Server, featuring secure user authentication, multiple question types, and professional result reporting.

## Features

### 🎯 Core Functionality
- **Multiple Question Types**: MCQ, True/False, and Figure Questions
- **Timed Tests**: Configurable test durations (20 or 40 minutes)
- **Grade-based Scoring**: A, B, C, D grading system with clear criteria
- **Professional PDF Reports**: Downloadable test results with logo and comprehensive scoring

### 🔐 Security & Authentication
- **Secure Password Hashing**: SHA-256 with random salt using BouncyCastle
- **Account Lockout Protection**: 15-minute lockout after 5 failed attempts
- **Password Validation**: Enforces strong password requirements
- **Email Uniqueness**: Prevents duplicate account registrations

### 🎨 User Experience
- **Modern UI Design**: Gradient backgrounds, rounded buttons, and consistent theming
- **Intuitive Navigation**: Click-to-home functionality on all forms
- **Exit Confirmation**: Prevents accidental data loss during tests
- **Responsive Layout**: DPI-aware design for different screen resolutions

### 📊 Test Management
- **Business Rules Enforcement**:
  - 1-hour cooldown between tests
  - Maximum 3 tests per day
  - Age restrictions (13-19 years)
- **Test History**: View all previous test results with scores and grades
- **Session Management**: Proper quiz state handling and timer management

## Architecture

The application follows SOLID principles with a clean, layered architecture:

```
├── Models/           # Data models (User, Question, Result)
├── Repositories/     # Data access layer with interfaces
├── Services/         # Business logic layer
├── Forms/           # UI layer (WinForms)
├── Utils/           # Utility classes and helpers
└── Data/            # Database configuration
```

### Key Components

- **UserSession**: Static class for managing current user state
- **QuizTimerManager**: Singleton pattern for test timing
- **UITheme**: Centralized theming and styling utilities
- **ThemedForm**: Base class for consistent form appearance

## Technology Stack

- **Framework**: .NET Framework 4.7.2
- **UI**: Windows Forms (WinForms)
- **Database**: SQL Server
- **PDF Generation**: iTextSharp
- **Cryptography**: BouncyCastle
- **Architecture Pattern**: Repository Pattern with Dependency Injection

## Setup Instructions

### Prerequisites
- Visual Studio 2017 or later
- SQL Server (Express or full version)
- .NET Framework 4.7.2

### Database Setup
1. Run the `setup_database.sql` script in SQL Server Management Studio
2. Update the connection string in `App.config` if needed

### Building the Application
1. Clone the repository:
   ```bash
   git clone https://github.com/SuMyatNoe148/IQTestApp.git
   ```
2. Open `IQTestApp.sln` in Visual Studio
3. Restore NuGet packages (if needed)
4. Build the solution (Release configuration)

### Running the Application
- Execute `IQTestApp.exe` from the `bin/Release` folder
- Or run directly from Visual Studio

## Usage Guide

### 1. Registration & Login
- Click "Sign Up" to create a new account
- Enter name, email, password, and age (13-19 years)
- Login with your credentials

### 2. Taking a Test
- Click "Start Test" from the home screen
- Choose test duration (20 or 40 minutes)
- Answer questions before time runs out
- Navigate between questions using "Next" button

### 3. Viewing Results
- See your grade (A, B, C, D) immediately after completion
- Download PDF report with detailed results
- View test history in the "History" section

### 4. Account Management
- Update profile information in "Settings"
- Change password with current password verification
- View application information in "About"

## Scoring System

### Grade Criteria (20-minute test):
- **A**: Greater than 15 correct answers
- **B**: Between 11 and 15 correct answers
- **C**: Between 6 and 10 correct answers
- **D**: Less than 6 correct answers

### Grade Criteria (40-minute test):
- **A**: Greater than 30 correct answers
- **B**: Between 21 and 30 correct answers
- **C**: Between 11 and 20 correct answers
- **D**: Less than 11 correct answers

## Security Features

- **Password Hashing**: SHA-256 with random salt
- **Login Attempt Tracking**: Locks account after 5 failed attempts
- **Session Management**: Secure user session handling
- **Input Validation**: Comprehensive validation for all user inputs
- **SQL Injection Protection**: Parameterized queries throughout

## Recent Improvements

### UI/UX Enhancements (Latest Version)
- ✅ Removed "Est. IQ" display - simplified to Grade-only system
- ✅ Added professional logo to About form and PDF exports
- ✅ Improved PDF layout with cleaner formatting
- ✅ Fixed all UI clipping and layout issues
- ✅ Enhanced navigation with clickable home icons
- ✅ Added exit confirmations to prevent accidental data loss

### Technical Improvements
- ✅ Fixed compilation errors for .NET Framework 4.7.2 compatibility
- ✅ Replaced C# 8+ features with compatible alternatives
- ✅ Improved error handling and user feedback
- ✅ Enhanced database schema consistency

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is for educational purposes. Please ensure compliance with any applicable licenses for third-party dependencies.

## Support

For issues or questions, please create an issue in the GitHub repository.

---

**Version**: 2.0  
**Last Updated**: June 2026  
**Developer**: Su Myat Noe
