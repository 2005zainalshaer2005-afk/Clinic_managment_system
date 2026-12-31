# 🏥 Clinic Management System

A Windows desktop application for managing a clinic's patients, doctors, appointments, billing and reports, built with **C# Windows Forms** and **SQLite**.

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.0-512BD4?logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)

<p align="center">
  <img src="clinic-management-system/screenshots/login.png" width="800" alt="Login screen" />
</p>

## ✨ Features

- **Login** with username and password
- **Dashboard** with patient count, today's appointments and total revenue
- **Patients:** register, view, search and delete, including blood type and medical history
- **Doctors:** add, update and delete, with specialization, fee and working days
- **Appointments:** book with patient, doctor, date, time and status
- **Billing:** consultation, lab and medication fees with discounts
- **Reports:** patients, appointments and revenue by date range

## 📸 Screenshots

| Patient Registration | Doctors Management |
|---|---|
| ![Patient](clinic-management-system/screenshots/patient.png) | ![Doctors](clinic-management-system/screenshots/doctors.png) |

| Book Appointment | Reports |
|---|---|
| ![Appointment](clinic-management-system/screenshots/appointment.png) | ![Reports](clinic-management-system/screenshots/reports.png) |

## 🚀 Getting Started

**Requirements:** Windows, Visual Studio with the **.NET desktop development** workload, and the .NET Framework 4.0 targeting pack.

1. Clone the repository.
2. Open `clinic-management-system/spring 2026 saif zain.sln`.
3. Restore NuGet packages (right-click the solution → **Restore NuGet Packages**).
4. Press **F5** to run.

The database file `Clinic.db` is created automatically.

**Demo login:** username `a`, password `1`

## 🔮 Future Work

- Hash passwords and remove the default demo accounts
- Role-based permissions
- Link appointments to patient and doctor IDs

## 👥 Authors

Developed by **Zain Alabdeen Alshaer** and **Saif**.

Contact: [2005zainalshaer2005@gmail.com](mailto:2005zainalshaer2005@gmail.com)
