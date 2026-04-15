# Bank Client Management System (WinForms)

A robust, multi-window desktop application built using **C# Windows Forms (.NET Framework)**. This application provides a comprehensive administrative interface for managing bank branches, employee records, and complex master-detail relationships for clients and their associated bank accounts. 

## 🏗️ Architecture & UI Design

* **MDI (Multiple Document Interface):** The application utilizes a centralized parent container (`Form1`) with a top-level menu system, allowing users to open and manage multiple functional windows simultaneously without cluttering the desktop.
* **Master-Details Pattern:** Demonstrates complex data entry forms where a single "Master" record (Client demographic data and photo) is saved alongside multiple "Detail" records (various Bank Accounts tied to that client).
* **Stored Procedure Integration:** Specific modules (like the Employee Management form) are optimized to interact with the database using SQL Stored Procedures for secure and efficient CRUD operations.
* **Enterprise Reporting:** Integrated with **SAP Crystal Reports** to generate printable, high-fidelity business reports.

## 📂 Key Modules & Features

### 👥 Client & Account Management (`frmMasterDetails`, `frmShowData`, `frmUpdate`)
* **Comprehensive Profiles:** Capture client details including NID, contact info, address, credit rating, and physical photo uploads via file browsing.
* **Account Tracking:** Add, edit, or delete multiple bank accounts (Savings, Current, etc.) for a single client, tracking initial balances, opening dates, and active status.
* **Data Grid Interactivity:** Real-time data manipulation and deletion directly within `DataGridView` controls.

### 🏢 Administrative Tools (`frmBranch`, `frmAccountType`, `frmEmployee_SP`)
* **Branch Management:** Simple interface to add and remove bank branch locations.
* **Account Configuration:** Define and manage global Account Classes and Account Types.
* **Employee Database:** Manage bank staff names, specific designations, and branch assignments.

### 📊 Reporting Engine (`frmClientReport`, `frmClientAccountSum`)
* **Client Directory Report:** Generates a formatted Crystal Report detailing registered clients.
* **Account Summary Report:** Generates aggregated financial reports summarizing client account balances and active status.

## 🛠️ Technical Stack

* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **UI Components:** Standard WinForms Controls (DataGridView, SplitContainer, BackgroundWorker, PictureBox)
* **Reporting:** SAP Crystal Reports for .NET
* **Database (Implied):** Microsoft SQL Server (ADO.NET / Stored Procedures)

## 🚀 Getting Started

### Prerequisites
* Visual Studio 2019 / 2022 with the **.NET desktop development** workload installed.
* **SAP Crystal Reports, developer version for Microsoft Visual Studio** (Required to view, edit, and compile the `.rpt` files and use the `CrystalReportViewer` control).
* SQL Server (LocalDB or standard instance) configured with the appropriate database schema.

