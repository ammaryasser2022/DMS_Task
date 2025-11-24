# DMS_Task Solution

## Project Overview
This project is a **Clinic Management System** built using **ASP.NET MVC** with a layered architecture (DAL, BLL, and Web Project). It allows managing clinics, doctors, their schedules, and patient appointments.

## Tasks Implemented

### 1. ERD Diagram
- Designed an **ERD (Entity Relationship Diagram)** representing the clinic structure.
- Relationships:
  - Clinic has multiple **Doctors**.
  - Each doctor has their own **Schedule**.
  - Example: Doctor Ahmed works from 4:00 PM to 8:00 PM every day except Friday.

### 2. Secretary Page
- A page for the **Secretary** to manage patient appointments:
  - Add new **Patient Bio Data** (Name, Birth Date, etc.)
  - Choose **Doctor** and **Date** of appointment.
  - Select **Available Time Slots** based on doctor's schedule.
  - Default **Visit Length**: 30 minutes.
  - Save appointments to the database and display them in a **Grid View**.

### 3. Doctor Management
- Add, and view **Doctors**.
- Assign each doctor to a **Clinic**.
- Set up **Doctor Schedules** (working days and hours).

### 4. Clinic Management
- Add **Clinics**.
- Each clinic can have multiple doctors.

### 5. Schedule Management
- Add,  and view **Doctor Schedules**.
- Dynamic calculation of available time slots based on existing appointments.
- Validation to prevent overlapping schedules.

### 6. Additional Features
- Validation for appointment conflicts.
- Clean and user-friendly UI for managing clinics, doctors, schedules, and appointments.

## Architecture
- **DAL**: Handles database operations using Entity Framework.
- **BLL**: Contains business logic and rules.
- **DMS_Task (Web Project)**: ASP.NET MVC application for the frontend.

## How to Run
1. Open the solution in **Visual Studio**.
2. Restore NuGet packages.
3. Build the solution.
4. Run `DMS_Task` project to start the application.