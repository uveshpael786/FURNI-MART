# 🛋️ FURNI-MART - Online Furniture Management System

> A complete, full-stack e-commerce platform for furniture retail and management built with ASP.NET Core MVC, Entity Framework Core, and SQL Server

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

</div>

## 📋 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Getting Started](#-getting-started)
- [Database Schema](#-database-schema)
- [API Endpoints](#-api-endpoints)
- [Project Structure](#-project-structure)
- [Screenshots](#-screenshots)
- [Configuration](#-configuration)
- [Deployment](#-deployment)
- [Contributing](#-contributing)
- [License](#-license)

## 🌟 Overview

**FURNI-MART** is a comprehensive online furniture store management system that provides both customer-facing e-commerce functionality and robust admin management capabilities. Built with modern .NET technologies, it offers a complete solution for furniture retailers to manage inventory, process orders, handle deliveries, and maintain vendor relationships.

### Key Capabilities

- 🛒 **E-Commerce Platform** - Full-featured online shopping experience
- 👨‍💼 **Admin Dashboard** - Comprehensive management interface
- 📦 **Inventory Management** - Track stock, purchases, and sales
- 🚚 **Delivery Management** - Assign delivery boys and track deliveries
- 💰 **Payment Integration** - Razorpay payment gateway support
- 📊 **Reporting System** - Generate detailed business reports
- 👥 **Multi-User System** - Separate interfaces for admins, customers, and delivery personnel

## ✨ Features

### Customer Features

#### 🛍️ Shopping Experience
- Browse furniture catalog with categories
- View detailed product information with multiple images
- Add items to cart with quantity management
- Real-time price calculations (including GST and discounts)
- Secure checkout process
- Order tracking and history
- Print order receipts

#### 👤 User Management
- Customer registration and authentication
- Profile management
- Address management with location coordinates
- Order history viewing
- Password encryption for security

### Admin Features

#### 📊 Dashboard
- Real-time business metrics
- Total purchases, sales, and orders
- Stock value overview
- Active delivery personnel count
- Customer statistics

#### 🪑 Product Management
- Add, edit, and delete furniture items
- Category management
- Multiple image upload per product
- Price, discount, and GST configuration
- Material and dimension specifications
- HSN code management for taxation

#### 📦 Inventory Control
- Stock inward management
- Purchase order processing
- Vendor management
- Cost price and selling price tracking
- Real-time stock availability

#### 🚚 Delivery Management
- Delivery boy registration and management
- Assign orders to delivery personnel
- Track delivery status
- Vehicle information management
- Driving license verification

#### 💳 Payment Management
- Purchase payment tracking
- Multiple payment modes (Cash, Card, UPI, etc.)
- Payment reference number tracking
- Vendor payment history

#### 📈 Reports
- **Purchase Reports** - Detailed vendor-wise purchase analysis
- **Sales Reports** - Order-based sales reporting
- **Inward Stock Reports** - Stock movement tracking
- **Excel Export** - Export reports to Excel format

#### 👨‍💼 User Administration
- Admin user management
- Vendor management (with GST and banking details)
- Customer management
- Delivery boy management

## 🛠️ Technology Stack

### Backend

```
Framework:       ASP.NET Core 8.0 MVC
Language:        C# 12.0
ORM:             Entity Framework Core 8.0.2
Database:        Microsoft SQL Server
Authentication:  Custom encryption-based auth
API:             RESTful API architecture
```

### Frontend

```
UI Framework:    Bootstrap 5
JavaScript:      jQuery
CSS:             Custom CSS + Bootstrap
Icons:           Font Awesome, Remix Icons
Payment:         Razorpay Checkout
```

### NuGet Packages

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.2" />
<PackageReference Include="Microsoft.AspNetCore.Components.QuickGrid.EntityFrameworkAdapter" Version="8.0.2" />
<PackageReference Include="Microsoft.VisualStudio.Web.CodeGeneration.Design" Version="8.0.1" />
```

## 🏗️ Architecture

### Design Pattern
- **MVC (Model-View-Controller)** - Separation of concerns
- **Repository Pattern** - Data access abstraction via DbContext
- **RESTful API** - Client-server communication

### Database Design

```
┌─────────────────────────────────────────────────────────┐
│                    FURNI-MART Database                   │
├─────────────────────────────────────────────────────────┤
│                                                           │
│  ┌──────────────┐      ┌───────���──────┐                │
│  │  Furniture   │◄─────┤ FurnitureImg │                │
│  └──────┬───────┘      └──────────────┘                │
│         │                                                │
│         │  ┌──────────────┐     ┌──────────────┐       │
│         └─►│  StockMaster │────►│  PurchMaster │       │
│            └──────────────┘     └──────┬───────┘       │
│                                        │                 │
│  ┌──────────────┐      ┌──────────────┤                │
│  │    Vendor    │◄─────┘              │                 │
│  └──────────────┘                     │                 │
│                                        ▼                 │
│  ┌──────────────┐             ┌──────────────┐         │
│  │  CustomerMstr│             │PurchPayment  │         │
│  └──────┬───────┘             └──────────────┘         │
│         │                                                │
│         │  ┌──────────────┐     ┌──────────────┐       │
│         ├─►│     Cart     │     │ OrderMaster  │       │
│         │  └──────────────┘     └──────┬───────┘       │
│         │                              │                 │
│         └──────────────────────────────┤                │
│                                        ▼                 │
│  ┌──────────────┐             ┌──────────────┐         │
│  │ DeliveryBoy  │◄────────────│ OrderDetail  │         │
│  └──────┬───────┘             └──────────────┘         │
│         │                                                │
│         │  ┌──────────────┐     ┌──────────────┐       │
│         └─►│LoadDelivStock│────►│ OutForDeliv  │       │
│            └──────────────┘     └──────┬───────┘       │
│                                        │                 │
│                                        ▼                 │
│                                 ┌──────────────┐        │
│                                 │   Delivered  │        │
│                                 └──────────────┘        │
└─────────────────────────────────────────────────────────┘
```

## 🚀 Getting Started

### Prerequisites

- **Visual Studio 2022** (v17.8 or higher)
- **.NET 8.0 SDK**
- **SQL Server 2019** or higher (Express edition works)
- **IIS Express** (included with Visual Studio)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/uveshpael786/FURNI-MART.git
   cd FURNI-MART/Online_Furniture
   ```

2. **Open the solution**
   ```bash
   # Open in Visual Studio
   start Online_Furniture.sln
   ```

3. **Configure Database Connection**
   
   Update the connection string in `Program.cs`:
   ```csharp
   builder.Services.AddDbContext<ApplicationDBContext>(o => 
       o.UseSqlServer("Data Source=.;Initial Catalog=FurnitureDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True"));
   ```

4. **Create Database**
   
   Open Package Manager Console in Visual Studio:
   ```powershell
   Update-Database
   ```

5. **Run the Application**
   ```
   Press F5 in Visual Studio or click "Start"
   ```

6. **Access the Application**
   ```
   User Interface:  https://localhost:5001/User
   Admin Panel:     https://localhost:5001/Admin
   ```

### Default Credentials

After database migration, you may need to manually insert admin credentials:
```sql
INSERT INTO AdminMaster (UserName, Password, FullName, Email, ContactNo)
VALUES ('admin', [ENCRYPTED_PASSWORD], 'Administrator', 'admin@furnimart.com', '1234567890')
```

## 📊 Database Schema

### Core Tables

#### Furniture
```csharp
- Id (PK)
- Name
- CategoryId (FK → Category)
- Material
- Color
- Dimension
- Price
- GST
- HSNCode
- Discount
- Description
```

#### CustomerMaster
```csharp
- Id (PK)
- FullName
- UserName
- Password (Encrypted)
- Email
- ContactNo
- AltContactNo
- Address
- Latitude
- Longitude
- City
- Area
```

#### OrderMaster
```csharp
- Id (PK)
- CustomerMasterId (FK)
- OrderDate
- Status
- PaymentMode
- RefNo
- NetTotal
- GSTTotal
- Total
```

#### DeliveryBoy
```csharp
- Id (PK)
- FullName
- Address
- ContactNo
- Email
- DrivingLicenseNo
- LicenseExpiry
- VehicleNo
- VehicleName
- Status
```

[View all models](https://github.com/uveshpael786/FURNI-MART/tree/main/Online_Furniture/Online_Furniture/Models)

## 🔌 API Endpoints

### Furniture Management
```http
POST   /RESTAPI/Furnitures/NewFurniture
GET    /RESTAPI/Furnitures/GetFurniture
GET    /RESTAPI/Furnitures/detailFurniture/{id}
GET    /RESTAPI/Furnitures/UserFurnitureDetail/{id}
POST   /RESTAPI/Furnitures/EditFurniture
DELETE /RESTAPI/Furnitures/DeleteFurniture/{id}
```

### Cart Management
```http
POST   /RESTAPI/CartC
