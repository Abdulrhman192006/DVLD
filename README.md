## 📌 Quick Navigation

[⚙️ Project Setup & Installation](#project-setup)

# DVLD – Driving & Vehicle License Department Management System

A desktop-based management system developed to simulate the operations of a Driving & Vehicle License Department. The system manages people, users, applications, driving tests, and different license-related services through a structured and maintainable architecture.

## Overview

The DVLD Management System is built to manage the main operations involved in issuing and maintaining driving licenses. It provides an organized workflow for handling applicants, processing license applications, scheduling tests, recording results, and managing issued licenses.

The project focuses not only on implementing functional requirements, but also on applying software engineering principles such as separation of concerns, object-oriented programming, reusable components, and database integrity.

## Technologies & Tools

- **Programming Language:** C#
- **Framework:** .NET Framework 4.7.2
- **User Interface:** Windows Forms
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET
- **UI Components:** Guna UI2
- **IDE:** Visual Studio 2022
- **Architecture:** Three-Tier Architecture

## Architecture & Design

The application follows a **Three-Tier Architecture**, separating the system into three main layers:

- **Presentation Layer:** Responsible for the user interface and user interactions.
- **Business Logic Layer:** Handles business rules, validation, and application logic.
- **Data Access Layer:** Responsible for communicating with the SQL Server database using ADO.NET.

The project applies several object-oriented programming concepts and design principles:

- Encapsulation, Inheritance, Abstraction, and Composition.
- Separation of Concerns (SoC).
- Code reusability and maintainability.
- Reusable User Controls to reduce code duplication.
- Events and Delegates for communication between User Controls and Forms.

## Main Features

### 1. People & Users Management

- Add, update, delete, search, and view people records.
- Manage system users and their associated person records.
- Maintain the relationship between users and people, ensuring that a person cannot be associated with multiple user accounts.
- Enable or disable user accounts through the `IsActive` status.
- Prevent inactive users from logging into the system.
- Track the currently logged-in user through a Current User context.

### 2. User Authentication

- User login with credential validation.
- Password hashing.
- Remember Me functionality.
- Current User information available across different parts of the application.
- Input validation and handling of unexpected scenarios.

### 3. Applications Management

- Manage applications and their different types.
- Handle application statuses and fees.
- Apply business rules that control application workflows.
- Associate applications with the relevant applicants and license services.

### 4. Driving License Management

The system supports several license-related operations, including:

- Issue a License for the First Time.
- Renew a License.
- Replace a Lost License.
- Replace a Damaged License.
- Issue an International Driving License.
- View License Details and History.
- Detain and Release Licenses.

The system also supports different license classes and their associated requirements.

### 5. Driving Tests & Appointments

The system manages three types of driving tests:

- **Vision Test**
- **Written Test**
- **Practical Test**

Implemented business rules include:

- An applicant must pass the Vision Test before proceeding to the Written Test.
- An applicant must pass both the Vision and Written Tests before proceeding to the Practical Test.
- Test availability is controlled according to the applicant's progress and previous results.
- Manage Test Appointments, including viewing previous appointments and scheduling new ones.
- Record test results through the Take Test workflow.
- Support Retake Tests according to the system's business rules:
  - Retakes are allowed only when the applicant fails.
  - A Retake Test Application is created when required.
  - Applicants who have already passed a test cannot retake it.

### 6. Reusable Components & User Controls

- Develop reusable User Controls used across multiple forms.
- Create reusable controls for searching and filtering people and licenses.
- Use Events and Delegates to communicate between User Controls and their parent Forms.
- Reduce duplicated UI and event-handling code.

## Database & Data Access

The application uses **Microsoft SQL Server** as its relational database and **ADO.NET** for database operations.

The Data Access Layer handles communication with the database through SQL queries and ADO.NET components.

Implemented database operations include:

- CRUD operations (Create, Read, Update, Delete).
- SQL queries for retrieving and managing application data.
- Parameterized queries for handling user input.
- Database relationships and constraints to help maintain data integrity.

The database connection settings are stored in the startup application's `App.config` file, allowing the connection string to be configured without hardcoding it throughout the Data Access Layer.

<a id="project-setup"></a>
## ⚙️ Project Setup

## Getting started with setting up the project to run it 

### Prerequisites

Before running the project, make sure you have:

- Visual Studio 2022.
- .NET Framework 4.7.2 Developer Pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS).

## And make sure you run the Visual Studio first time with run as administrator!

### 1. Clone the Repository

```bash
git clone https://github.com/Abdulrhman192006/DVLD.git
```

### 2. Restore the Database

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Right-click **Databases** and select **Restore Database**.
4. Select **Device** as the backup source.
5. Browse to the `.bak` file inside the `DVLD_Database_Backup` folder.
6. Restore the database using the expected database name: `DVLD`.

### 3. Configure the Database Connection

Open the `App.config` file in the **DVLD Project** (Presentation Layer).

Update the connection string to match your SQL Server instance and authentication method.

Example using Windows Authentication:

```xml
<connectionStrings>
    <add name="DVLD"
         connectionString="Server=.;Database=DVLD;Integrated Security=True;"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Example using SQL Server Authentication:

```xml
<connectionStrings>
    <add name="DVLD"
         connectionString="Server=.;Database=DVLD;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

Replace the server name and credentials with your own SQL Server settings.

### 4. Run the Application

1. Open the solution in Visual Studio note that (you have to run the Visual Studio as administrator so no error occurs during building the program)
2. Make sure the `DVLD Project` is configured as the Startup Project.
3. Build the solution.
4. Run the application.



## Source Code

[GitHub Repository](https://github.com/Abdulrhman192006/DVLD)
