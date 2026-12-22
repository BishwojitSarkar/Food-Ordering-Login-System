# Food Ordering Login System

A Windows Forms login system written in C# with Microsoft SQL Server.
Lab 09 exercise for CSC 2210, Object Oriented Programming 2.

**Student ID:** 24-58515-2

## Features

- Three roles: Admin, Customer and Restaurant Owner
- Salted password hashing (PBKDF2)
- Registration with validation and duplicate username/email checks
- Customers are active immediately; owners wait for admin approval
- Login button is disabled after 3 failed attempts
- Parameterized SQL queries in a repository class
- Abstract `User` class with a polymorphic dashboard for each role
- Admin screen with search, role filter, approve and suspend
- SQL injection demonstration

## Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack
- SQL Server (Express is enough) and SQL Server Management Studio

## Setup

1. Clone or download this repository.
2. Run `Database.sql` in SQL Server Management Studio. It creates the database `Lab09_24-58515-2`.
3. Open `Lab09.sln` in Visual Studio.
4. If your server is not `.\SQLEXPRESS`, change the connection string in `UserRepository.cs`.
5. Restore NuGet packages, then press **F5**.

## Sample accounts

These are for local testing only.

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin@123` |
| Customer | `customer1` | `Cust@123` |
| Owner | `owner1` | `Owner@123` |

## Project files

| File | Purpose |
|---|---|
| `Database.sql` | Table, constraints and sample users |
| `Program.cs` | Entry point and UI helper |
| `Users.cs` | User classes and session |
| `PasswordHelper.cs` | Password hashing and checking |
| `UserRepository.cs` | Database queries |
| `LoginForm.cs` | Login screen |
| `RegisterForm.cs` | Registration screen |
| `Dashboards.cs` | Role dashboards and admin screen |
| `UnsafeLoginForm.cs` | Vulnerable login for the demo |

## SQL injection demo

Enter `' OR 1=1 --` as the username with any password.
The **unsafe** form lets you in, while the real login rejects it.

> **Warning:** `UnsafeLoginForm.cs` is intentionally vulnerable. It is for learning only. Never use it in a real application.
