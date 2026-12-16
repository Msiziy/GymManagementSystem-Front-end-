# UKZN Gym Management System

A desktop-based gym management application developed for **UKZN Sport** to support and streamline day-to-day gym administration. The system brings member administration, staff management, membership plans, payments, training sessions, notifications, complaints and reporting into a centralised Windows desktop application.

The application was developed in **C# using Windows Forms (.NET Framework 4.7.2)**, with **Microsoft SQL Server** for persistent data storage. Its interface uses **Guna.UI2 WinForms controls**, and reporting is implemented with **SAP Crystal Reports**.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Project Information](#project-information)
- [Problem Statement](#problem-statement)
- [Key Features](#key-features)
- [User Roles](#user-roles)
- [Application Screenshots](#application-screenshots)
- [Technology Stack](#technology-stack)
- [Application Structure and Architecture](#application-structure-and-architecture)
- [Database Overview](#database-overview)
- [Reports](#reports)
- [Validation and Error Handling](#validation-and-error-handling)
- [Installation and Setup](#installation-and-setup)
- [Configuration](#configuration)
- [Testing](#testing)
- [Possible Future Enhancements](#possible-future-enhancements)
- [Academic Context and Licence](#academic-context-and-licence)

---

## Project Overview

The **UKZN Gym Management System** is a Windows desktop application developed to assist UKZN Sport with the administration of gym operations. It provides different interfaces for managers, receptionists and trainers, with access to functionality based on the user's role.

The system supports the management of gym members and staff, membership plans, payments, training-session bookings and trainer availability. It also includes complaint management, in-application notifications and reporting facilities.

The application uses a SQL Server database to store and retrieve operational information. Windows Forms provides the user interface, while application forms, validation helpers, ADO.NET components, typed DataSets and TableAdapters support application processing and database interaction.

## Project Information

| Item | Description |
|---|---|
| System Name | UKZN Gym Management System |
| Organisation / Client Context | UKZN Sport |
| Application Type | Windows desktop application |
| Programming Language | C# |
| Framework | .NET Framework 4.7.2 |
| IDE | Visual Studio 2022 |
| User Interface | Windows Forms (WinForms) |
| UI Controls | Guna.UI2 WinForms |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET, typed DataSets and TableAdapters |
| Reporting | SAP Crystal Reports |
| Architecture | Windows Forms client application with application logic and SQL Server data access |

## Problem Statement

Gym administration can involve many interconnected activities, including registering members, maintaining staff records, tracking membership plans, processing payments and coordinating training sessions. When these activities are handled through disconnected or manual processes, the organisation can experience:

- Inconsistent or duplicated records.
- Difficulty retrieving member and staff information.
- Errors when tracking payments and membership status.
- Scheduling conflicts or limited visibility of trainer availability.
- Time-consuming preparation of operational reports.
- Limited communication of notices to members and staff.
- Difficulty monitoring and responding to member complaints.

The UKZN Gym Management System addresses these operational needs through a centralised application that provides role-specific tools for managing gym information and activities.

## Key Features

### 1. Authentication and Account Access

- Login interface for the system's user roles.
- Role selection and role-aware access to application functionality.
- Password visibility controls.
- Password reset interface.
- Logout functionality.
- Prevention of multiple simultaneous application instances.

### 2. Member Management

- Register new gym members.
- Capture personal and contact information.
- Record emergency contact details.
- View member records.
- Search and select member records.
- Update member information.
- Manage member status.
- Support the application's free-plan and paid-plan registration workflows.

### 3. Staff Management

- Register staff members.
- Capture staff contact and personal information.
- Maintain staff records.
- Work with staff roles, including trainers.
- View staff and trainer information.
- Support staff administration through the manager interface.

### 4. Membership Plan Management

- View available membership plans.
- Add membership plans.
- Update plan information.
- Maintain plan type, price and description.
- Support the member registration and payment workflows associated with membership plans.

### 5. Payment Management

- Process member payments.
- Capture payment information and payment type.
- View payment-related records.
- Calculate membership coverage based on payment information.
- Update member membership status in response to payment and coverage information.
- Provide payment reporting through Crystal Reports.

### 6. Training Session Management

- Book training sessions for members.
- Select a trainer and session type.
- Select a session date and time.
- Check trainer availability for a selected date.
- Prevent duplicate member bookings where applicable.
- Calculate session duration.
- View training-session information.
- Support attendance and session monitoring workflows.

### 7. Trainer Availability

- Allow trainers to view available time slots.
- Select availability for daily time slots.
- Save availability selections.
- Make trainer availability available to the session-booking workflow.

### 8. Notifications

- Create notifications from the application.
- Select recipients by group, including members and staff.
- Select individual recipients.
- Search recipient records.
- View previously created notifications.
- Track notification targets and read status through the notification data model.

*The notification functionality described here is in-application functionality; it should not be confused with an external email or SMS gateway.*

### 9. Complaints Management

- View submitted complaints.
- Search complaint records.
- Review complaint details.
- Update complaint status.
- Record a manager response.
- View complaint totals.
- Generate complaint-related reports.

### 10. Reporting and Dashboard

- View dashboard summaries and operational statistics.
- Generate member-related reports.
- Generate payment reports.
- Generate trainer reports.
- Generate session and training-schedule reports.
- Generate complaint reports.
- View reports through Crystal Reports viewer forms.

## User Roles

The application provides role-specific workflows for the following user categories.

### Manager

The manager interface provides administrative functionality, including:

- Dashboard and operational summaries.
- Member management.
- Staff management.
- Membership plan management.
- Payment monitoring.
- Training-session monitoring.
- Complaint management and responses.
- Notification creation.
- Access to system reports.

### Receptionist

The receptionist interface supports front-desk and member administration tasks, including:

- Member registration.
- Member information management.
- Member searches and record viewing.
- Membership and payment workflows.
- Training-session booking.
- Access to relevant notifications and operational information.

### Trainer

The trainer interface supports training-related activities, including:

- Viewing assigned or scheduled sessions.
- Viewing session information.
- Selecting daily availability.
- Managing available time slots through the availability interface.

> Access to individual screens and actions is determined by the application's role-aware navigation and access logic.

## Application Screenshots

### Login

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/28c634ca7df2edec1d002233518c726aa6d7db23/Gym%20Management%20System%20(3)/Gym%20Management%20System/Login.png)

### Manager Dashboard

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/cd287053d8dbca268c688273d7651bd203106d54/ManagerHomePage.png)

### Reports

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/af71cf56cee61df7ceaf56a96f223a585914758a/Reports.png)

### Generated Reports

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/af71cf56cee61df7ceaf56a96f223a585914758a/Generated%20Report.png)

### Notifications

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/af71cf56cee61df7ceaf56a96f223a585914758a/Notification.png)

### Password Reset

![Alt text](https://github.com/Msiziy/GymManagementSystem-Front-end-/blob/af71cf56cee61df7ceaf56a96f223a585914758a/Forgot%20Password.png)



Additional screenshots for receptionist, trainer, member management, payment processing, training sessions, notifications and reports can be added to this section after checking that all displayed names, contact details and records are safe to publish.

## Demo Login Credentials

The UKZN Gym Management System supports three user roles: Manager, Receptionist and Trainer.

For demonstration purposes, dedicated test accounts are provided to allow users to explore the different role-based interfaces.

| User Role | Email | Password |
|---|---|---|
| Manager | mahlangum@ukzn.ac.za | Madoda$Sport |
| Receptionist |  siyandakhethelo5@gmail.com | Siyanda@2005 |
| Trainer | yassenm@gmail.com | Gym@123 |

**Important:**
- These credentials are intended for demonstration purposes only.
- They must be created in the demonstration database before use.
- Each account provides access to functionality associated with its respective role.
- Do not use these accounts or passwords in a production environment.


## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| .NET Framework 4.7.2 | Application runtime and framework |
| Windows Forms | Desktop user interface |
| Guna.UI2 WinForms | UI components and visual controls |
| Microsoft SQL Server | Persistent relational data storage |
| ADO.NET | Database connectivity and data operations |
| Typed DataSets and TableAdapters | Structured data access and database interaction |
| SAP Crystal Reports | Report generation and viewing |
| Visual Studio 2022 | Development environment |

## Application Structure and Architecture

The project is organised as a Windows Forms solution. The forms provide the presentation layer, application event handlers and helper classes implement application behaviour and validation, and ADO.NET components connect the application to SQL Server.

The main responsibilities can be understood as follows:

| Area | Responsibility | Examples |
|---|---|---|
| Presentation | Displays screens and captures user input | LoginForm, RegisterMember, PaymentForm, TrainerDashboard |
| Application Logic | Applies workflows, validation and operational rules | BookTrainingSessions, ValidationHelper, payment and availability logic |
| Data Access | Reads and updates persistent application data | ADO.NET, typed DataSets, TableAdapters, SQL Server |
| Reporting | Prepares and displays report output | Crystal Report definitions and report viewer forms |

This describes the logical responsibilities visible in the supplied project. The supplied source is organised as a Windows Forms project; it should not be described as three separately deployed projects or services.

### Selected Source Files

| File / Form | Responsibility |
|---|---|
| `Program.cs` | Application entry point and single-instance handling |
| `LoginForm.cs` | User login |
| `ResetPasswordForm.cs` | Password reset interface |
| `RegisterMember.cs` | Member registration |
| `UpdateMemberDetails.cs` | Updating member information |
| `RegisterStaff.cs` | Staff registration |
| `MembershipPlan.cs` | Membership plan management |
| `PaymentForm.cs` | Payment processing and membership status updates |
| `BookTrainingSessions.cs` | Training-session booking |
| `TrainerChooseAvailability.cs` | Trainer availability selection |
| `TrainerViewSessions.cs` | Trainer session viewing |
| `NotifyMembers.cs` | In-application notification creation and recipient selection |
| `Complaints.cs` | Complaint administration |
| `ValidationHelper.cs` | Reusable input validation |
| `GroupWst23DataSet.xsd` | Typed DataSet schema |

The project also contains Windows Forms designer files (`.Designer.cs`), resource files (`.resx`), Crystal Reports definitions (`.rpt`) and report viewer forms.

## Database Overview

The application connects to a Microsoft SQL Server database. The supplied typed DataSet schema identifies the following main data areas:

| Table / Data Area | Purpose |
|---|---|
| `Member` | Member identity, contact details, address, emergency contact details, join date and status |
| `Membership` | Membership plan type, price and description |
| `Staff` | Staff identity, contact details, role, specialisation and status |
| `Time_Slot` | Available training time slots and start/end times |
| `Training_Session` | Training-session information and associated staff/member data |
| `FreePlanRegisterTable` | Registration/check-in information for the free-plan workflow |
| `Payment` | Payment date, balance, duration and payment type |
| `Login` | User login name, password and role information |
| `LoginJoin` | Login information combined with staff details |
| `ArchiveMember` | Archived member records |
| `ArchiveStaff` | Archived staff records |

The application code also uses notification and complaint-related database operations.

**Important:** The typed DataSet schema describes the application's data structures; it is not a complete database deployment script. A working installation requires access to a compatible SQL Server database with the required tables, relationships, data and permissions.

## Reports

The project includes SAP Crystal Reports definitions and viewer forms for several reporting areas.

| Report | Purpose |
|---|---|
| Member Report | Presents member information and related membership details |
| Payment Report | Presents payment-related records |
| Trainer Report | Presents trainer-related information |
| Session Report | Presents training-session information |
| Training Schedule Report | Presents training schedule information |
| Gym Session Schedule Report | Presents gym session schedule information |
| Complaint Report | Supports complaint reporting |

The corresponding `.rpt` report definitions and viewer forms are included in the Visual Studio project.

## Validation and Error Handling

The application includes validation and error-handling logic in its forms and helper classes.

Examples include:

- Required-field checks.
- Name and alphabetic-character validation.
- Email validation.
- Telephone and phone-number validation.
- Member and staff ID validation.
- Postal-code validation.
- Date-of-birth and minimum-age validation.
- Future-date validation.
- Numeric-only input checks.
- Combo-box selection validation.
- Duplicate booking checks.
- Trainer availability checks.
- Exception handling around application and database operations.

The `ValidationHelper.cs` class centralises several reusable validation methods.

## Installation and Setup

### Prerequisites

Before building the application, prepare the following:

- Windows operating system.
- Visual Studio 2022 with the .NET desktop development workload.
- .NET Framework 4.7.2 targeting/developer pack.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), or another SQL Server administration tool.
- SAP Crystal Reports for Visual Studio and a compatible Crystal Reports runtime.
- The project's required NuGet packages and referenced libraries.

### 1. Clone the Repository

```bash
git clone <REPOSITORY_URL>
```

Alternatively, download the repository as a ZIP file and extract it.

### 2. Open the Solution

1. Open Visual Studio 2022.
2. Select **Open a project or solution**.
3. Locate and open `Gym Management System.sln`.
4. Allow Visual Studio to restore the required NuGet packages.

### 3. Configure the Database

1. Prepare a SQL Server database containing the tables and data required by the application.
2. Obtain the correct database connection details from the database administrator or project team.
3. Configure the application's connection string using a local configuration or another secure configuration method.
4. Confirm that the configured SQL Server account has the permissions required by the application.

Do not commit database usernames, passwords, private server addresses or other secrets to a public repository.

### 4. Configure Crystal Reports

Install the SAP Crystal Reports components and runtime version compatible with the project's CrystalDecisions references and target architecture.

The project references CrystalDecisions assemblies in the 13.x series. Make sure the runtime architecture (32-bit or 64-bit) matches the application build configuration and installed dependencies.

### 5. Build and Run

1. In Visual Studio, restore NuGet packages if prompted.
2. Select the appropriate build configuration.
3. Select **Build → Build Solution**.
4. Resolve any missing-reference or configuration errors.
5. Run the application using **Start** or **F5**.

A successful build alone does not guarantee that database-backed features or Crystal Reports will work; the database and reporting prerequisites must also be configured.

## Configuration and Security Notes

This repository is intended to demonstrate an academic software project. Before making the source code public:

- Remove database credentials and private connection details from `App.config` and `Properties/Settings.settings`.
- Use a local configuration file, environment-specific configuration or another secure secret-management approach.
- Ensure local configuration files containing secrets are excluded through `.gitignore`.
- Do not publish real staff, member or test-user passwords.
- Do not publish screenshots containing identifiable member information, personal contact details or private records.
- Use anonymised demonstration data when capturing screenshots.
- If credentials have already been pushed to a remote repository, rotate or revoke them. Removing them from the latest commit does not remove them from the repository's Git history.

No working login credentials are published in this README. A user setting up the application must use authorised accounts configured for their own database environment.

## Testing

The main workflows to verify when setting up or evaluating the application include:

| Area | Suggested verification |
|---|---|
| Authentication | Valid and invalid login attempts; role-specific access |
| Member Management | Registration, search, viewing and updating member details |
| Staff Management | Staff registration and staff record management |
| Membership Plans | Viewing, adding and updating plans |
| Payments | Payment processing and membership status updates |
| Training Sessions | Booking validation, duplicate booking checks and trainer availability |
| Trainer Availability | Saving and retrieving availability selections |
| Notifications | Recipient selection, notification creation and notification history |
| Complaints | Viewing complaints and updating response/status |
| Reporting | Opening and generating the available Crystal Reports |
| Input Validation | Required fields, invalid formats and date validation |

The project description supplied for this README states that the major workflows were tested. The checklist above provides a practical set of areas to re-test when configuring the application in another environment.

## Possible Future Enhancements

Potential improvements that could extend the system include:

- Email and SMS notifications.
- Automated appointment and membership-expiry reminders.
- Online member self-service portal.
- Mobile application integration.
- Online payment gateway integration.
- More detailed analytics and management dashboards.
- Automated database backup and recovery workflows.
- Improved deployment and configuration documentation.
- Expanded automated unit and integration test coverage.

## Academic Context and Licence

This project was developed as part of the **Applied Systems Analysis (ISTN3AS)** module at the **University of KwaZulu-Natal (UKZN)** for academic purposes.

Unless a separate licence is added to this repository, the project should be treated as an academic project without an explicitly granted open-source licence. Please contact the project authors before reusing or redistributing the source code.

---

**UKZN Gym Management System**  
Developed for UKZN Sport as an academic software development project.
