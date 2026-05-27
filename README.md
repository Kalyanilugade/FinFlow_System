# FinFlow System

A modern and responsive **Personal Finance Management System** built using **ASP.NET Core Web API** and **Angular 17**.
FinFlow helps users manage their financial activities including **Income**, **Expenses**, and **Financial Analytics Dashboard** with secure authentication and interactive charts.

---

# 🚀 Features

# 🔐 Authentication Module

Users can:

* Register Account
* Login Securely
* Access Protected Routes
* Use JWT Authentication
* Stay Logged In Using Token

### Features

* JWT Token Authentication
* Angular Route Guards
* HTTP Interceptor
* Secure API Communication

---

# 💰 Income Module

Users can:

* Add Income
* View Income List
* Delete Income
* Track Earnings

### Example Income Sources

* Salary
* Freelancing
* Bonus
* Investments

---

# 💸 Expense Module

Users can:

* Add Expense
* View Expense List
* Delete Expense
* Categorize Expenses

### Example Categories

* Food
* Shopping
* Travel
* Bills
* Entertainment

---

# 📊 Dashboard Module

The Dashboard provides complete financial analytics and overview.

### Dashboard Features

✅ Total Income Card
✅ Total Expense Card
✅ Current Balance Card
✅ Pie Chart Analytics
✅ Bar Graph Comparison
✅ Recent Transactions
✅ Quick Navigation Buttons
✅ Real-Time Financial Summary

---

# 📈 Charts & Analytics

FinFlow includes interactive financial charts using:

* Chart.js
* ng2-charts

### Implemented Charts

* Pie Chart
* Bar Graph

### Analytics

* Income vs Expense Comparison
* Financial Overview
* Expense Analysis

---

# 🛠️ Tech Stack

# Frontend

* Angular 17
* TypeScript
* Bootstrap 5
* Chart.js
* ng2-charts
* HTML5
* CSS3

---

# Backend

* ASP.NET Core Web API
* Entity Framework Core
* LINQ
* SQL Server
* JWT Authentication

---

# 🏗️ Architecture

FinFlow follows **Clean Architecture**.

```txt id="n2l4e4"
FinFlow_Sln
│
├── FinFlow.API
│
├── FinFlow.Application
│
├── FinFlow.Domain
│
├── FinFlow.Infrastructure
│
└── FinFlow_Frontend
```

---

# 📁 Backend Structure

```txt id="l3y7t5"
FinFlow.API
│
├── Controllers
│   ├── AuthController
│   ├── IncomeController
│   ├── ExpenseController
│   └── DashboardController
│
├── Middleware
│
└── Program.cs
```

---

# 📁 Frontend Structure

```txt id="j6h8w2"
src/app
│
├── core
│   ├── guards
│   ├── interceptors
│   └── services
│
├── features
│   ├── auth
│   ├── income
│   ├── expense
│   └── dashboard
│
├── app.routes.ts
└── app.config.ts
```

---

# ⚙️ Backend Setup

# 1️⃣ Clone Repository

```bash id="n8t5c9"
git clone <repository-url>
```

---

# 2️⃣ Open Solution

Open:

```txt id="b4g7q1"
FinFlow_Sln.sln
```

in Visual Studio.

---

# 3️⃣ Configure Database

Update connection string in:

```txt id="t1p9w8"
appsettings.json
```

```json id="z5x2n4"
"ConnectionStrings": {
  "DefaultConnection":
  "Server=.;Database=FinFlowDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

---

# 4️⃣ Run Migration

```bash id="m2v8k6"
Add-Migration InitialCreate
```

```bash id="g9s3p7"
Update-Database
```

---

# 5️⃣ Run Backend

```bash id="r5k2x1"
dotnet run
```

Backend API runs on:

```txt id="h8d4n6"
https://localhost:44338
```

---

# ⚙️ Frontend Setup

# 1️⃣ Navigate To Frontend

```bash id="y3t7p1"
cd FinFlow_Frontend
```

---

# 2️⃣ Install Packages

```bash id="d4w8m2"
npm install
```

---

# 3️⃣ Install Charts

```bash id="p8s2f5"
npm install chart.js ng2-charts
```

---

# 4️⃣ Run Angular App

```bash id="w7n3q9"
ng serve
```

Frontend runs on:

```txt id="v1m5x8"
http://localhost:4200
```

---

# 🔑 API Endpoints

# Authentication APIs

| Method | Endpoint             |
| ------ | -------------------- |
| POST   | `/api/auth/register` |
| POST   | `/api/auth/login`    |

---

# Income APIs

| Method | Endpoint           |
| ------ | ------------------ |
| POST   | `/api/income`      |
| GET    | `/api/income`      |
| DELETE | `/api/income/{id}` |

---

# Expense APIs

| Method | Endpoint            |
| ------ | ------------------- |
| POST   | `/api/expense`      |
| GET    | `/api/expense`      |
| DELETE | `/api/expense/{id}` |

---

# Dashboard APIs

| Method | Endpoint         |
| ------ | ---------------- |
| GET    | `/api/dashboard` |

---

# 🔒 Security Features

* JWT Authentication
* Protected APIs
* Angular Auth Guards
* HTTP Interceptor
* Secure Token-Based Access

---

# 🖥️ UI Features

### Authentication UI

* Modern Login Page
* Register Page
* Error & Success Messages

---

### Dashboard UI

* Financial Cards
* Pie Chart
* Bar Graph
* Responsive Design
* Professional Layout

---

### Income & Expense UI

* Add Forms
* Responsive Tables
* Delete Buttons
* Dashboard Navigation

---

# 📊 Dashboard Workflow

```txt id="h7m2v5"
User Login
    ↓
JWT Authentication
    ↓
Dashboard Loads
    ↓
Fetch Income & Expense Data
    ↓
Generate Charts & Analytics
    ↓
Display Financial Summary
```

---

# 🎯 Project Objectives

* Simplify personal finance management
* Track income and expenses
* Visualize financial analytics
* Improve budgeting decisions
* Provide secure financial tracking

---

# 📈 Future Enhancements

* Budget Planner
* Monthly Reports
* Export PDF Reports
* Email Notifications
* User Profile Management
* Dark Mode
* AI-Based Expense Insights
* Multi-Currency Support
* Savings Goals

---

# 👩‍💻 Developer

## Kalyani Lugade

Full Stack .NET Developer

### Skills

* ASP.NET Core
* Angular 17
* SQL Server
* REST APIs
* JWT Authentication
* Entity Framework Core

---

# ⭐ FinFlow

FinFlow is a complete finance tracking solution designed to help users manage personal finances efficiently with modern UI and secure backend architecture.
