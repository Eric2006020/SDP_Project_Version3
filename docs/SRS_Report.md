# Software Requirements Specification (SRS)

## Premium Living Furniture Co. Ltd. Management System

---

| **Document ID** | SRS-PLF-2026-001 |
|---|---|
| **Version** | 1.0 |
| **Date** | 2026-06-17 |
| **Author** | SDP Development Team |
| **Status** | Draft |

---

## Table of Contents

1. [Introduction](#1-introduction)
   - 1.1 [Purpose](#11-purpose)
   - 1.2 [Scope](#12-scope)
   - 1.3 [Definitions, Acronyms, and Abbreviations](#13-definitions-acronyms-and-abbreviations)
   - 1.4 [References](#14-references)
   - 1.5 [Document Overview](#15-document-overview)
2. [Overall Description](#2-overall-description)
   - 2.1 [Product Perspective](#21-product-perspective)
   - 2.2 [Product Functions](#22-product-functions)
   - 2.3 [User Classes and Characteristics](#23-user-classes-and-characteristics)
   - 2.4 [Operating Environment](#24-operating-environment)
   - 2.5 [Design and Implementation Constraints](#25-design-and-implementation-constraints)
   - 2.6 [Assumptions and Dependencies](#26-assumptions-and-dependencies)
3. [System Architecture & Technology Stack](#3-system-architecture--technology-stack)
   - 3.1 [Architectural Overview](#31-architectural-overview)
   - 3.2 [Technology Stack](#32-technology-stack)
   - 3.3 [Deployment Model](#33-deployment-model)
4. [UI/UX Design Guidelines](#4-uiux-design-guidelines)
   - 4.1 [Customer Application UI](#41-customer-application-ui)
   - 4.2 [Staff Management Application UI](#42-staff-management-application-ui)
5. [Specific Requirements — Subsystem 1: Customer Front-End](#5-specific-requirements--subsystem-1-customer-front-end)
   - 5.1 [Account & Membership Management](#51-account--membership-management)
   - 5.2 [Catalog & Shopping Cart](#52-catalog--shopping-cart)
   - 5.3 [Checkout & Delivery Scheduling](#53-checkout--delivery-scheduling)
   - 5.4 [Customer Support Mailbox](#54-customer-support-mailbox)
6. [Specific Requirements — Subsystem 2: Staff Back-End](#6-specific-requirements--subsystem-2-staff-back-end)
   - 6.1 [Administration & CS Module](#61-administration--cs-module)
   - 6.2 [Order & Production Module](#62-order--production-module)
   - 6.3 [Inventory Control Module](#63-inventory-control-module)
   - 6.4 [Logistics & Finance Module](#64-logistics--finance-module)
7. [External Interface Requirements](#7-external-interface-requirements)
   - 7.1 [User Interfaces](#71-user-interfaces)
   - 7.2 [Hardware Interfaces](#72-hardware-interfaces)
   - 7.3 [Software Interfaces](#73-software-interfaces)
   - 7.4 [Communication Interfaces](#74-communication-interfaces)
8. [Non-Functional Requirements](#8-non-functional-requirements)
   - 8.1 [Performance](#81-performance)
   - 8.2 [Reliability](#82-reliability)
   - 8.3 [Security](#83-security)
   - 8.4 [Usability](#84-usability)
   - 8.5 [Maintainability](#85-maintainability)
   - 8.6 [Availability](#86-availability)
9. [Logical Database Requirements](#9-logical-database-requirements)
   - 9.1 [Entity Overview](#91-entity-overview)
   - 9.2 [Key Data Entities](#92-key-data-entities)
10. [Appendices](#10-appendices)
    - A. [Use Case Diagrams](#a-use-case-diagrams)
    - B. [Business Rules Summary](#b-business-rules-summary)

---

## 1. Introduction

### 1.1 Purpose

This Software Requirements Specification (SRS) document defines the complete functional and non-functional requirements for the **Premium Living Furniture Co. Ltd. Management System**. It serves as the authoritative reference for system architects, developers, quality assurance engineers, and project stakeholders throughout the software development lifecycle.

The system replaces the company's current fragmented, department-specific legacy systems with a single centralized platform that integrates customer-facing retail operations with internal enterprise resource planning (ERP) workflows.

### 1.2 Scope

The system encompasses two primary applications:

| Application | Target Users | Deployment |
|---|---|---|
| **Customer Front-End** | Customers (B2C & B2B) | 200 physical stores (kiosk + downloadable) |
| **Staff Back-End (ERP)** | Internal departments | Secure administrative desktop client |

**In Scope:**
- Customer registration, authentication, and profile management
- B2B membership application and approval workflow
- Interactive product catalog with customization engine
- Shopping cart with automated B2B bulk-pricing logic
- Checkout, payment processing, and delivery scheduling
- In-app customer support messaging (mailbox/ticketing)
- Order lifecycle management (creation → production → delivery → confirmation)
- Eight-step production tracking (tapping, cutting, F-jointing, drilling, sanding, painting, varnishing, drying)
- Automated serial number generation for manufactured items
- Raw material procurement request workflow
- Real-time inventory monitoring with visual threshold alerts
- Digital transfer forms for material and product movement
- Logistics scheduling, shipment tracking, and delivery note generation
- Delivery confirmation workflow (customer signed reply slip)
- Accounts receivable and accounts payable dashboards

**Out of Scope:**
- Third-party payment gateway integration (simulated in v1; API-ready)
- Supplier-facing portal
- Mobile applications (iOS/Android)
- Business intelligence / reporting engine (basic reporting only, via DataGridView)

### 1.3 Definitions, Acronyms, and Abbreviations

| Term | Definition |
|---|---|
| **B2B** | Business-to-Business — corporate/wholesale customer accounts |
| **B2C** | Business-to-Consumer — individual retail customers |
| **CS** | Customer Service (department) |
| **ERP** | Enterprise Resource Planning |
| **SKU** | Stock Keeping Unit |
| **Breadcrumb Path Bar** | Horizontal navigation path viewer (like Windows Explorer address bar) showing clickable/touchable location segments |
| **DataGridView** | WinForms tabular data display and editing control |
| **Serial Number** | Unique identifier `[A-Z]{2}[0-9]{7}` assigned during production |
| **Transfer Form** | Digital document authorizing movement of materials/products between locations |
| **Delivery Note** | Formal document accompanying shipped goods |
| **Reply Slip** | Customer-signed confirmation of delivery receipt |
| **Minimum Sales Threshold** | Cart subtotal above which B2B bulk discount activates |

### 1.4 References

| Ref # | Document |
|---|---|
| R1 | Premium Living Furniture Co. Ltd. — Project Brief (PBL_Students version_2526-V2) |
| R2 | Case Study 2526 |
| R3 | IEEE Std 830-1998 — Recommended Practice for SRS |
| R4 | .NET 8.0 Documentation — microsoft.com |
| R5 | MySQL 8.0 Reference Manual — dev.mysql.com |

### 1.5 Document Overview

The remainder of this document is organized as follows:

- **Section 2** — Overall description: product perspective, user classes, constraints
- **Section 3** — System architecture and technology stack
- **Section 4** — UI/UX design guidelines for both applications
- **Section 5** — Detailed functional requirements for the Customer Front-End
- **Section 6** — Detailed functional requirements for the Staff Back-End
- **Section 7** — External interface requirements
- **Section 8** — Non-functional requirements (performance, security, reliability)
- **Section 9** — Logical database design
- **Section 10** — Appendices (use cases, business rules)

---

## 2. Overall Description

### 2.1 Product Perspective

The Premium Living Furniture Co. Ltd. Management System is a greenfield development initiative. It replaces a patchwork of isolated departmental systems — spreadsheets, standalone databases, and paper-based workflows — with a unified, database-driven platform.

**System Context Diagram:**

```
┌─────────────────────────────────────────────────────────────────┐
│                   CENTRALIZED MySQL DATABASE                      │
│                 (Single Source of Truth)                          │
└──────────────┬──────────────────────────────────┬─────────────────┘
               │                                  │
    ┌──────────▼──────────┐           ┌───────────▼───────────┐
    │  CUSTOMER FRONT-END │           │   STAFF BACK-END (ERP) │
    │  (WinForms Desktop) │           │   (WinForms Desktop)   │
    │                     │           │                        │
    │  • 200 Store Kiosks │           │  • Administration      │
    │  • Customer Download│           │  • Customer Service    │
    │                     │           │  • Sales               │
    │                     │           │  • Production          │
    │                     │           │  • Inventory           │
    │                     │           │  • Logistics           │
    │                     │           │  • Finance             │
    └─────────────────────┘           └────────────────────────┘
```

### 2.2 Product Functions

The system delivers the following major functional areas:

| Functional Area | Summary |
|---|---|
| **Account Management** | Registration, authentication, B2B application, profile management |
| **Product Catalog** | Browse, search, filter, view custom designs |
| **Customization Engine** | Configure tailor-made options, adjust specifications |
| **Shopping Cart** | Add/remove items, automated B2B bulk discount calculation |
| **Checkout** | Delivery method, date/time slot selection, address auto-fill, payment, receipt |
| **Customer Mailbox** | Compose messages, view replies, ticket lifecycle management |
| **B2B Approval** | Staff review, approve, or reject corporate applications |
| **CS Mailbox** | Staff view/respond to customer inquiries, launch linked orders |
| **Order Processing** | Order creation, production queue population |
| **Production Tracking** | Eight-step manufacturing stage tracking per item |
| **Serial Number Generation** | Auto-assign `[A-Z]{2}[0-9]{7}` format identifiers |
| **Material Procurement** | Digital requisition workflow (request → fulfill) |
| **Inventory Monitoring** | Real-time stock levels, visual low-stock alerts |
| **Transfer Forms** | Generate, authorize, print material/product movement documents |
| **Logistics Scheduling** | Aggregate delivery time slots into master schedule |
| **Shipment Tracking** | Monitor dispatched orders, generate delivery notes |
| **Delivery Confirmation** | Mark deliveries as confirmed upon receipt of signed reply slip |
| **Finance Dashboards** | Accounts receivable and accounts payable views |

### 2.3 User Classes and Characteristics

| User Class | Description | Technical Proficiency | Key Interactions |
|---|---|---|---|
| **Anonymous Visitor** | Unregistered user browsing the catalog | Basic | View catalog only |
| **B2C Customer** | Registered individual retail customer | Basic–Intermediate | Browse, order, customize, pay, message CS |
| **B2B Customer** | Approved corporate/wholesale customer | Basic–Intermediate | All B2C functions + bulk discount pricing |
| **CS Staff** | Customer Service department | Intermediate | Manage mailbox, reply to customers, modify orders |
| **Administrator** | System administration & B2B approval | Intermediate–Advanced | Approve/reject B2B, manage user accounts |
| **Production Clerk** | Manufacturing floor staff | Basic | Update production steps, generate serial numbers |
| **Inventory Staff** | Warehouse & stock management | Intermediate | Manage stock, handle procurement requests, transfer forms |
| **Logistics Staff** | Delivery & shipment management | Intermediate | Schedule deliveries, track shipments, confirm deliveries |
| **Finance Staff** | Accounts department | Intermediate | View AR/AP dashboards, verify payments |

### 2.4 Operating Environment

**Hardware:**
- In-store kiosks: Windows 10/11 touchscreen workstations (minimum 1920×1080 resolution)
- Staff workstations: Standard office desktops/laptops running Windows 10/11
- Database server: Windows Server or Linux, minimum 8 GB RAM, SSD storage

**Software:**
- Operating System: Windows 10 version 1809+ or Windows 11
- Runtime: .NET 8.0 Desktop Runtime
- Database: MySQL Server 8.0+
- Network: TCP/IP LAN/WAN connectivity between client applications and database server

### 2.5 Design and Implementation Constraints

| Constraint | Detail |
|---|---|
| **Programming Language** | C# (.NET 8.0) |
| **UI Framework** | Windows Forms (WinForms) |
| **Database** | MySQL 8.0 (centralized, single-instance) |
| **Architecture** | Two-tier client-server (WinForms client ↔ MySQL database) |
| **Authentication** | Application-level (username/password with role-based access) |
| **Deployment** | ClickOnce or MSI installer for both customer and staff applications |
| **Localization** | English (UK) — single language for v1 |
| **Accessibility** | Minimum WCAG 2.1 Level AA compliance for kiosk application |

### 2.6 Assumptions and Dependencies

1. **Network Connectivity:** All 200 stores have reliable LAN/WAN connectivity to the central MySQL database server.
2. **Database Server:** The organization will provision and maintain a MySQL 8.0 server with appropriate backup and disaster recovery procedures.
3. **Payment Processing:** v1 will simulate payment processing; the architecture will reserve extension points for future payment gateway integration.
4. **Single Organization:** The system serves a single legal entity (Premium Living Furniture Co. Ltd.); multi-tenancy is not required.
5. **User Training:** Staff will receive basic training on the dashboard interface; minimal training is expected due to the intuitive card-based layout, breadcrumb path navigation, and guided workflow sequences.
6. **Data Migration:** Historical data from legacy departmental systems will be migrated via ETL scripts (out of scope for initial development; manual data entry for initial go-live).

---

## 3. System Architecture & Technology Stack

### 3.1 Architectural Overview

The system follows a **two-tier client-server architecture**:

```
┌──────────────────────┐     ┌──────────────────────┐
│   PRESENTATION TIER  │     │      DATA TIER        │
│                      │     │                        │
│  Customer Front-End  │◄───►│   MySQL 8.0 Database   │
│  (WinForms .NET 8.0) │     │                        │
│                      │     │   • Customer data      │
│  Staff Back-End      │◄───►│   • Product catalog    │
│  (WinForms .NET 8.0) │     │   • Orders             │
│                      │     │   • Production tracking │
│                      │     │   • Inventory          │
│                      │     │   • Messages           │
│                      │     │   • Finance records    │
└──────────────────────┘     └──────────────────────┘
```

**Key Architectural Decisions:**

| Decision | Rationale |
|---|---|
| Two-tier (not three-tier) | Simplified deployment for a desktop-only system; direct database access avoids middleware complexity |
| Single database instance | Centralized single source of truth across all 200 stores |
| No web services layer in v1 | All business logic resides in the WinForms code-behind and a shared Class Library; future migration to service-oriented architecture is reserved |
| Shared Class Library (`PLF.Core.dll`) | Common entities, data access layer (DAL), business logic, and validation shared between both front-ends |

**Solution Structure:**

```
SDP_V3.sln
├── PLF.Core/                    (Class Library — shared logic)
│   ├── Entities/                (POCO entity classes)
│   ├── DataAccess/              (ADO.NET / MySqlConnector repository classes)
│   ├── BusinessLogic/           (Business rule engines)
│   └── Utilities/               (Serial number generator, validators, helpers)
├── PLF.CustomerApp/             (Customer Front-End WinForms app)
│   ├── Forms/                   (Individual form files)
│   ├── UserControls/            (Reusable UI components)
│   └── Resources/               (Images, icons, fonts)
└── PLF.StaffApp/                (Staff Back-End WinForms ERP app)
    ├── Forms/
    ├── UserControls/
    │   ├── DashboardCards/       (Reusable KPI summary card controls)
    │   ├── BreadcrumbBar/        (Navigation path viewer — Windows Explorer-style clickable breadcrumb)
    │   ├── FlowProgressBar/      (Sequential workflow step indicator)
    │   └── ModernSidebar/        (Collapsible icon+label sidebar navigation)
    └── Resources/
```

### 3.2 Technology Stack

| Layer | Technology | Version |
|---|---|---|
| **Language** | C# | 12.0 |
| **Runtime** | .NET | 8.0 (LTS) |
| **UI Framework** | Windows Forms | 8.0 |
| **ORM / Data Access** | ADO.NET with MySqlConnector (MySql.Data) | 8.x |
| **Database** | MySQL Server | 8.0+ |
| **Authentication** | BCrypt password hashing (BCrypt.Net-Next) | Latest stable |
| **Logging** | Serilog or NLog | Latest stable |
| **Configuration** | `appsettings.json` (Microsoft.Extensions.Configuration) | 8.0 |
| **Dependency Injection** | Microsoft.Extensions.DependencyInjection | 8.0 |
| **PDF Generation** | iTextSharp or PdfSharp | Latest stable |
| **Packaging/Deployment** | ClickOnce or WiX Toolset (MSI) | Latest |

### 3.3 Deployment Model

**Customer Front-End:**
- Deployed as a downloadable `.msi` installer on the company website
- Pre-installed on in-store kiosk workstations across 200 physical locations
- Auto-update mechanism via ClickOnce

**Staff Back-End:**
- Deployed as a secure internal `.msi` installer
- Distributed via internal network share or SCCM
- Role-based access control enforced at application startup

**Database:**
- Single centralized MySQL 8.0 instance
- Hosted on-premises or in a private data center
- All 200 stores connect via secure VPN or dedicated WAN

---

## 4. UI/UX Design Guidelines

### 4.1 Customer Application UI (Modern & Sleek)

**Design Paradigm:** Modern, touch-friendly desktop application suitable for kiosk deployment.

| Aspect | Specification |
|---|---|
| **Form Style** | Borderless, flat-design windows with custom title bars |
| **Color Palette** | Brand-primary warm neutrals with accent colors for CTAs |
| **Typography** | Segoe UI, minimum 14pt body, 24pt headings |
| **Controls** | Flat buttons, cards with drop shadows, large product imagery (minimum 300×300 px thumbnails) |
| **Navigation** | Persistent sidebar or top navigation bar; breadcrumb trail for deep flows |
| **Product Display** | Grid/gallery layout with filter chips; hover effects; large "Add to Cart" buttons |
| **Touch Targets** | Minimum 48×48 px for all interactive elements |
| **Form Inputs** | Auto-fill where possible; inline validation with gentle error messaging |
| **Cart** | Slide-out panel or dedicated page; persistent cart icon with item count badge |
| **Checkout Flow** | Linear wizard-style progression (Address → Delivery → Payment → Confirmation) |
| **Receipt** | Clean printable layout with company branding |

**Key Usability Metric:** A new customer shall complete a purchase (browse → customize → checkout) in **5 clicks or fewer** from the product page.

### 4.2 Staff Management Application UI (Modern Web Dashboard Paradigm)

**Design Paradigm:** A modern, SaaS-style dashboard interface inspired by contemporary web admin panels. The UI uses card-based layouts, KPI summary widgets, and guided workflow sequences — built with styled WinForms controls (flat `Panel` cards, `FlowLayoutPanel` grids, custom-drawn `UserControl` widgets).

**Dashboard Landing Page Layout:**

```
┌──────────────────────────────────────────────────────────────────┐
│  HEADER BAR                                                       │
│  [☰]  Premium Living Furniture Co. │  🔔 [3]  │  👤 Jane Smith ▼ │
├────────┬─────────────────────────────────────────────────────────┤
│        │  ┌─────────────────────────────────────────────────────┐│
│  ┌──┐  │  │  DASHBOARD                Last updated: 10:32 AM    ││
│  │🏠│  │  │                                                      ││
│  └──┘  │  │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌────────┐ ││
│ CLIENTS│  │  │📋 Pending│ │🏭 In Prod│ │📦 Low    │ │📨 Open  │ ││
│  ┌──┐  │  │  │  B2B: 12 │ │  : 45    │ │  Stock: 8│ │Tickets: │ ││
│  │👥│  │  │  │          │ │          │ │          │ │  23     │ ││
│  └──┘  │  │  │[Review→]│ │[View→]  │ │[Restock→]│ │[Reply→]│ ││
│ ORDERS │  │  └──────────┘ └──────────┘ └──────────┘ └────────┘ ││
│  ┌──┐  │  │                                                      ││
│  │📋│  │  │  ┌─────────────────────────────────────────────────┐││
│  └──┘  │  │  │  RECENT ACTIVITY                     [View All] │││
│PRODUCTN│  │  │  ─────────────────────────────────────────────── │││
│  ┌──┐  │  │  │  10:15  Order #ORD-1042 sent to production      │││
│  │⚙️│  │  │  │  10:08  B2B application "Apex Interiors" approved│││
│  └──┘  │  │  │  09:52  Transfer Form TRF-20260617-0042 auth'd  │││
│INVENTRY│  │  │  │  09:30  Delivery #ORD-0981 confirmed/closed   │││
│  ┌──┐  │  │  └─────────────────────────────────────────────────┘││
│  │📦│  │  │                                                      ││
│  └──┘  │  │  ┌──────────────────────────┐ ┌───────────────────┐ ││
│LOGISTCS│  │  │  📊 TODAY'S DELIVERIES   │ │  💰 FINANCE       │ ││
│  ┌──┐  │  │  │  Scheduled:  18         │ │  AR Outstanding:  │ ││
│  │🚚│  │  │  │  Dispatched:  7         │ │  £124,500         │ ││
│  └──┘  │  │  │  Delivered:   5         │ │  AP Due: £38,200  │ ││
│FINANCE │  │  │  [Open Schedule →]      │ │  [View →]         │ ││
│  ┌──┐  │  │  └──────────────────────────┘ └───────────────────┘ ││
│  │💰│  │  │                                                      ││
│  └──┘  │  └─────────────────────────────────────────────────────┘│
│SUPPORT │                                                          │
│  ┌──┐  │                                                          │
│  │💬│  │                                                          │
│  └──┘  │                                                          │
├────────┴─────────────────────────────────────────────────────────┤
│  STATUS BAR  │  🟢 Connected: MySQL@192.168.x.x  │  Role: Admin  │
└──────────────────────────────────────────────────────────────────┘
```

**Key UI Components:**

| Component | Description |
|---|---|
| **Sidebar** | Collapsible icon+label navigation. Each icon represents a department module (Clients, Orders, Production, Inventory, Logistics, Finance, Support). Active module highlighted with accent color. Collapse to icon-only mode for more content space. |
| **Header Bar** | Application title/logo on the left; notification bell with unread badge; user avatar + name + role dropdown (Profile, Settings, Logout). |
| **Dashboard Landing** | Role-specific KPI cards in a responsive grid. Each card displays a metric count, label, and a clickable action link that drills into the relevant module. Below: recent activity feed, mini-panels for quick-glance data (today's deliveries, finance snapshot). |
| **Module Pages** | When a sidebar item is clicked, the main content area renders that department's module page. Every module page follows the same pattern: **Breadcrumb Path Bar** (top) → **Summary Cards** → **Pending Actions** or **Data Table** (center) → **Quick-Action Buttons** (prominent, accent-colored). |
| **Breadcrumb Path Bar** | A horizontal breadcrumb-style path viewer positioned at the very top of every module page, directly below the header bar — functionally identical to the Windows File Explorer address bar. It displays the staff member's current navigation path as a sequence of clickable/touchable segments separated by `>` chevrons. **Example:** `🏠 Dashboard > 👥 Clients > Pending B2B > Application #APP-0042`. Each segment is a tappable button (minimum 44×28 px touch target) that instantly navigates back to that level — staff can jump from a deep detail view back to any parent level in a single touch. The current (rightmost) segment is rendered in bold accent color to indicate the active location. A **"← Back"** button sits at the left edge for one-step-back navigation. This bar ensures staff always know exactly where they are in the application and can retrace their steps without relying on the sidebar alone. |
| **Flow Progress Bar** | When staff enter a sequential workflow, a horizontal step indicator appears below the Breadcrumb Path Bar: `Step 1 (Current) → Step 2 → Step 3 → Done`. Steps are clickable to navigate back (if permitted by business rules). Example: `Select Material Request → Review Details → Fulfill → Confirm`. The Flow Progress Bar tracks position within a multi-step **process**, while the Breadcrumb Path Bar tracks position within the application **navigation hierarchy** — both are visible simultaneously during a workflow. |
| **KPI Cards** | Custom `UserControl` with: large metric number, descriptive label, trend arrow (▲/▼), accent left-border color, and a clickable action link. Examples: "12 Pending B2B", "45 In Production", "8 Low Stock Alerts", "23 Open Tickets". |
| **Data Tables** | Styled `DataGridView` inside a rounded-corner `Panel` card. Features: flat header row with accent background, alternating row colors (white/light grey), row hover highlight, integrated search/filter textbox above, pagination controls below. Color-coded alert rows (red for critical, amber for warning). |
| **Quick-Action Buttons** | Flat-style buttons with icon + text, prominent accent color (e.g., blue for primary actions, green for approvals, red for destructive). Positioned at the top-right of each module page. Examples: "＋ New Transfer Form", "✔ Approve B2B", "🖨 Generate Delivery Note". |
| **Context Menus** | Modern flat popup menus on right-click, providing quick access to row-level actions (Approve, Reject, Fulfill, Update Status, etc.). |
| **Status Bar** | Bottom bar showing database connection indicator (green dot = connected), server hostname, current user's full name, and role. |

**Navigation Map (Sidebar → Module Dashboard → Sub-Pages):**

```
🏠 Dashboard (Landing)
├── 👥 Clients
│   ├── All Customers (table + search/filter)
│   ├── B2C Customers
│   ├── B2B Customers
│   └── Pending B2B (approval queue)
├── 📋 Orders
│   ├── All Orders
│   ├── Pending Production
│   ├── In Production
│   └── Ready for Delivery
├── ⚙️ Production
│   ├── Production Queue (step tracking)
│   └── Serial Number Registry
├── 📦 Inventory
│   ├── Raw Materials (stock dashboard)
│   ├── Finished Goods
│   ├── Material Requests (procurement queue)
│   └── Transfer Forms
├── 🚚 Logistics
│   ├── Delivery Schedule (calendar/agenda)
│   ├── Shipment Tracking
│   └── Delivery Notes
├── 💰 Finance
│   ├── Accounts Receivable
│   └── Accounts Payable
└── 💬 Support
    ├── Inbox (ticket queue)
    ├── Open Tickets
    └── Resolved Tickets
```

**Design Specifications:**

| Aspect | Specification |
|---|---|
| **Form Style** | Resizable window with flat title bar; no MDI — each module renders in the main content panel |
| **Color Palette** | White background (#FFFFFF), dark sidebar (#1E1E2D), accent blue (#4A90D9), success green (#27AE60), warning amber (#F39C12), danger red (#E74C3C), card backgrounds (#F8F9FA) |
| **Typography** | Segoe UI, 11pt body, 14pt card titles, 24pt KPI numbers (bold), 9pt secondary text |
| **Sidebar Width** | 220px expanded, 56px collapsed; smooth transition animation |
| **KPI Cards** | 220×140 px; drop shadow (2px blur, 10% opacity); rounded corners (6px radius); left color accent bar (4px width) |
| **Data Table Rows** | Row height 32px; alternating row colors; selected row highlighted with accent blue background |
| **Flow Progress Bar** | Horizontal stepper: numbered circles connected by lines; completed steps filled green; current step outlined blue; future steps grey |
| **Notifications** | Bell icon with red badge count; dropdown shows last 10 notifications (B2B approvals, low stock alerts, new tickets) |
| **Keyboard** | Full keyboard navigation (Tab, Arrow keys, Enter to select/open, Ctrl+F for search, F5 to refresh data) |

**Key Usability Metric:** Staff shall be able to complete any single workflow (e.g., approve a B2B application, advance a production step, fulfill a material request) in **3 clicks or fewer** from the relevant module dashboard.

---

## 5. Specific Requirements — Subsystem 1: Customer Front-End

### 5.1 Account & Membership Management

#### 5.1.1 Registration

**FR-CUST-001 — User Registration**

| Field | Detail |
|---|---|
| **Description** | A new user shall be able to create an account by providing required information. |
| **Inputs** | Full Name, Email Address, Password (min 8 chars, 1 uppercase, 1 digit), Phone Number, Default Shipping Address (optional), Default Billing Address (optional) |
| **Validation** | Email must be unique in the system; password strength meter displayed; all mandatory fields validated client-side before submission |
| **Output** | Account created with default `B2C` tier; confirmation message displayed; user automatically logged in |
| **Error Handling** | Duplicate email → "An account with this email already exists. Please log in or use a different email." |

**FR-CUST-002 — B2B Application**

| Field | Detail |
|---|---|
| **Description** | During or after registration, a user may apply for B2B (corporate) status by submitting their Company Name. |
| **Inputs** | Company Name (required for B2B application) |
| **Processing** | Application record created with status `Pending`; account remains `B2C` until staff approves |
| **Output** | "Your B2B application has been submitted for review. You will be notified upon approval." |
| **State Transition** | `Pending` → Staff `Approved` → account tier set to `B2B`; or `Pending` → Staff `Rejected` → rejection reason displayed to customer |

**FR-CUST-003 — Profile Management**

| Field | Detail |
|---|---|
| **Description** | Authenticated users shall be able to view and edit their profile information. |
| **Editable Fields** | Phone Number, Default Shipping Address, Default Billing Address, Password |
| **Non-Editable Fields** | Email (contact CS to change), Company Name (contact CS to change after B2B approval) |
| **Output** | Changes saved; "Profile updated successfully." confirmation |

#### 5.1.2 Login & Authentication

**FR-CUST-004 — User Login**

| Field | Detail |
|---|---|
| **Description** | Registered users shall authenticate using email and password. |
| **Inputs** | Email, Password |
| **Processing** | Credentials validated against BCrypt hash stored in MySQL; session established |
| **Output** | Redirect to Customer Dashboard |
| **Error** | "Invalid email or password. Please try again." (after 5 failed attempts, account locked for 15 minutes) |

**FR-CUST-005 — Dashboard**

| Field | Detail |
|---|---|
| **Description** | Authenticated users land on a personalized dashboard after login. |
| **Displayed Data** | Recent orders (last 5) with status; active support tickets count; total spent (lifetime); B2B status badge (if applicable); quick-action buttons ("Browse Catalog", "View Cart", "Contact CS") |

### 5.2 Catalog & Shopping Cart

#### 5.2.1 Product Catalog

**FR-CUST-006 — Product Gallery**

| Field | Detail |
|---|---|
| **Description** | Users shall browse a visually driven product gallery. |
| **Display** | Large product images (300×300 px minimum), product name, base price, "Customize" button, "Add to Cart" button |
| **Filtering** | By category (Living Room, Bedroom, Dining, Office, Outdoor), price range, material type |
| **Search** | Free-text search across product name and description |
| **Sorting** | Price (low→high, high→low), Name (A→Z), Newest First |

**FR-CUST-007 — Customization Engine**

| Field | Detail |
|---|---|
| **Description** | Users shall be able to configure tailor-made options for selected products. |
| **Options** | Dimensions (width, height, depth in cm), Material (wood type, finish), Color/Stain, Upholstery fabric, Additional features (e.g., extendable, storage compartments) |
| **Custom Designs** | If the Design Department has uploaded custom design documents (PDF/images) for the user, these are viewable inline |
| **Dynamic Pricing** | Base price recalculates in real-time as options are selected; price breakdown displayed |
| **Output** | Customized product added to cart with full specification summary |

#### 5.2.2 Shopping Cart

**FR-CUST-008 — Cart Management**

| Field | Detail |
|---|---|
| **Description** | Users shall manage items in their shopping cart. |
| **Operations** | Add item, remove item, update quantity, clear cart |
| **Display** | Product image (thumbnail), name, customization summary, unit price, quantity, line total, cart subtotal |

**FR-CUST-009 — Automated B2B Bulk Discount**

| Field | Detail |
|---|---|
| **Description** | If the authenticated user has `B2B` tier and their cart subtotal exceeds the configurable Minimum Sales Threshold, a bulk discount shall be automatically applied. |
| **Rule** | `IF user.Tier == "B2B" AND cart.Subtotal >= Threshold THEN cart.Discount = cart.Subtotal * DiscountRate` |
| **Configurable Parameters** | `MinimumSalesThreshold` (decimal), `B2BDiscountRate` (percentage, e.g., 5%) — stored in a `SystemConfig` database table |
| **Display** | Discount line item shown below subtotal; "B2B Bulk Discount (X%)" label; new total calculated |

### 5.3 Checkout & Delivery Scheduling

**FR-CUST-010 — Checkout Flow**

| Field | Detail |
|---|---|
| **Description** | A linear, wizard-style checkout progression. |
| **Steps** | 1. **Address Confirmation** — Auto-filled from profile defaults; editable per-order. 2. **Delivery Method** — Standard, Express, or In-Store Pickup. 3. **Delivery Scheduling** — Calendar date picker + time slot selector (e.g., 9:00–12:00, 12:00–15:00, 15:00–18:00). Only available slots shown. 4. **Payment** — Simulated payment form (cardholder name, card number, expiry, CVV); payment "processed" with success animation. 5. **Confirmation** — Order summary, receipt generated. |

**FR-CUST-011 — Receipt Generation**

| Field | Detail |
|---|---|
| **Description** | Upon successful checkout, an on-screen receipt shall be displayed. |
| **Content** | Company logo, order number, date/time, itemized list with prices, discount (if any), delivery details, estimated delivery date |
| **Actions** | "Print Receipt" (opens system print dialog), "Save as PDF" (saves to user-selected location), "Return to Home" |

### 5.4 Customer Support Mailbox

**FR-CUST-012 — Compose Message**

| Field | Detail |
|---|---|
| **Description** | Customers shall compose and send messages to Customer Service. |
| **Inputs** | Subject (required), Message Body (required), Optional: attach an existing Order ID for context |
| **Output** | Message appears in customer's "Sent" folder; CS staff notified |

**FR-CUST-013 — Ticket Management**

| Field | Detail |
|---|---|
| **Description** | Customers shall view ongoing conversations with CS. |
| **Display** | Conversation thread view (most recent at top); each message shows sender, timestamp, content |
| **Actions** | Reply to staff message, Mark as Resolved (closes the ticket; no further replies possible) |
| **Statuses** | Open, Awaiting Customer Reply, Awaiting Staff Reply, Resolved |

**FR-CUST-014 — Mailbox Folders**

| Field | Detail |
|---|---|
| **Description** | Mailbox organizes messages into logical folders. |
| **Folders** | Inbox (staff replies), Sent (customer-originated), Resolved (closed tickets) |

---

## 6. Specific Requirements — Subsystem 2: Staff Back-End

### 6.1 Administration & CS Module

#### 6.1.1 Dashboard Module Navigation

The staff application launches to a role-specific **Dashboard Landing Page** with KPI summary cards. Staff navigate via a **collapsible left sidebar** containing icon+label entries for each department module. Clicking a sidebar item renders that module's dashboard page in the main content area.

**Sidebar Module Map:**

| Sidebar Icon | Module | Sub-Pages (render in content area) |
|---|---|---|
| 🏠 | **Dashboard** | Landing page with KPI cards, recent activity feed, notifications |
| 👥 | **Clients** | All Customers, B2C Customers, B2B Customers, Pending B2B |
| 📋 | **Orders** | All Orders, Pending Production, In Production, Ready for Delivery |
| ⚙️ | **Production** | Production Queue (with step tracker), Serial Number Registry |
| 📦 | **Inventory** | Raw Materials (stock dashboard), Finished Goods, Material Requests, Transfer Forms |
| 🚚 | **Logistics** | Delivery Schedule (calendar view), Shipment Tracking, Delivery Notes |
| 💰 | **Finance** | Accounts Receivable, Accounts Payable |
| 💬 | **Support** | Inbox, Open Tickets, Resolved Tickets |

**Role-Based Module Visibility:**

| Role | Visible Modules |
|---|---|
| **Admin** | All modules (Clients, Orders, Production, Inventory, Logistics, Finance, Support) |
| **CS Staff** | Support, Clients (view only), Orders (view only) |
| **Production Clerk** | Production, Inventory (Material Requests only) |
| **Inventory Staff** | Inventory (full), Production (view only) |
| **Logistics Staff** | Logistics, Orders (Ready for Delivery) |
| **Finance Staff** | Finance, Orders (view only) |

Each module page opens to a summary dashboard view with KPI cards specific to that module, followed by the relevant data table or action queue. See individual FR-STAFF requirements below for the exact flow path through each module.

#### 6.1.2 B2B Approval Workflow

**FR-STAFF-001 — View Pending B2B Applications**

| Field | Detail |
|---|---|
| **Description** | Staff view all pending B2B applications from the Clients module dashboard. |
| **Staff Flow** | **Dashboard** > Click "📋 Pending B2B: N" KPI card (or sidebar `👥 Clients` > `Pending B2B`) > **Pending B2B List** (DataGridView loads all applications with status `Pending`) |
| **Grid Columns** | Application ID, Customer Name, Email, Company Name, Application Date |
| **Sorting/Filtering** | Sort by date; filter by company name |
| **Flow Step Indicator** | `Pending B2B List → Select Application → Review → Approve/Reject → Done` |

**FR-STAFF-002 — Approve B2B Application**

| Field | Detail |
|---|---|
| **Description** | Staff approve a pending B2B application from the list. |
| **Staff Flow** | **Pending B2B List** > Select application row > Click **"✔ Approve"** (quick-action button on module page, or right-click context menu) > **Confirmation Dialog** ("Approve B2B for [Company Name]?") > Confirm > **Toast Notification** ("B2B Approved") > List refreshes, row removed from pending view |
| **Processing** | `UPDATE customer SET tier = 'B2B', b2b_status = 'Approved', b2b_approved_date = NOW() WHERE customer_id = @id` |
| **Output** | Row removed from pending view; customer's tier updated to B2B in real-time; confirmation toast displayed |
| **Flow Step Indicator** | `Pending B2B List → Select Application → Review Details → Approve → Confirmation ✓` |

**FR-STAFF-003 — Reject B2B Application**

| Field | Detail |
|---|---|
| **Description** | Staff reject a pending B2B application, optionally providing a reason. |
| **Staff Flow** | **Pending B2B List** > Select application row > Click **"✘ Reject"** (quick-action button or right-click context menu) > **Rejection Dialog** opens > Enter rejection reason (optional free-text) > Confirm > **Toast Notification** ("B2B Rejected") > List refreshes, row removed from pending view |
| **Inputs** | Rejection reason (free-text, optional) |
| **Processing** | `UPDATE customer SET b2b_status = 'Rejected', b2b_rejection_reason = @reason WHERE customer_id = @id` |
| **Output** | Row removed from pending view; customer sees rejection reason in their profile |
| **Flow Step Indicator** | `Pending B2B List → Select Application → Reject → Enter Reason → Confirm Rejection ✓` |

#### 6.1.3 CS Mailbox Dashboard

**FR-STAFF-004 — View Customer Messages**

| Field | Detail |
|---|---|
| **Description** | Staff view all customer support tickets from the Support module. |
| **Staff Flow** | **Dashboard** > Click "📨 Open Tickets: N" KPI card (or sidebar `💬 Support` > `Inbox`) > **Ticket Inbox** (DataGridView loads all tickets sorted by most recent activity) |
| **Grid Columns** | Ticket ID, Customer Name, Subject, Status, Last Updated, Linked Order ID (if any) |
| **Color Coding** | Open (unread) — bold row; Awaiting Staff Reply — yellow highlight; Resolved — grey text |
| **Flow Step Indicator** | `Ticket Inbox → Select Ticket → Read Thread → Reply / Resolve` |

**FR-STAFF-005 — Reply to Customer**

| Field | Detail |
|---|---|
| **Description** | Staff open a ticket, read the conversation thread, and compose a reply. |
| **Staff Flow** | **Ticket Inbox** > Double-click a ticket row > **Conversation Thread View** opens (all messages rendered chronologically, newest at bottom) > Read thread > Type reply in compose box at bottom > Click **"📨 Send Reply"** > Reply saved, ticket status updates to `Awaiting Customer Reply` > Customer sees reply on next login |
| **Inputs** | Reply body (required) |
| **Actions** | Send Reply, **"🔗 Launch Linked Order"** (opens the associated order in a new detail window for editing), Mark as Resolved |
| **Processing** | Reply saved to `messages` table; ticket status set to `Awaiting Customer Reply`; customer notified on next login |
| **Flow Step Indicator** | `Ticket Inbox → Select Ticket → Read Thread → Compose Reply → Send ✓` (or `→ Launch Linked Order → Adjust Order → Return to Ticket`) |

**FR-STAFF-006 — Launch Linked Order**

| Field | Detail |
|---|---|
| **Description** | From the ticket view, staff can click "Launch Linked Order" to open the associated customer order in a new window, enabling them to adjust delivery dates, update quantities, or view order status. |
| **Staff Flow** | **Conversation Thread View** > Click **"🔗 Launch Linked Order"** > **Order Detail Window** opens (populated with the linked order's data) > Adjust delivery date, quantities, or view status as needed > Save changes > Close window > Return to ticket thread |
| **Behavior** | New `OrderDetailForm` window opens, populated with the linked order's data; staff edits are saved directly to the database |
| **Flow Step Indicator** | `Ticket Thread → Launch Linked Order → Order Detail → Edit → Save → Return to Ticket` |

### 6.2 Order & Production Module

#### 6.2.1 Order Processing

**FR-STAFF-007 — View Pending Production Orders**

| Field | Detail |
|---|---|
| **Description** | Staff view all paid orders awaiting production from the Orders module. |
| **Staff Flow** | **Dashboard** > Click "🏭 In Production: N" KPI card (or sidebar `📋 Orders` > `Pending Production`) > **Pending Production List** (DataGridView loads all orders with status `Paid` awaiting production) |
| **Grid Columns** | Order ID, Customer Name, Order Date, Item Count, Total Amount, Delivery Date |
| **Action** | Double-click to open order detail; **"⚡ Send to Production"** quick-action button on module page |
| **Flow Step Indicator** | `Pending Production List → Select Order(s) → Send to Production → Confirm → Done` |

**FR-STAFF-008 — Send Order to Production**

| Field | Detail |
|---|---|
| **Description** | Staff select one or more orders and send them to the production queue. |
| **Staff Flow** | **Pending Production List** > Select order row(s) via checkbox > Click **"⚡ Send to Production"** quick-action button > **Confirmation Dialog** ("Send N order(s) to production?") > Confirm > Orders move to "In Production," production work items created automatically |
| **Processing** | Order status changed to `In Production`; each line item in the order is created as a production work item; items appear in the Production Queue |
| **Output** | Orders moved from "Pending Production" to "In Production" view; toast confirmation displayed |
| **Flow Step Indicator** | `Pending Production List → Select Order(s) → Send to Production → Confirm → Done ✓` |

#### 6.2.2 Production Tracking

**FR-STAFF-009 — Production Queue**

| Field | Detail |
|---|---|
| **Description** | Staff view all items currently in manufacturing from the Production module dashboard. |
| **Staff Flow** | **Dashboard** > Click "🏭 In Production: N" KPI card (or sidebar `⚙️ Production` > `Production Queue`) > **Production Queue Dashboard** (KPI cards: Items in Tapping, Items in Cutting, ... , Items in Drying, Completed Today) > Data table of all in-production items below |
| **Grid Columns** | Item ID, Order ID, Product Name, Current Step (1–8), Step Name, Assigned Serial Number, Last Updated |
| **Steps** | 1. Tapping, 2. Cutting, 3. F-Jointing, 4. Drilling, 5. Sanding, 6. Painting, 7. Varnishing, 8. Drying |
| **Flow Step Indicator** | `Production Queue → Filter/Search → Select Item → View Step Checklist → Advance Step` |

**FR-STAFF-010 — Advance Production Step**

| Field | Detail |
|---|---|
| **Description** | Production Clerks advance items through manufacturing steps via a guided step checklist form. |
| **Staff Flow** | **Production Queue** > Double-click item row (or right-click → "Advance to Next Step") > **Step Detail Form** opens, showing all 8 steps with the current step highlighted and a checklist for that step > Clerk verifies step completion > Click **"✔ Advance to Next Step"** > Confirmation > `current_step` incremented; step log recorded > If Step 8 (Drying) → system auto-marks item as `Production Complete` and moves to Finished Goods > Form closes, queue refreshes |
| **Interaction** | Right-click an item → "Advance to Next Step" or double-click to open detail form with step checklist |
| **Processing** | `current_step` incremented by 1; `step_completed_date` recorded; if `current_step == 8` (Drying complete), item marked as `Production Complete` and moved to Finished Goods inventory |
| **Constraints** | Steps must be completed sequentially; cannot skip steps |
| **Flow Step Indicator** | `Production Queue → Select Item → View Step Checklist → Verify Step N → Advance → Confirm ✓` (or Step 8: `... → Advance → Item Moved to Finished Goods ✓`) |

**FR-STAFF-011 — Serial Number Generation**

| Field | Detail |
|---|---|
| **Description** | When a production item reaches Step 1 (Tapping), the system shall automatically generate and assign a unique serial number. |
| **Staff Flow** | Auto-triggered — no manual action required. When a production item is created (via FR-STAFF-008) and enters Step 1, the system generates the serial number in the background. **Production Clerk view:** Open the item's Step Detail Form — the auto-assigned serial number is displayed at the top. Clerk visually verifies and continues work. |
| **Format** | `[A-Z]{2}[0-9]{7}` — two uppercase letters followed by seven digits (e.g., `AE0000231`) |
| **Generation Algorithm** | 1. Retrieve the last assigned serial number from `serial_number_registry`. 2. Increment the numeric portion. 3. If numeric portion exceeds `9999999`, increment the alphabetic portion (`AA` → `AB`, ..., `AZ` → `BA`, ..., `ZZ` → wrap/error). 4. Verify uniqueness before assignment. |
| **Storage** | Serial number stored against the production item record and in the `serial_number_registry` table |
| **Flow Step Indicator** | `Order Sent to Production → Item Enters Step 1 (Tapping) → System Auto-Generates SN → SN Displayed on Item Detail → Clerk Verifies` |

**FR-STAFF-012 — Serial Number Registry**

| Field | Detail |
|---|---|
| **Description** | Staff view all generated serial numbers from the Production module. |
| **Staff Flow** | **Dashboard** > Sidebar `⚙️ Production` > `Serial Number Registry` > **Serial Number Registry Page** (DataGridView with all serial numbers, filterable by date range, product, status) |
| **Grid Columns** | Serial Number, Product Name, Order ID, Production Date, Current Status (In Production / Complete / Delivered) |
| **Filtering** | By date range, product, status |
| **Flow Step Indicator** | `Production Module → Serial Number Registry → Filter/Search → View SN Details (click row)` |

### 6.3 Inventory Control Module

#### 6.3.1 Material Procurement

**FR-STAFF-013 — Submit Material Request**

| Field | Detail |
|---|---|
| **Description** | Production staff shall submit digital requests for raw materials. |
| **Staff Flow** | **Dashboard** > Sidebar `📦 Inventory` > `Material Requests` > Click **"＋ New Material Request"** quick-action button > **New Request Form** opens > Fill: Material Type (dropdown), Quantity, Unit of Measure, Urgency (Normal / High / Critical), Required By Date > Click **"Submit Request"** > Confirmation > Request created with status `Pending`; appears in Inventory team's Requests queue |
| **Inputs** | Material Type (dropdown from `raw_materials` catalog), Quantity (numeric), Unit of Measure (e.g., kg, sheets, liters), Urgency (Normal / High / Critical), Required By Date |
| **Form** | "New Material Request" form accessible from the quick-action button on the Material Requests module page |
| **Output** | Request created with status `Pending`; appears in Inventory team's Requests queue; toast confirmation |
| **Flow Step Indicator** | `Material Requests → New Request → Fill Form → Submit → Confirmation ✓` |

**FR-STAFF-014 — Process Material Request**

| Field | Detail |
|---|---|
| **Description** | Inventory staff view and process incoming material requests. |
| **Staff Flow** | **Dashboard** > Click "📦 Material Requests: N" KPI card (or sidebar `📦 Inventory` > `Material Requests`) > **Material Requests Queue** (DataGridView, sorted by urgency) > Select a `Pending` request > Click **"✔ Fulfill"** (or **"◐ Partial Fulfill"** or **"✘ Reject"**) > If Fulfill: stock deducted, request status set to `Fulfilled`. If Partial: split form opens (enter partial quantity), original request split, partial fulfilled. If Reject: rejection reason dialog, request status set to `Rejected`. > Confirmation toast |
| **Navigation** | `Inventory > Material Requests` |
| **Grid Columns** | Request ID, Requested By, Material, Quantity, Urgency, Required By, Status |
| **Actions** | "Fulfill" (stock deducted, request closed), "Partial Fulfill" (split request), "Reject" (with reason) |
| **Flow Step Indicator** | `Material Requests Queue → Select Request → Review Details → Fulfill / Partial / Reject → Confirm ✓` |

#### 6.3.2 Stock Monitoring

**FR-STAFF-015 — Raw Materials Stock View**

| Field | Detail |
|---|---|
| **Description** | Inventory staff view real-time stock levels from the Raw Materials dashboard. |
| **Staff Flow** | **Dashboard** > Click "📦 Low Stock: N" KPI card (or sidebar `📦 Inventory` > `Raw Materials`) > **Raw Materials Dashboard** (KPI cards at top: Total SKUs, Low Stock Count, Pending Requests, Value of Stock) > Data table below with all materials; rows where `Current Stock < Reorder Threshold` highlighted in **red** > Click any row for material detail/history |
| **Grid Columns** | Material ID, Material Name, Category, Current Stock, Unit, Reorder Threshold, Supplier |
| **Visual Alert** | Rows where `Current Stock < Reorder Threshold` are highlighted in **red** background |
| **Refresh** | Auto-refresh every 60 seconds; manual refresh via F5 |
| **Flow Step Indicator** | `Raw Materials Dashboard → View Stock Table → Filter/Search → Click Row for Detail` |

**FR-STAFF-016 — Finished Goods Stock View**

| Field | Detail |
|---|---|
| **Description** | Staff view completed products awaiting delivery from the Finished Goods dashboard. |
| **Staff Flow** | **Dashboard** > Sidebar `📦 Inventory` > `Finished Goods` > **Finished Goods Dashboard** (KPI cards: Total Items, Awaiting Delivery, Aged >7 Days) > Data table below; items awaiting delivery beyond 7 days highlighted in **amber** > Click row for product/order detail |
| **Grid Columns** | Product ID, Product Name, Serial Number, Order ID, Production Completion Date, Location (Warehouse Bay) |
| **Visual Alert** | Items awaiting delivery beyond 7 days highlighted in **amber** |
| **Flow Step Indicator** | `Finished Goods Dashboard → View Stock Table → Filter by Age → Click Row for Detail` |

#### 6.3.3 Digital Transfer Forms

**FR-STAFF-017 — Generate Transfer Form**

| Field | Detail |
|---|---|
| **Description** | Staff shall generate digital transfer forms to document movement of raw materials or finished goods between locations. |
| **Staff Flow** | **Dashboard** > Sidebar `📦 Inventory` > `Transfer Forms` > Click **"＋ New Transfer Form"** quick-action button > **Transfer Form Wizard** opens: Step 1 — Select Type (Raw Materials / Finished Goods). Step 2 — Select From Location, To Location. Step 3 — Multi-select Item(s) from inventory, enter Quantity per item. Step 4 — Enter Purpose, select Authorized By (dropdown of authorized staff). Step 5 — Review summary. > Click **"Submit for Authorization"** > Unique Tracking ID generated (format: `TRF-YYYYMMDD-NNNN`); status: `Pending Authorization` > Printable preview displayed |
| **Navigation** | `Inventory > Transfer Forms` → Click "New Transfer Form" quick-action button |
| **Form Type** | Raw Materials Transfer, Finished Goods Transfer |
| **Inputs** | From Location, To Location, Item(s) (multi-select from inventory), Quantity per item, Purpose, Authorized By (dropdown of authorized staff) |
| **Processing** | Unique Tracking ID generated (format: `TRF-YYYYMMDD-NNNN`); transfer record created with status `Pending Authorization` |
| **Output** | Transfer Form displayed for printing; inventory levels updated upon authorization |
| **Flow Step Indicator** | `Transfer Forms → New Transfer Form → Select Type → Fill Details → Select Items → Review → Submit → Pending Authorization ✓` |

**FR-STAFF-018 — Authorize Transfer Form**

| Field | Detail |
|---|---|
| **Description** | Authorized staff shall approve pending transfer forms. |
| **Staff Flow** | **Dashboard** > Sidebar `📦 Inventory` > `Transfer Forms` > Filter by `Pending Authorization` > Select a transfer form row > Click **"✔ Authorize"** quick-action button (or right-click → "Authorize") > **Confirmation Dialog** ("Authorize Transfer TRF-YYYYMMDD-NNNN?") > Confirm > Status updated to `Authorized`; inventory quantities adjusted (deducted from source, added to destination) > Printable authorized transfer form displayed |
| **Action** | Select a `Pending Authorization` transfer → Click "Authorize" quick-action button |
| **Processing** | Status updated to `Authorized`; inventory quantities adjusted (deducted from source, added to destination) |
| **Output** | Printable authorized transfer form with unique Tracking ID; toast confirmation |
| **Flow Step Indicator** | `Transfer Forms → Filter: Pending → Select Form → Review → Authorize → Confirm → Inventory Adjusted ✓` |

### 6.4 Logistics & Finance Module

#### 6.4.1 Delivery Scheduling

**FR-STAFF-019 — Master Delivery Schedule**

| Field | Detail |
|---|---|
| **Description** | Logistics staff view a master schedule aggregating all customer-selected delivery times. |
| **Staff Flow** | **Dashboard** > Click "📊 Today's Deliveries: N" KPI card (or sidebar `🚚 Logistics` > `Delivery Schedule`) > **Delivery Schedule Dashboard** (KPI cards: Scheduled Today, Dispatched, Delivered, Failed) > Calendar/agenda view below grouped by date, then time slot > Select a date > View time slot blocks with order summaries > Double-click an order to open full detail |
| **Display** | Calendar/agenda view (grouped by date, then time slot) showing: Order ID, Customer Name, Delivery Address, Time Slot, Delivery Method, Status |
| **Filtering** | By date range, delivery method, status |
| **Action** | Double-click to view full order details |
| **Flow Step Indicator** | `Delivery Schedule → Select Date → View Time Slots → Select Order → View Detail` |

#### 6.4.2 Shipment Tracking

**FR-STAFF-020 — Shipment Tracking View**

| Field | Detail |
|---|---|
| **Description** | Logistics staff monitor dispatched orders from the Shipment Tracking dashboard. |
| **Staff Flow** | **Dashboard** > Sidebar `🚚 Logistics` > `Shipment Tracking` > **Shipment Tracking Dashboard** (KPI cards: Dispatched, In Transit, Out for Delivery, Delivered Today) > Data table below with all shipments > Right-click a row → **"Update Status"** (advance: Dispatched → In Transit → Out for Delivery → Delivered) OR click **"🖨 Generate Delivery Note"** |
| **Grid Columns** | Order ID, Customer, Dispatch Date, Carrier, Tracking Reference, Status (Dispatched / In Transit / Out for Delivery / Delivered / Failed) |
| **Action** | Right-click → "Update Status" to advance shipment status |
| **Flow Step Indicator** | `Shipment Tracking → Filter/Search → Select Shipment → Update Status / Generate Delivery Note → Confirm ✓` |

**FR-STAFF-021 — Generate Delivery Note**

| Field | Detail |
|---|---|
| **Description** | Logistics staff shall generate formal Delivery Notes for orders ready for dispatch. |
| **Staff Flow** | **Dashboard** > Sidebar `📋 Orders` > `Ready for Delivery` (or `🚚 Logistics` > `Shipment Tracking` > select order) > Select order row > Click **"🖨 Generate Delivery Note"** quick-action button > **Delivery Note Preview** opens (auto-populated) > Review content > **"Print"** (system print dialog) or **"Save as PDF"** > Done |
| **Navigation** | `Orders > Ready for Delivery` → select order → Click "Generate Delivery Note" |
| **Content** | Delivery Note ID (auto-generated), Order ID, Customer Name & Address, Item list with serial numbers, Delivery date/time slot, Special instructions, Driver/carrier assignment |
| **Output** | Delivery Note displayed in print preview; printable and savable as PDF |
| **Flow Step Indicator** | `Ready for Delivery → Select Order → Generate Delivery Note → Preview → Print / Save PDF ✓` |

#### 6.4.3 Delivery Confirmation

**FR-STAFF-022 — Confirm Delivery**

| Field | Detail |
|---|---|
| **Description** | Upon receiving the customer's signed reply slip, Logistics Clerks locate the order and mark the delivery as confirmed. |
| **Staff Flow** | **Dashboard** > Sidebar `🚚 Logistics` > `Shipment Tracking` > Locate order (use search/filter by Order ID or Customer Name) > Right-click order row → **"✔ Confirm Delivery"** > **Confirmation Form** opens > Enter: Confirmation Date, Received By (customer name from signed reply slip), Notes > Click **"Confirm & Close"** > Order status updated to `Closed` > Order locked (no further modifications) > Toast confirmation |
| **Navigation** | `Logistics > Shipment Tracking` → locate order → right-click → "Confirm Delivery" |
| **Inputs** | Confirmation Date, Received By (customer name from reply slip), Notes |
| **Processing** | Order status updated to `Delivered` / `Closed`; delivery record updated with confirmation timestamp |
| **Output** | Order moved to closed/delivered status; no further modifications allowed |
| **Flow Step Indicator** | `Shipment Tracking → Search Order → Select Order → Confirm Delivery → Fill Form → Confirm & Close ✓` |

#### 6.4.4 Finance Verification

**FR-STAFF-023 — Accounts Receivable View**

| Field | Detail |
|---|---|
| **Description** | Finance staff view aggregated customer payments from the Accounts Receivable dashboard. |
| **Staff Flow** | **Dashboard** > Click "💰 AR Outstanding: £X" KPI card (or sidebar `💰 Finance` > `Accounts Receivable`) > **AR Dashboard** (KPI cards: Total Outstanding, Overdue >30 Days, Collection Rate %, Paid This Month) > Data table below with all receivables; overdue payments (>30 days) highlighted in **red** > Double-click a row for full order details and payment history |
| **Grid Columns** | Order ID, Customer Name, Order Date, Order Total, Payment Status (Paid / Pending / Overdue), Payment Date, Amount Received |
| **Visual Alert** | Overdue payments (>30 days) highlighted in **red** |
| **Action** | Double-click to view order details and payment history |
| **Flow Step Indicator** | `AR Dashboard → View Receivables Table → Filter (e.g., Overdue) → Click Row for Detail` |

**FR-STAFF-024 — Accounts Payable View**

| Field | Detail |
|---|---|
| **Description** | Finance staff view supplier material costs from the Accounts Payable dashboard. |
| **Staff Flow** | **Dashboard** > Sidebar `💰 Finance` > `Accounts Payable` > **AP Dashboard** (KPI cards: Total Payable, Due This Week, Overdue, Paid This Month) > Data table below; overdue invoices highlighted in **red**, due within 7 days in **amber** > Select an invoice row > Click **"✔ Mark as Paid"** > Enter payment date and reference > Confirm > Invoice status updated to `Paid` |
| **Grid Columns** | Supplier Name, Material, Invoice ID, Invoice Date, Amount Due, Due Date, Payment Status |
| **Visual Alert** | Overdue invoices highlighted in **red**; due within 7 days in **amber** |
| **Action** | "Mark as Paid" to update payment status |
| **Flow Step Indicator** | `AP Dashboard → View Payables Table → Filter (Overdue / Due Soon) → Select Invoice → Mark as Paid → Enter Details → Confirm ✓` |

---

## 7. External Interface Requirements

### 7.1 User Interfaces

| Interface | Description |
|---|---|
| **Customer Kiosk UI** | 1920×1080 touch-optimized WinForms application; borderless, flat design |
| **Staff Desktop UI** | Resizable WinForms application with modern dashboard layout (collapsible sidebar + breadcrumb path bar + KPI card dashboard + flow-guided module pages); minimum resolution 1366×768 |

### 7.2 Hardware Interfaces

| Interface | Description |
|---|---|
| **Touchscreen (Kiosk)** | Capacitive touch input for in-store kiosks; on-screen keyboard for text entry |
| **Printer** | Standard Windows print spooler for receipts, delivery notes, and transfer forms |
| **Barcode Scanner (optional)** | USB HID barcode scanner for inventory management (reserved for future phase) |

### 7.3 Software Interfaces

| Interface | Provider | Protocol | Purpose |
|---|---|---|---|
| **MySQL Database** | MySQL 8.0 | TCP/IP (port 3306) | All data persistence and retrieval |
| **Windows Print Spooler** | Windows OS | Win32 API / `System.Drawing.Printing` | Printing receipts, delivery notes, transfer forms |
| **PDF Generation** | iTextSharp / PdfSharp | In-process library | Saving documents as PDF |
| **File System** | Windows OS | NTFS | Saving user profile data, export files |

### 7.4 Communication Interfaces

| Interface | Description |
|---|---|
| **Client ↔ Database** | Direct TCP/IP connection over port 3306; connection string stored in encrypted `appsettings.json`; connection pooling enabled |
| **Future: REST API** | A RESTful HTTP API layer may be introduced between client and database in a future version to support mobile/web clients |

---

## 8. Non-Functional Requirements

### 8.1 Performance

| ID | Requirement | Target |
|---|---|---|
| **NFR-PERF-001** | Application startup time | Customer app: < 3 seconds; Staff app: < 5 seconds (cold start) |
| **NFR-PERF-002** | Catalog page load (50 products) | < 1 second after initial data fetch |
| **NFR-PERF-003** | Cart price recalculation | < 200 ms after quantity/option change |
| **NFR-PERF-004** | DataGridView population (10,000 rows) | < 2 seconds with virtual mode / pagination |
| **NFR-PERF-005** | Database query execution | 95th percentile < 500 ms for standard CRUD operations |
| **NFR-PERF-006** | Concurrent user support | Support 500 simultaneous users (200 stores × avg 2–3 kiosks + staff) without degradation |

### 8.2 Reliability

| ID | Requirement | Target |
|---|---|---|
| **NFR-REL-001** | Mean Time Between Failures (MTBF) | > 720 hours (30 days of continuous operation) |
| **NFR-REL-002** | Mean Time To Recovery (MTTR) | < 30 minutes for application restart; < 4 hours for database recovery |
| **NFR-REL-003** | Data integrity | ACID-compliant transactions for all order, payment, and inventory operations |
| **NFR-REL-004** | Graceful degradation | If database is unreachable, display clear error message; do not crash |

### 8.3 Security

| ID | Requirement | Detail |
|---|---|---|
| **NFR-SEC-001** | Password storage | Passwords hashed using BCrypt with work factor ≥ 12 |
| **NFR-SEC-002** | Input validation | All user inputs validated server-side (database constraints) and client-side; SQL injection prevented via parameterized queries |
| **NFR-SEC-003** | Access control | Role-based: `customer`, `cs_staff`, `production_clerk`, `inventory_staff`, `logistics_staff`, `finance_staff`, `admin` |
| **NFR-SEC-004** | Session management | Application-level session with inactivity timeout (30 minutes for staff, 60 minutes for customer kiosk) |
| **NFR-SEC-005** | Connection string protection | Database credentials stored encrypted (DPAPI or Azure Key Vault equivalent); never hard-coded |
| **NFR-SEC-006** | Audit trail | All staff actions logged: who did what, when, and from which workstation (insert/update/delete on critical tables) |
| **NFR-SEC-007** | Data at rest | Database files encrypted via MySQL tablespace encryption (InnoDB) |

### 8.4 Usability

| ID | Requirement | Detail |
|---|---|---|
| **NFR-USE-001** | Learnability | Staff shall be productive within 30 minutes of first use, aided by the intuitive dashboard layout and breadcrumb path navigation |
| **NFR-USE-002** | Efficiency | Customer checkout completed in ≤ 5 clicks from product page |
| **NFR-USE-003** | Error prevention | Confirmation dialogs for destructive actions (delete, cancel order, reject application) |
| **NFR-USE-004** | Feedback | All actions > 500 ms shall display a progress indicator (spinner or progress bar) |

### 8.5 Maintainability

| ID | Requirement | Detail |
|---|---|---|
| **NFR-MAIN-001** | Code organization | Three-project solution: Core Class Library, Customer App, Staff App |
| **NFR-MAIN-002** | Naming conventions | Follow Microsoft C# coding conventions; PascalCase for public members, camelCase for private |
| **NFR-MAIN-003** | Documentation | XML doc comments on all public methods; this SRS as living documentation |
| **NFR-MAIN-004** | Configuration | All configurable values (thresholds, discount rates, connection strings) externalized to `appsettings.json` |
| **NFR-MAIN-005** | Logging | Structured logging (Serilog) for all exceptions and key business events |

### 8.6 Availability

| ID | Requirement | Detail |
|---|---|---|
| **NFR-AVAIL-001** | System uptime | 99.5% during business hours (08:00–20:00, 7 days/week) |
| **NFR-AVAIL-002** | Scheduled maintenance | Permitted weekly Sunday 02:00–04:00 |
| **NFR-AVAIL-003** | Database backup | Full backup daily; incremental backup every 6 hours; point-in-time recovery via binary logs |

---

## 9. Logical Database Requirements

### 9.1 Entity Overview

The centralized MySQL database shall contain the following major entity groups:

```
┌──────────────────────────────────────────────────────────────────┐
│                    MYSQL DATABASE (plf_management)                │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────────┐     │
│  │  Account  │  │  Catalog │  │  Orders  │  │  Production  │     │
│  │  Entities │  │  Entities│  │  Entities│  │   Entities   │     │
│  ├──────────┤  ├──────────┤  ├──────────┤  ├──────────────┤     │
│  │ customer │  │ product  │  │ order    │  │ production_  │     │
│  │ address  │  │ category │  │ order_   │  │   item       │     │
│  │ b2b_app  │  │ material │  │   item   │  │ serial_number│     │
│  │          │  │ product_ │  │ payment  │  │   _registry  │     │
│  │          │  │  option  │  │ delivery │  │ production_  │     │
│  │          │  │ custom_  │  │ receipt  │  │   step_log   │     │
│  │          │  │  design  │  │          │  │              │     │
│  └──────────┘  └──────────┘  └──────────┘  └──────────────┘     │
│                                                                   │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────────┐     │
│  │  Support │  │ Inventory│  │ Logistics│  │   Finance    │     │
│  │  Entities│  │  Entities│  │  Entities│  │   Entities   │     │
│  ├──────────┤  ├──────────┤  ├──────────┤  ├──────────────┤     │
│  │ ticket   │  │ raw_     │  │ delivery │  │ accounts_    │     │
│  │ message  │  │  material│  │  _schedule│  │  receivable  │     │
│  │          │  │ finished │  │ shipment │  │ accounts_    │     │
│  │          │  │  _good   │  │ delivery │  │  payable     │     │
│  │          │  │ material │  │  _note   │  │              │     │
│  │          │  │  _request│  │ delivery │  │              │     │
│  │          │  │ transfer │  │  _confirm│  │              │     │
│  │          │  │  _form   │  │          │  │              │     │
│  └──────────┘  └──────────┘  └──────────┘  └──────────────┘     │
│                                                                   │
│  ┌──────────────────────────────────────────────────────────┐    │
│  │  Configuration Entities                                   │    │
│  │  system_config | staff_user | role | audit_log           │    │
│  └──────────────────────────────────────────────────────────┘    │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
```

### 9.2 Key Data Entities

#### 9.2.1 Account Entities

**`customer`**
| Column | Type | Constraints |
|---|---|---|
| `customer_id` | INT | PK, AUTO_INCREMENT |
| `email` | VARCHAR(255) | UNIQUE, NOT NULL |
| `password_hash` | VARCHAR(255) | NOT NULL (BCrypt) |
| `full_name` | VARCHAR(150) | NOT NULL |
| `phone` | VARCHAR(20) | |
| `tier` | ENUM('B2C','B2B') | DEFAULT 'B2C' |
| `company_name` | VARCHAR(255) | NULLABLE |
| `b2b_status` | ENUM('None','Pending','Approved','Rejected') | DEFAULT 'None' |
| `b2b_rejection_reason` | TEXT | |
| `b2b_approved_date` | DATETIME | |
| `created_at` | DATETIME | DEFAULT NOW() |
| `last_login` | DATETIME | |

**`address`**
| Column | Type | Constraints |
|---|---|---|
| `address_id` | INT | PK, AUTO_INCREMENT |
| `customer_id` | INT | FK → customer |
| `address_type` | ENUM('Shipping','Billing') | NOT NULL |
| `line1` | VARCHAR(255) | NOT NULL |
| `line2` | VARCHAR(255) | |
| `city` | VARCHAR(100) | NOT NULL |
| `postcode` | VARCHAR(20) | NOT NULL |
| `is_default` | BOOLEAN | DEFAULT FALSE |

#### 9.2.2 Catalog Entities

**`product`**
| Column | Type | Constraints |
|---|---|---|
| `product_id` | INT | PK, AUTO_INCREMENT |
| `name` | VARCHAR(200) | NOT NULL |
| `description` | TEXT | |
| `category_id` | INT | FK → category |
| `base_price` | DECIMAL(10,2) | NOT NULL |
| `image_path` | VARCHAR(500) | |
| `is_customizable` | BOOLEAN | DEFAULT FALSE |
| `is_active` | BOOLEAN | DEFAULT TRUE |

**`product_option`** (customization options)
| Column | Type | Constraints |
|---|---|---|
| `option_id` | INT | PK, AUTO_INCREMENT |
| `product_id` | INT | FK → product |
| `option_name` | VARCHAR(100) | (e.g., "Wood Type", "Dimensions") |
| `option_value` | VARCHAR(255) | (e.g., "Oak", "100×50×45") |
| `price_modifier` | DECIMAL(10,2) | DEFAULT 0.00 |

#### 9.2.3 Order Entities

**`order`**
| Column | Type | Constraints |
|---|---|---|
| `order_id` | INT | PK, AUTO_INCREMENT |
| `customer_id` | INT | FK → customer |
| `order_date` | DATETIME | DEFAULT NOW() |
| `status` | ENUM('Pending','Paid','In Production','Production Complete','Ready for Delivery','Dispatched','Delivered','Closed','Cancelled') | DEFAULT 'Pending' |
| `subtotal` | DECIMAL(10,2) | |
| `discount_amount` | DECIMAL(10,2) | DEFAULT 0.00 |
| `total` | DECIMAL(10,2) | |
| `delivery_method` | ENUM('Standard','Express','Pickup') | |
| `delivery_date` | DATE | |
| `delivery_time_slot` | VARCHAR(50) | (e.g., "9:00–12:00") |
| `shipping_address_id` | INT | FK → address |

**`order_item`**
| Column | Type | Constraints |
|---|---|---|
| `order_item_id` | INT | PK, AUTO_INCREMENT |
| `order_id` | INT | FK → order |
| `product_id` | INT | FK → product |
| `quantity` | INT | NOT NULL |
| `unit_price` | DECIMAL(10,2) | |
| `customization_detail` | TEXT | (JSON or pipe-delimited selected options) |

#### 9.2.4 Production Entities

**`production_item`**
| Column | Type | Constraints |
|---|---|---|
| `production_item_id` | INT | PK, AUTO_INCREMENT |
| `order_item_id` | INT | FK → order_item |
| `serial_number` | VARCHAR(9) | UNIQUE, format `[A-Z]{2}[0-9]{7}` |
| `current_step` | TINYINT | DEFAULT 1, range 1–8 |
| `step_name` | VARCHAR(20) | (tapping, cutting, f_jointing, drilling, sanding, painting, varnishing, drying) |
| `status` | ENUM('In Production','Complete','Delivered') | DEFAULT 'In Production' |
| `started_at` | DATETIME | |
| `completed_at` | DATETIME | |

**`production_step_log`**
| Column | Type | Constraints |
|---|---|---|
| `log_id` | INT | PK, AUTO_INCREMENT |
| `production_item_id` | INT | FK → production_item |
| `step_number` | TINYINT | |
| `step_name` | VARCHAR(20) | |
| `completed_by` | INT | FK → staff_user |
| `completed_at` | DATETIME | DEFAULT NOW() |

#### 9.2.5 Inventory Entities

**`raw_material`**
| Column | Type | Constraints |
|---|---|---|
| `material_id` | INT | PK, AUTO_INCREMENT |
| `name` | VARCHAR(150) | NOT NULL |
| `category` | VARCHAR(100) | |
| `current_stock` | DECIMAL(10,2) | DEFAULT 0 |
| `unit` | VARCHAR(20) | (kg, sheets, liters, m³) |
| `reorder_threshold` | DECIMAL(10,2) | |
| `supplier` | VARCHAR(150) | |

**`material_request`**
| Column | Type | Constraints |
|---|---|---|
| `request_id` | INT | PK, AUTO_INCREMENT |
| `material_id` | INT | FK → raw_material |
| `requested_by` | INT | FK → staff_user |
| `quantity` | DECIMAL(10,2) | NOT NULL |
| `urgency` | ENUM('Normal','High','Critical') | DEFAULT 'Normal' |
| `required_by_date` | DATE | |
| `status` | ENUM('Pending','Fulfilled','Partial','Rejected') | DEFAULT 'Pending' |

**`transfer_form`**
| Column | Type | Constraints |
|---|---|---|
| `transfer_id` | INT | PK, AUTO_INCREMENT |
| `tracking_id` | VARCHAR(20) | UNIQUE, format `TRF-YYYYMMDD-NNNN` |
| `transfer_type` | ENUM('Raw Materials','Finished Goods') | |
| `from_location` | VARCHAR(150) | |
| `to_location` | VARCHAR(150) | |
| `status` | ENUM('Pending Authorization','Authorized','Completed') | DEFAULT 'Pending Authorization' |
| `authorized_by` | INT | FK → staff_user, NULLABLE |
| `created_at` | DATETIME | DEFAULT NOW() |

#### 9.2.6 Support Entities

**`ticket`**
| Column | Type | Constraints |
|---|---|---|
| `ticket_id` | INT | PK, AUTO_INCREMENT |
| `customer_id` | INT | FK → customer |
| `subject` | VARCHAR(255) | NOT NULL |
| `status` | ENUM('Open','Awaiting Customer Reply','Awaiting Staff Reply','Resolved') | DEFAULT 'Open' |
| `linked_order_id` | INT | FK → order, NULLABLE |
| `created_at` | DATETIME | DEFAULT NOW() |
| `resolved_at` | DATETIME | |

**`message`**
| Column | Type | Constraints |
|---|---|---|
| `message_id` | INT | PK, AUTO_INCREMENT |
| `ticket_id` | INT | FK → ticket |
| `sender_type` | ENUM('Customer','Staff') | |
| `sender_id` | INT | (customer_id or staff_user_id) |
| `body` | TEXT | NOT NULL |
| `sent_at` | DATETIME | DEFAULT NOW() |

#### 9.2.7 Logistics Entities

**`delivery_note`**
| Column | Type | Constraints |
|---|---|---|
| `note_id` | INT | PK, AUTO_INCREMENT |
| `note_number` | VARCHAR(20) | UNIQUE, auto-generated |
| `order_id` | INT | FK → order |
| `carrier` | VARCHAR(100) | |
| `tracking_reference` | VARCHAR(100) | |
| `dispatched_at` | DATETIME | |
| `delivery_status` | ENUM('Dispatched','In Transit','Out for Delivery','Delivered','Failed') | DEFAULT 'Dispatched' |

**`delivery_confirmation`**
| Column | Type | Constraints |
|---|---|---|
| `confirmation_id` | INT | PK, AUTO_INCREMENT |
| `delivery_note_id` | INT | FK → delivery_note |
| `confirmed_by_staff` | INT | FK → staff_user |
| `received_by` | VARCHAR(150) | (name from signed reply slip) |
| `confirmed_at` | DATETIME | DEFAULT NOW() |
| `notes` | TEXT | |

#### 9.2.8 Finance Entities

**`accounts_receivable`** (view/derived from `order` + `payment`)
| Column | Type | Constraints |
|---|---|---|
| `order_id` | INT | FK → order |
| `payment_status` | ENUM('Paid','Pending','Overdue') | Computed from `payment` records |
| `amount_due` | DECIMAL(10,2) | |
| `amount_received` | DECIMAL(10,2) | |

**`accounts_payable`** (view/derived from `material_request` fulfillment)
| Column | Type | Constraints |
|---|---|---|
| `payable_id` | INT | PK, AUTO_INCREMENT |
| `supplier` | VARCHAR(150) | |
| `invoice_id` | VARCHAR(50) | |
| `amount` | DECIMAL(10,2) | |
| `due_date` | DATE | |
| `payment_status` | ENUM('Pending','Paid','Overdue') | DEFAULT 'Pending' |

#### 9.2.9 Staff & Configuration Entities

**`staff_user`**
| Column | Type | Constraints |
|---|---|---|
| `staff_id` | INT | PK, AUTO_INCREMENT |
| `username` | VARCHAR(50) | UNIQUE, NOT NULL |
| `password_hash` | VARCHAR(255) | NOT NULL |
| `full_name` | VARCHAR(150) | NOT NULL |
| `role` | ENUM('cs_staff','production_clerk','inventory_staff','logistics_staff','finance_staff','admin') | NOT NULL |
| `is_active` | BOOLEAN | DEFAULT TRUE |
| `last_login` | DATETIME | |

**`system_config`**
| Column | Type | Constraints |
|---|---|---|
| `config_key` | VARCHAR(100) | PK |
| `config_value` | VARCHAR(500) | NOT NULL |
| `description` | VARCHAR(255) | |

Key configuration entries:
- `B2B_Minimum_Sales_Threshold` — decimal value
- `B2B_Discount_Rate` — percentage (e.g., `5.00`)
- `Serial_Number_Last_Alpha` — last alpha prefix used
- `Serial_Number_Last_Numeric` — last numeric value used

**`audit_log`**
| Column | Type | Constraints |
|---|---|---|
| `audit_id` | BIGINT | PK, AUTO_INCREMENT |
| `staff_id` | INT | FK → staff_user |
| `action` | VARCHAR(50) | (INSERT, UPDATE, DELETE) |
| `table_name` | VARCHAR(100) | |
| `record_id` | INT | |
| `old_values` | TEXT | (JSON) |
| `new_values` | TEXT | (JSON) |
| `ip_address` | VARCHAR(45) | |
| `created_at` | DATETIME | DEFAULT NOW() |

---

## 10. Appendices

### A. Use Case Diagrams

#### A.1 Customer Front-End Use Cases

```
┌─────────────────────────────────────────────────────────┐
│                  CUSTOMER FRONT-END                      │
│                                                          │
│  ┌──────────────┐    ┌──────────────────────┐           │
│  │   Register   │    │   Browse Catalog     │           │
│  │   Account    │    │   (Filter/Search)    │           │
│  └──────┬───────┘    └──────────┬───────────┘           │
│         │                       │                        │
│  ┌──────▼───────┐    ┌──────────▼───────────┐           │
│  │  Apply for   │    │  Customize Product   │           │
│  │  B2B Status  │    │  (Options/Dimensions)│           │
│  └──────────────┘    └──────────┬───────────┘           │
│                                 │                        │
│                        ┌────────▼────────┐              │
│                        │  Manage Cart    │              │
│                        │  (Add/Remove)   │              │
│                        └────────┬────────┘              │
│                                 │                        │
│                        ┌────────▼────────┐              │
│                        │   Checkout      │              │
│                        │  (5-step wizard)│              │
│                        └────────┬────────┘              │
│                                 │                        │
│              ┌──────────────────┼──────────────┐        │
│              │                  │               │        │
│     ┌────────▼──────┐  ┌───────▼──────┐  ┌─────▼─────┐ │
│     │  View Receipt │  │ Message CS   │  │  View     │ │
│     │  Print / PDF  │  │ (Mailbox)    │  │  Dashboard│ │
│     └───────────────┘  └──────────────┘  └───────────┘ │
│                                                          │
└─────────────────────────────────────────────────────────┘
```

#### A.2 Staff Back-End Use Cases (by Role)

```
┌──────────────────────────────────────────────────────────────┐
│                     STAFF BACK-END (ERP)                      │
│                                                               │
│  ADMIN                CS STAFF           PRODUCTION CLERK     │
│  ┌───────────┐       ┌───────────┐       ┌───────────────┐   │
│  │Approve B2B│       │View Inbox │       │View Prod. Queue│  │
│  │Reject B2B │       │Reply to   │       │Advance Step    │  │
│  │Manage Users│      │  Customer │       │Gen Serial No.  │  │
│  └───────────┘       │Launch Order      │Log Completion  │   │
│                       └───────────┘       └───────────────┘   │
│                                                               │
│  INVENTORY STAFF      LOGISTICS STAFF     FINANCE STAFF       │
│  ┌───────────────┐   ┌───────────────┐   ┌───────────────┐   │
│  │View Stock     │   │View Delivery  │   │View AR        │   │
│  │Procurement    │   │  Schedule     │   │View AP        │   │
│  │Process Req.   │   │Track Shipments│   │Mark Paid      │   │
│  │Generate       │   │Gen Delivery   │   └───────────────┘   │
│  │Transfer Forms │   │  Note         │                        │
│  │Authorize      │   │Confirm        │                        │
│  │Transfers      │   │  Delivery     │                        │
│  └───────────────┘   └───────────────┘                        │
│                                                               │
└──────────────────────────────────────────────────────────────┘
```

### B. Business Rules Summary

| Rule ID | Description |
|---|---|
| **BR-001** | New accounts default to `B2C` tier. B2B tier requires staff approval of company name. |
| **BR-002** | B2B bulk discount applies automatically when cart subtotal ≥ `MinimumSalesThreshold` (configurable). |
| **BR-003** | Discount rate is a configurable percentage stored in `system_config`. |
| **BR-004** | Production steps must be completed sequentially (1→8); skipping steps is not permitted. |
| **BR-005** | A serial number (`[A-Z]{2}[0-9]{7}`) is generated when a production item enters Step 1. |
| **BR-006** | Serial numbers must be unique system-wide. |
| **BR-007** | Transfer forms require authorization before inventory is adjusted. |
| **BR-008** | Delivery is marked "Confirmed/Closed" only upon receipt of customer's signed reply slip. |
| **BR-009** | Customer accounts are locked for 15 minutes after 5 consecutive failed login attempts. |
| **BR-010** | Staff sessions timeout after 30 minutes of inactivity; customer kiosk sessions after 60 minutes. |
| **BR-011** | Orders marked "Closed" cannot be modified. |
| **BR-012** | Raw material rows highlight red when `current_stock < reorder_threshold`. |
| **BR-013** | Accounts receivable payments > 30 days past due highlight red. |
| **BR-014** | Accounts payable invoices due within 7 days highlight amber; past due highlight red. |
| **BR-015** | A ticket marked "Resolved" by either party cannot receive further replies. |

---

## Document Control

| Version | Date | Author | Changes |
|---|---|---|---|
| 1.0 | 2026-06-17 | SDP Development Team | Initial SRS document |

---

**End of Document**

*This SRS defines the complete requirements for the Premium Living Furniture Co. Ltd. Management System. All subsequent design, development, and testing activities shall reference and trace back to the requirements enumerated herein.*
