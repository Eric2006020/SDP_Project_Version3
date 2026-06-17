# Premium Living Furniture Co. Ltd. — Management System

A centralized C# Windows Forms (WinForms) ERP platform replacing fragmented departmental systems for a furniture retailer operating **200 physical stores**.

## Overview

| | |
|---|---|
| **Customer Front-End** | Modern, touch-friendly kiosk/desktop app for browsing, customizing, ordering furniture, and managing accounts |
| **Staff Back-End** | Dashboard-style ERP for administration, production, inventory, logistics, finance, and customer support |
| **Database** | Centralized MySQL 8.0 — single source of truth across all stores |

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# 12.0 |
| Runtime | .NET 8.0 (LTS) |
| UI Framework | Windows Forms |
| Database | MySQL 8.0 |
| Data Access | ADO.NET + MySqlConnector |
| Auth | BCrypt password hashing |
| Logging | Serilog / NLog |
| DI | Microsoft.Extensions.DependencyInjection |
| PDF | iTextSharp / PdfSharp |

## Solution Structure

```
SDP_V3.sln
├── PLF.Core/                    # Shared Class Library
│   ├── Entities/                #   POCO entity classes
│   ├── DataAccess/              #   Repository classes (ADO.NET)
│   ├── BusinessLogic/           #   Business rule engines
│   └── Utilities/               #   Serial number generator, validators, helpers
├── PLF.CustomerApp/             # Customer Front-End (WinForms)
│   ├── Forms/
│   ├── UserControls/
│   └── Resources/
└── PLF.StaffApp/                # Staff Back-End ERP (WinForms)
    ├── Forms/
    ├── UserControls/
    │   ├── DashboardCards/      #   Reusable KPI summary cards
    │   ├── BreadcrumbBar/       #   Explorer-style navigation path viewer
    │   ├── FlowProgressBar/     #   Sequential workflow step indicator
    │   └── ModernSidebar/       #   Collapsible icon+label sidebar
    └── Resources/
```

## Features

### Customer Front-End

- **Account Management** — Register, login, B2B corporate application, profile with saved addresses
- **Product Catalog** — Visual gallery with filtering, search, and category browsing
- **Customization Engine** — Configure dimensions, materials, colours, upholstery with real-time pricing
- **Shopping Cart** — Add/remove items; automatic B2B bulk discount when cart exceeds threshold
- **Checkout Wizard** — Address auto-fill → Delivery method → Date/time slot → Payment → Receipt
- **Support Mailbox** — Compose messages, view replies, manage ticket lifecycle

### Staff Back-End (ERP)

| Module | Capabilities |
|---|---|
| **Clients** | B2B approval workflow (approve/reject with reason) |
| **Orders** | Order processing, send to production, status tracking |
| **Production** | 8-step tracking (Tapping → Cutting → F-Jointing → Drilling → Sanding → Painting → Varnishing → Drying), auto serial number generation (`AA0000001`) |
| **Inventory** | Raw materials & finished goods monitoring, low-stock red alerts, material procurement requests, digital transfer forms with authorization |
| **Logistics** | Master delivery schedule, shipment tracking, delivery note generation, delivery confirmation via signed reply slip |
| **Finance** | Accounts receivable & accounts payable dashboards with overdue highlighting |
| **Support** | CS mailbox with conversation threads, linked order launch for instant adjustments |

## UI Design

### Customer App — Modern & Sleek
- Borderless, flat-design windows, touch-friendly (48×48 px min targets)
- Large product imagery, card-based layouts, wizard-style checkout
- Target: **≤ 5 clicks** from product page to purchase completion

### Staff App — Modern Web Dashboard
- Collapsible sidebar navigation with role-based module visibility
- KPI summary cards (e.g., "12 Pending B2B", "45 In Production", "8 Low Stock")
- **Breadcrumb Path Bar** — Explorer-style clickable path viewer for one-touch back-navigation
- **Flow Progress Bar** — Visual step indicator during multi-step workflows
- Target: **≤ 3 clicks** to complete any single workflow

## Prerequisites

- Windows 10 v1809+ or Windows 11
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [MySQL Server 8.0+](https://dev.mysql.com/downloads/mysql/)
- Visual Studio 2022 (recommended) or `dotnet` CLI

## Quick Start

### 1. Clone

```bash
git clone <repository-url>
cd SDP_V3
```

### 2. Database Setup

Create the MySQL database and run the schema script:

```sql
CREATE DATABASE plf_management CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

*(Schema migration scripts and seed data are located in `PLF.Core/DataAccess/Schema/`)*

### 3. Configure Connection String

Edit `appsettings.json` in both `PLF.CustomerApp/` and `PLF.StaffApp/`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Port=3306;Database=plf_management;User=root;Password=your_password;"
  }
}
```

### 4. Build & Run

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run Customer App
dotnet run --project PLF.CustomerApp

# Run Staff App
dotnet run --project PLF.StaffApp
```

Or open `SDP_V3.sln` in Visual Studio 2022 and press **F5**.

## Key Business Rules

| Rule | Description |
|---|---|
| B2B Discount | Auto-applied when B2B customer cart subtotal ≥ configurable threshold |
| Serial Numbers | Format `[A-Z]{2}[0-9]{7}`, generated at production Step 1, unique system-wide |
| Production Order | Steps 1–8 must be sequential; no skipping permitted |
| Transfer Forms | Require authorization before inventory is adjusted |
| Delivery Confirmation | Order marked "Closed" only after signed reply slip is received |
| Session Timeout | Staff: 30 min inactivity; Customer kiosk: 60 min |
| Account Lockout | 5 failed login attempts → 15-minute lock |

## User Roles

| Role | Access |
|---|---|
| **Admin** | All modules |
| **CS Staff** | Support, Clients (view), Orders (view) |
| **Production Clerk** | Production, Material Requests |
| **Inventory Staff** | Inventory (full), Production (view) |
| **Logistics Staff** | Logistics, Ready for Delivery |
| **Finance Staff** | Finance, Orders (view) |

## Documentation

- [Software Requirements Specification (SRS)](docs/SRS_Report.md) — Complete IEEE 830-style specification with all 38 functional requirements, database schema, UI/UX guidelines, and non-functional requirements.

## License

Proprietary — Premium Living Furniture Co. Ltd.

---

*Built with .NET 8.0, C# Windows Forms, and MySQL.*
