# Clinic Appointment Management System

This project is a web-based clinic appointment management system developed using ASP.NET Web Forms, C#, and SQL Server.

## Project Description

The system is designed to manage basic clinic operations such as departments, patients, doctors, and appointments through a simple web interface.

Users can add, update, delete, and list departments, patients, doctors, and appointments.

## Features

- Department management
- Patient management
- Doctor management
- Appointment management
- Patient and doctor selection for appointments
- Past date prevention
- Doctor appointment conflict control
- Patient appointment conflict control
- Required field validation
- Email format validation
- Delete protection for related records

## Technologies Used

- ASP.NET Web Forms
- C#
- SQL Server
- SQL Server Management Studio
- Visual Studio
- HTML / CSS

## Database

The project uses a SQL Server database named `ClinicDB`.

Main database tables:

- Departments
- Patients
- Doctors
- Appointments

The database script is included in the repository as: `ClinicDB.sql`.


## Appointment Rules

The system includes appointment validation rules:

- A patient and a doctor must be selected before creating an appointment.
- Past dates cannot be used.
- A doctor cannot have another appointment within 30 minutes of an existing appointment.
- A patient cannot have another appointment within 30 minutes of an existing appointment.

## Requirements

- Visual Studio
- .NET Framework 4.8
- SQL Server
- SQL Server Management Studio

## How to Run

## How to Run

1. Clone or download this repository.

2. Open the project in Visual Studio by opening the `ClinicApp.sln` file.

3. Open SQL Server Management Studio and run the `ClinicDB.sql` script to create the database and tables.

4. Check the database connection string in `Web.config`:

`Server=localhost;Database=ClinicDB;Integrated Security=True;`

If your SQL Server name is different, update the `Server` value in the connection string.

5. Build and run the project from Visual Studio.
