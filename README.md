# Premium Living Furniture Co. Ltd. — Management System

A centralized C# Windows Forms (WinForms) platform replacing fragmented departmental systems for a furniture retailer operating **200 physical stores**.

## Overview

| | |
|---|---|
| **Public Store** | Web-store-style browse experience — no login required |
| **Customer Shell** | Login required for cart, checkout, account, and support (in-store kiosk) |
| **Staff Shell** | All management functions login required; Windows path-based action UI |
| **Database** | Centralized MySQL 8.0 — single source of truth across all stores |

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# 12.0 |
| Runtime | .NET 8.0 (LTS) |
| UI Framework | Windows Forms (modern web-style custom controls) |
| Database | MySQL 8.0 |
| Data Access | ADO.NET + MySqlConnector |
| Auth | BCrypt password hashing |
| Logging | Serilog |

## Solution Structure

```
SDP_V3.sln
└── PLF.App/                         # Single WinForms application
    ├── Forms/
    │   ├── PublicHomeForm.cs        # Web-store landing (no login)
    │   ├── LoginForm.cs             # Customer & staff login
    │   ├── Customer/                # Post-login customer shell
    │   └── Staff/                   # Post-login staff shell
    ├── UserControls/
    │   ├── Modern/                  # Shared web-style controls
    │   ├── PathBar/                 # Windows path action breadcrumb
    │   ├── ModuleTree/              # Staff sidebar navigation
    │   └── Catalog/                 # Shared product gallery
    ├── Services/                    # Auth, shell router, business logic
    └── DataAccess/                  # MySQL repositories
```

## Authentication Model

| Zone | Login Required | Actions |
|---|---|---|
| **Public web store** | No | Browse catalog, search, filter, view product details |
| **Customer protected** | Yes | Add to cart, cart, checkout, account, support mailbox |
| **Staff management** | Yes (always) | All ERP modules — B2B, orders, production, inventory, logistics, finance, CS |

When a guest taps **Add to Cart** (or other protected action), a login/register dialog appears. They can sign in or continue browsing.

## Features

### Public Store (Pre-Login)

- Web-store landing page with featured products and categories
- Full catalog browse, search, and filter
- Product detail view (read-only customization preview)

### Customer Shell (Post-Login)

- Account registration, B2B corporate application, profile and saved addresses
- Add to cart with customization engine and real-time pricing
- B2B bulk discount when cart exceeds threshold
- Checkout wizard: Address → Delivery → Slot → Payment → Receipt
- Support mailbox with ticket lifecycle

### Staff Shell — Windows Path Action UI

Staff workflows use a **Windows Explorer-style path bar** where each segment represents the **current action**:

```
PLF Management / Support / Inbox / Order #1042 / Adjust Delivery Date
```

| Zone | Purpose |
|---|---|
| Left TreeView | Department modules (Clients, Sales, Production, Inventory, Logistics, Finance, Support, Catalog) |
| Path bar | Shows action workflow; click segments to navigate up |
| Toolbar | Context actions for current path (Approve, Reply, Generate Delivery Note, etc.) |
| Main pane | DataGridView or detail form |

| Module | Capabilities |
|---|---|
| **Clients** | B2B approval workflow |
| **Orders** | Order processing, send to production |
| **Production** | 8-step tracking, auto serial number (`AA0000001`) |
| **Inventory** | Stock monitoring, material requests, transfer forms |
| **Logistics** | Delivery schedule, delivery notes, reply-slip confirmation |
| **Finance** | Accounts receivable and payable |
| **Support** | CS mailbox, linked order editing |
| **Catalog** | Shared product browse (same data as public store) |

## UI Design

### Customer — Modern Web-Store Kiosk (§4.2)
- Borderless fullscreen (`FormBorderStyle = None`), flat card-based layout
- Public browse without login; login gate on protected actions
- Linear flow: Gallery → Customization → Slide-out Cart → Checkout Wizard
- Touch targets min 48×48 px; target ≤ 5 clicks to purchase (after login)

### Staff — Path-Based SaaS Dashboard (§4.3)
- Collapsible sidebar with module iconography
- Interactive breadcrumb trail for action workflow navigation
- Contextual action ribbon; styled data grids; colour-coded status pills
- Single-window SPA-style `UserControl` swapping (§4.4)
- Target ≤ 3 clicks per workflow

## Prerequisites

- Windows 10 v1809+ or Windows 11
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [MySQL Server 8.0+](https://dev.mysql.com/downloads/mysql/)
- Visual Studio 2022 (recommended) or `dotnet` CLI

## Quick Start

```bash
git clone <repository-url>
cd SDP_Project_Version3
dotnet restore
dotnet build
dotnet run --project SDP_V3
```

## Key Business Rules

| Rule | Description |
|---|---|
| Login gate | Cart, checkout, account, support require customer login; catalog browse is public |
| Staff login | All management functions require staff credentials |
| B2B discount | Auto-applied when B2B cart subtotal ≥ threshold |
| Serial numbers | Format `[A-Z]{2}[0-9]{7}`, unique system-wide |
| Production order | Steps 1–8 sequential; no skipping |
| Transfer forms | Require authorization before stock adjustment |
| Delivery confirmation | Order closed only after signed reply slip |

## Documentation

- [Software Requirements Specification (SRS)](docs/SRS_Report.md) — Requirements, UI specs, functional requirements
- [SRS Word Report](docs/SRS_Report.docx) / [v1.1](docs/SRS_Report_v1.1.docx) — HKIT Stage 1 submission
- [Implementation Plan](docs/Implementation_Plan.md) — 6-phase build guide (N-tier, UserControl SPA, navigation engine)
- [Database Schema](docs/database/schema.sql) — MySQL DDL (Phase 1)
- [Full ERD](docs/diagrams/erd-full.mmd) — Entity-relationship diagram (all tables)
- Diagram sources: `docs/diagrams/*.mmd`

Regenerate Word document:

```bash
py -3 docs/build_srs_docx.py
```

## License

Proprietary — Premium Living Furniture Co. Ltd.

---

*Built with .NET 8.0, C# Windows Forms, and MySQL.*
