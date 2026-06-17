# Software Requirements Specification Report

## Premium Living Furniture Co. Ltd. Management System

---

| Field | Value |
|---|---|
| **Institution** | Hong Kong Institute of Information Technology (HKIT) |
| **Programme** | Higher Diploma in Software Engineering (IT114105) |
| **Modules** | ITP4915M System Development Project, ITP4510, ITP4522, ITP4523M |
| **Academic Year** | AY2025/26 |
| **Document Version** | 1.0 |
| **Date** | June 2026 |
| **Project Group** | [Group Number / Student Names] |

---

## Revision History

| Version | Date | Author | Description |
|---|---|---|---|
| 1.0 | June 2026 | Project Team | Initial Requirements Specification Report |

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Current Situation and Problem Statement](#2-current-situation-and-problem-statement)
3. [Proposed System Overview](#3-proposed-system-overview)
4. [UI/UX Design Specifications](#4-uiux-design-specifications)
5. [Functional Requirements](#5-functional-requirements)
6. [Non-Functional Requirements](#6-non-functional-requirements)
7. [User Roles and Permissions Matrix](#7-user-roles-and-permissions-matrix)
8. [Initial Design Models](#8-initial-design-models)
9. [Business Rules Summary](#9-business-rules-summary)
10. [Project Schedule](#10-project-schedule)
11. [Constraints and Assumptions](#11-constraints-and-assumptions)
12. [Appendices](#12-appendices)

---

## 1. Introduction

### 1.1 Purpose

This Software Requirements Specification (SRS) document defines the functional and non-functional requirements for the **Premium Living Furniture Co. Ltd. Management System** — a centralized computerized platform replacing fragmented departmental systems. It is prepared for Stage 1 submission (Weeks 1–4) of the PBL project and satisfies the case study deliverable requirements for a Requirements Specification Report (case study §9.1.1).

### 1.2 Scope

The system comprises a **single C# Windows Forms desktop application** deployed across 200 in-store kiosks and internal staff workstations, backed by a centralized **MySQL 8.0** database.

**In scope:**

- Public web-store-style product browsing (no login required)
- Customer account, ordering, customization, checkout, and support mailbox (login required for protected actions)
- Staff ERP modules: B2B approval, order/production, inventory, logistics, finance, and CS mailbox (all management functions login required)
- Windows path-based UI for staff action workflows

**Out of scope for this SRS** (deferred to Design Specification Report):

- Detailed database DDL
- Class diagrams and sequence diagrams
- Unit/integration test cases
- ITP4523M marketing website (parallel deliverable in Stage 3)

### 1.3 Definitions and Acronyms

| Term | Definition |
|---|---|
| B2B | Business-to-Business corporate customer |
| B2C | Business-to-Consumer individual customer |
| ERP | Enterprise Resource Planning |
| CS | Customer Service |
| FR | Functional Requirement |
| NFR | Non-Functional Requirement |
| Path UI | Windows Explorer-style address bar showing the current action workflow |
| Kiosk | In-store self-service touchscreen terminal |

### 1.4 References

1. *Project Brief of PBL Students version 2526-V2* — HKIT, AY2025/26
2. *Case Study 2526* — ITP4915M System Development Project
3. IEEE Std 830-1998 — Recommended Practice for Software Requirements Specifications

### 1.5 Company Background

Premium Living Furniture Co. Ltd., established in 2012, is a Hong Kong-headquartered manufacturer of high-quality furniture operating four factories across Mainland China, Vietnam, Thailand, and the Philippines. The company employs 1,500 home planning specialists across **200 physical stores worldwide** and is transitioning from a B2C-only model to simultaneous B2B and B2C operations. The IT department has mandated a centralized system built with **C# and MySQL** to replace separate departmental computer systems (case study §6.1, §7.7).

### 1.6 Document Overview

Sections 2–3 describe current problems and the proposed solution. Sections 4–7 define UI, functional, non-functional, and role requirements. Section 8 provides initial design models. Sections 9–12 cover business rules, schedule, constraints, and appendices.

---

## 2. Current Situation and Problem Statement

### 2.1 Driving Question

*How can an organization benefit from a central computerized management system?* (PBL Project Brief)

Premium Living Furniture Co. Ltd. currently relies on fragmented, manual, and email-based processes across departments. This causes operational delays, poor customer experience, and inability to scale across 200 stores.

### 2.2 Operational Problems

| ID | Problem Area | Current Pain (Case Study) | Impact | Proposed Solution |
|---|---|---|---|---|
| P-01 | Inventory (§8.1) | Material requests sent via non-trackable email; missing urgency and delivery dates | Production delays, stock shortages | Digital trackable material requests with urgency and required delivery date |
| P-02 | Customer Service (§8.2) | Complaints handled by phone only; no centralized logging or escalation | Inconsistent follow-up, prolonged resolution | In-app CS mailbox with ticket lifecycle and conversation history |
| P-03 | Sales (§8.3) | Staff cannot modify delivery dates or quantities; must email Logistics | Delays, order inaccuracies | Staff path-based order editing from CS mailbox with role-based access |
| P-04 | Fragmented Systems (§6.2, §7.7) | Separate departmental computer systems with no single source of truth | Data inconsistency, duplicated effort | Centralized MySQL database with unified WinForms application |
| P-05 | Customer Experience | No self-service digital channel in stores; customers cannot browse or order independently | Lost sales opportunity at kiosks | Public web-store browse + login-gated purchase flow on in-store kiosks |
| P-06 | Production Tracking | Manual production step tracking; serial numbers assigned inconsistently | Poor traceability, warranty issues | Automated 8-step production tracking with system-generated serial numbers |
| P-07 | Logistics | Paper-based delivery notes and reply slips with manual confirmation | Delayed delivery closure | Digital delivery notes, shipment tracking, and reply-slip confirmation workflow |
| P-08 | Finance | No aggregated AR/AP view for cash flow optimization | Poor treasury visibility | Finance module with accounts receivable and payable dashboards |

### 2.3 Terms of Reference Note

The case study Terms of Reference (§9) initially scope investigation to delivery services. Management has approved an **open-ended system extension** to cover the full order-to-delivery lifecycle, as the delivery problems are symptoms of upstream fragmentation in orders, production, and inventory.

---

## 3. Proposed System Overview

### 3.1 System Objectives

1. Provide a **public web-store experience** on in-store kiosks so customers can browse products without logging in.
2. Require **customer login only for protected actions** (add to cart, checkout, account management, support mailbox).
3. Require **staff login for all management functions** with no public access to ERP modules.
4. Centralize all operational data in a single MySQL database.
5. Enable staff to execute workflows through a **Windows path UI** where each path segment represents the current action context.
6. Support B2B corporate membership with approval workflow and bulk discount pricing.

### 3.2 System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│              PLF Management System (Single WinForms App)         │
├──────────────────────────────┬──────────────────────────────────┤
│   PUBLIC ZONE (No Login)     │   AUTHENTICATED ZONES (Login)    │
│   • Home / Landing           │   Customer Shell (B2C / B2B)     │
│   • Product Catalog Browse   │   • Cart, Checkout, Account      │
│   • Product Detail (view)    │   • Support Mailbox              │
│   • Search & Filter          │                                  │
│                              │   Staff Shell (All Roles)        │
│   Login prompt on protected  │   • Path-based ERP workflows     │
│   actions (Add to Cart, etc.)│   • All management functions   │
└──────────────────────────────┴──────────────────────────────────┘
                              │
                              ▼
                    ┌──────────────────┐
                    │   MySQL 8.0 DB   │
                    │ (Single Source   │
                    │  of Truth)       │
                    └──────────────────┘
```

**Authentication flow:**

1. Application launches to **Public Home** (web-store landing page).
2. Customer browses catalog freely — no credentials required.
3. When customer attempts a **protected action** (add to cart, view cart, checkout, account, support), system displays **Login / Register** dialog.
4. After successful customer login, customer shell unlocks protected features; browsing continues seamlessly.
5. Staff workstations launch directly to **Staff Login** (management functions always require authentication).
6. After staff login, staff shell loads with Windows path-based action UI.

*See diagram: `docs/diagrams/login-fork.mmd`*

### 3.3 Technology Stack

| Layer | Technology |
|---|---|
| Language | C# 12.0 |
| Runtime | .NET 8.0 (LTS) |
| UI Framework | Windows Forms (custom modern/web-style controls) |
| Database | MySQL 8.0 |
| Data Access | ADO.NET + MySqlConnector |
| Authentication | BCrypt password hashing |
| Logging | Serilog |
| Document Preview | WebView2 (optional, for design document viewing) |

### 3.4 Deployment Model

| Deployment Target | Entry Point | UI Mode |
|---|---|---|
| In-store kiosk (200 stores) | Public Home (fullscreen) | Touch-optimized web-store UI; login on protected actions |
| HQ / department PC | Staff Login screen | Staff path-based management UI |
| Same installer | `PLF.ManagementSystem.exe` | Role and entry context determine experience |

---

## 4. UI/UX Design Specifications

### 4.1 General Design Philosophy

The Premium Living Furniture Management System requires a **dual-paradigm User Interface** built within a **single C# Windows Forms application**.

| Paradigm | Audience | Design Priority |
|---|---|---|
| **Customer-Facing UI** | B2C / B2B customers on in-store kiosks and desktop | Modern, self-service, touch-friendly e-commerce experience |
| **Staff-Facing UI** | Internal departments (CS, Production, Inventory, Logistics, Finance) | Data density, workflow clarity, rapid navigation via a modern SaaS-style dashboard with path-based logic |

Both paradigms share a unified visual language — flat design, anti-aliased rendering, and custom-painted controls — while optimising for their distinct usage contexts. The application uses a **single master container Form** with dynamic `UserControl` swapping (see §4.4), not multiple overlapping popup windows.

**Authentication zones:**

| Zone | Login Required | Entry |
|---|---|---|
| Public web store | No | Application launch (kiosk) or public home |
| Customer protected actions | Yes | Triggered on add to cart, cart, checkout, account, support |
| Staff management | Yes (always) | Staff workstation launch |

---

### 4.2 Customer Front-End (Kiosk & Desktop)

**Design Paradigm:** Modern Web-Store & Self-Service Kiosk.

#### Visual Style

- Flat design utilizing **large product imagery**, **rounded product cards**, and a **minimalist colour palette**.
- Native Windows chrome (title bars, minimize/maximize buttons) will be hidden (`FormBorderStyle = None`) to create an immersive, fullscreen kiosk application.
- Hero banners, category shortcuts, and a prominent **Sign In** affordance on the public landing page.
- Typography: modern sans-serif; consistent spacing scale; subtle shadows on cards only.

#### Touch-First Ergonomics

- All interactive elements (buttons, quantity selectors, navigation tabs) must have a **minimum touch target size of 48×48 pixels** to ensure usability on physical store kiosks across 200 stores.
- On-screen keyboard supported for text entry fields on kiosk hardware.

#### Interaction Flow

The layout will **minimise deep menu diving**. The user will experience a continuous, linear flow:

```
Product Gallery → Customization Panel → Slide-out Shopping Cart → Multi-step Checkout Wizard
```

| Stage | Behaviour |
|---|---|
| **Public browse** | Landing page, catalog gallery, search/filter, product detail — **no login required** |
| **Login gate** | Modal overlay on protected actions (Add to Cart, View Cart, Checkout, My Account, Support); user may cancel and continue browsing |
| **Post-login** | Dashboard, full customization, slide-out cart, checkout wizard, support mailbox |

**Protected vs. public actions:**

| Action | Login Required |
|---|---|
| Browse catalog | No |
| View product details | No |
| Search / filter | No |
| Add to cart | **Yes** |
| View / edit cart | **Yes** |
| Checkout | **Yes** |
| Account / order history | **Yes** |
| Support mailbox | **Yes** |

#### Post-Login Modules

| Module | Description |
|---|---|
| **Dashboard** | Order history, tracking statuses, spending statistics |
| **Customization Engine** | Materials, dimensions, colours; real-time pricing; design document viewer |
| **Shopping Cart** | Slide-out panel with line items; B2B bulk discount auto-applied when eligible |
| **Checkout Wizard** | Step indicator: Address → Delivery Method → Date/Time Slot → Payment → Receipt |
| **Account** | Profile, saved billing/shipping addresses (auto-fill at checkout) |
| **Support Mailbox** | Compose messages, view threads, reply, mark resolved |

**Usability target:** ≤ 5 clicks from product page to purchase completion (after login).

*See diagram: `docs/diagrams/customer-screen-flow.mmd`*

---

### 4.3 Staff Back-End (Modern ERP Dashboard)

**Design Paradigm:** Path-Based Enterprise Workspace.

Instead of relying on standard, dated Windows File Explorer visuals, the staff interface will utilise the **logic of a file explorer** wrapped in a **modern web-application (SaaS) aesthetic**. All management functions require staff login.

#### The Navigation Anchor (Left Sidebar)

A sleek, **dark or muted-light collapsible sidebar** containing high-level modules with clean iconography:

- Clients, Sales, Production, Inventory, Logistics, Finance, Support, Catalog

Sidebar collapses to icon-only mode to maximise workspace area on smaller staff displays.

#### Interactive Breadcrumb Trail (Top Header)

Replaces the traditional Windows address bar. Dynamically displays the **current action path** — each segment represents a workflow step, not merely a folder label:

```
Sales > Orders > #1042 > Adjust Delivery
PLF Management > Clients > Pending B2B > Application #55 > Approve
PLF Management > Production > Order #1042 > Step 3 Drilling
```

Each segment of the breadcrumb is a **clickable button**, allowing staff to instantly jump back a step in the action hierarchy.

#### Contextual Action Ribbon

Action buttons (e.g., **Approve**, **Save Changes**, **Generate Delivery Note**, **Reply**, **Reject**) render dynamically on the **top right of the breadcrumb bar**, exposing only the actions relevant to the **current, deepest path segment**.

#### Modern Data Grids

Standard `DataGridView` controls will be heavily styled:

- Harsh vertical spreadsheet lines **removed**
- Generous row padding, clean white backgrounds, subtle horizontal dividers
- Sortable columns; double-click row opens detail `UserControl` in workspace

#### Status Indicators

Text-based statuses (e.g., "Pending", "In Production") will be replaced or accompanied by **Status Pills** — rounded, colour-coded badges — so staff can assess operational states at a glance.

| Status | Pill Colour (example) |
|---|---|
| Pending | Amber |
| In Production | Blue |
| Ready for Delivery | Green |
| Low Stock Alert | Red |
| Closed | Grey |

#### Staff Catalog Access

Staff can navigate to **Catalog** from the sidebar to browse the same product gallery as customers (read-only for non-sales roles; useful for CS order support).

**Usability target:** ≤ 3 clicks to complete any single staff workflow.

*See diagrams: `docs/diagrams/staff-path-navigation.mmd`, `docs/diagrams/staff-path-action.mmd`*

---

### 4.4 Technical UI Implementation (Native WinForms)

To achieve this modern aesthetic **without relying on heavy third-party web frameworks**, the UI will be built utilising native C# capabilities and **GDI+ rendering**.

#### Custom Control Rendering

Key UI elements (rounded buttons, status pills, product cards, sidebar items) will be created by **inheriting from standard WinForms controls** and overriding the `OnPaint` method:

- `GraphicsPath` used to draw rounded corners
- `e.Graphics.SmoothingMode = SmoothingMode.AntiAlias` strictly enforced for smooth, modern edges
- Custom colour tokens defined in a shared theme class (background, accent, text, pill colours)

#### Single-Window Architecture

The system will **not** rely on opening multiple overlapping popup windows (`Form` instances). Instead:

- One **master container `Form`** per shell (Customer shell / Staff shell)
- Login gate rendered as a modal overlay `UserControl` or borderless child panel — not a separate `Form`

#### Dynamic View Swapping (SPA Behaviour)

Distinct screens (Catalog, Order List, Inventory Monitor, Checkout Wizard steps) will be built as **`UserControl` instances**. Navigation logic will:

1. Clear the main workspace `Panel`
2. Load the target `UserControl` into the panel
3. Update breadcrumb path and contextual action ribbon

This mirrors the seamless page-load behaviour of a **Single Page Application (SPA)** while remaining fully native WinForms.

#### Optional WebView2

`WebView2` may be used **only** for rich design document preview (PDF/image uploads from Design Department) — all primary navigation and data interaction remains native.

---

### 4.5 Accessibility and Operational Constraints

| Constraint | Requirement |
|---|---|
| Minimum resolution | 1920×1080 (kiosk); 1280×720 (staff PC minimum) |
| DPI scaling | Per-monitor DPI aware (WinForms high-DPI) |
| Kiosk idle timeout | 60 minutes → return to public home / attract screen |
| Kiosk session reset | Clear cart and return to public home after idle timeout |
| Staff session timeout | 30 minutes inactivity → return to staff login |
| Account lockout | 5 failed login attempts → 15-minute lockout |
| On-screen keyboard | Supported on kiosk for text entry fields |

---

## 5. Functional Requirements

### 5.1 Customer — Public Zone

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-C-01 | The system shall display a public landing page with featured products and category navigation without requiring login. | Must | Unauthenticated user sees home page within 2 seconds of launch. |
| FR-C-02 | The system shall allow unauthenticated users to browse the full product catalog with search and filter. | Must | User can view all active products, apply filters, and open product detail pages without login. |
| FR-C-03 | The system shall display a login/register dialog when an unauthenticated user attempts a protected action (add to cart, view cart, checkout, account, support). | Must | Protected action triggers modal; user can login, register, or cancel to continue browsing. |
| FR-C-04 | The system shall allow the user to continue browsing the catalog after cancelling the login dialog without data loss of the current browse session. | Must | Cancel returns to previous catalog/product view. |

### 5.2 Customer — Account and Membership

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-C-05 | The system shall allow users to register a new account with email, password, and contact information. | Must | Account created in database; confirmation shown; user logged in. |
| FR-C-06 | The system shall allow users to apply for B2B corporate status by entering a Company Name during registration or from account settings. | Must | Application stored with status "Pending"; account remains B2C until staff approval. |
| FR-C-07 | The system shall allow authenticated customers to update profile information and manage saved billing/shipping addresses. | Must | Changes persisted; addresses available for checkout auto-fill. |
| FR-C-08 | The system shall display a personalized dashboard showing order history, tracking status, and order statistics. | Must | Dashboard loads customer's orders only; status matches database. |

### 5.3 Customer — Catalog, Customization, and Cart

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-C-09 | The system shall display products in a visual card-based gallery with image, name, and starting price. | Must | Gallery renders all active products with images. |
| FR-C-10 | The system shall allow authenticated customers to add products to the shopping cart with selected customization options. | Must | Cart line item created with options and calculated price. |
| FR-C-11 | The system shall provide a customization engine for tailor-made options (materials, dimensions, colours) with real-time price updates. | Must | Price recalculates on each option change. |
| FR-C-12 | The system shall allow customers to view design documents uploaded by the Design Department for custom products. | Should | Document opens in viewer (WebView2 or embedded panel). |
| FR-C-13 | The system shall display all cart items with subtotal and automatically apply B2B bulk discount when the customer has approved B2B status and cart total exceeds the configurable threshold. | Must | Discount line shown; correct percentage/amount applied per business rule BR-01. |
| FR-C-14 | The system shall allow customers to update quantities and remove items from the cart. | Must | Cart recalculates on each change. |

### 5.4 Customer — Checkout and Delivery

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-C-15 | The system shall provide a checkout wizard: Address → Delivery Method → Date/Time Slot → Payment → Receipt. | Must | Each step validated before proceeding; step indicator visible. |
| FR-C-16 | The system shall auto-fill saved addresses during checkout. | Must | Default address pre-selected; user can change. |
| FR-C-17 | The system shall allow customers to select delivery method and a specific delivery date/time slot. | Must | Selected slot stored with order; unavailable slots not selectable. |
| FR-C-18 | The system shall process payment and generate an on-screen receipt with print and save options. | Must | Receipt shows order number, items, total, payment confirmation. |
| FR-C-19 | The system shall provide a "Return to Home" action after checkout completion. | Must | Navigates to public home; cart cleared. |

### 5.5 Customer — Support Mailbox

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-C-20 | The system shall allow authenticated customers to compose messages to Customer Service. | Must | Message stored with timestamp and "Open" status. |
| FR-C-21 | The system shall display conversation threads with staff replies in chronological order. | Must | Customer sees all messages in a ticket thread. |
| FR-C-22 | The system shall allow customers to reply to staff messages within an open ticket. | Must | Reply appended to thread. |
| FR-C-23 | The system shall allow customers to mark a resolved issue as closed. | Must | Ticket status changes to "Resolved/Closed". |

### 5.6 Staff — Authentication and Path Navigation

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-S-01 | The system shall require staff credentials before any management function is accessible. | Must | Unauthenticated user cannot access staff modules. |
| FR-S-02 | The system shall route authenticated staff to the management shell based on role permissions. | Must | TreeView shows only modules permitted for the role. |
| FR-S-03 | The system shall display an interactive breadcrumb trail showing the current staff action workflow path; each segment shall be clickable to navigate up. | Must | Breadcrumb updates on every navigation step; clicking a segment loads the corresponding view. |
| FR-S-04 | The system shall render a contextual action ribbon with buttons valid only for the current deepest path segment. | Must | Irrelevant actions hidden or disabled; enabled actions execute the correct workflow. |
| FR-S-05 | The system shall allow staff to browse the shared product catalog via `PLF Management / Catalog`. | Should | Same product data as customer catalog; read-only for non-sales roles. |

### 5.7 Staff — Administration and CS

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-S-06 | The system shall list pending B2B applications at path `Clients / Pending B2B`. | Must | Grid shows company name, applicant, date applied. |
| FR-S-07 | The system shall allow staff to approve or reject B2B applications, updating customer tier in the database. | Must | Approve → B2B tier; Reject → B2C with reason recorded. |
| FR-S-08 | The system shall display customer support messages at path `Support / Inbox`. | Must | Inbox lists open tickets sorted by date. |
| FR-S-09 | The system shall allow CS staff to read and reply to customer messages. | Must | Reply visible to customer in their mailbox. |
| FR-S-10 | The system shall allow CS staff to launch a linked customer order from a support ticket to adjust delivery dates or quantities. | Must | Order opens in new path context; changes saved to database. |

### 5.8 Staff — Order and Production

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-S-11 | The system shall list approved customer orders at path `Sales / Orders / Pending Production`. | Must | Orders appear automatically after payment confirmation. |
| FR-S-12 | The system shall allow staff to send orders to production. | Must | Order status changes to "In Production". |
| FR-S-13 | The system shall track each order item through eight production steps: Tapping, Cutting, F-Jointing, Drilling, Sanding, Painting, Varnishing, Drying. | Must | Steps must be completed sequentially; no skipping (BR-03). |
| FR-S-14 | The system shall automatically generate a unique serial number (two letters + seven digits, e.g. AE0000231) for each item at production Step 1. | Must | Format validated; uniqueness enforced system-wide (BR-02). |
| FR-S-15 | The system shall display production progress at path `Production / Tracking / [Order] / [Step]`. | Must | Current step highlighted; completed steps marked. |

### 5.9 Staff — Inventory

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-S-16 | The system shall allow production staff to submit digital material requests specifying quantity, urgency, and required delivery date. | Must | Request appears in `Inventory / Material Requests` queue. |
| FR-S-17 | The system shall display real-time raw material and finished goods stock levels. | Must | DataGrid refreshes from database. |
| FR-S-18 | The system shall highlight rows in red when stock falls below the replenishment threshold. | Must | Visual alert triggered per material threshold config. |
| FR-S-19 | The system shall allow staff to create Raw Materials/Products Transfer Forms with unique tracking IDs. | Must | Form number generated; fields match case study template (Appendix B). |
| FR-S-20 | The system shall require supervisor authorization before inventory is adjusted via transfer form. | Must | Stock not updated until authorization path action completed (BR-04). |

### 5.10 Staff — Logistics and Finance

| ID | Requirement | Priority | Acceptance Criteria |
|---|---|---|---|
| FR-S-21 | The system shall aggregate customer-selected delivery times into a master logistics schedule. | Must | Schedule view at `Logistics / Delivery Schedule`. |
| FR-S-22 | The system shall allow logistics staff to monitor dispatched orders and generate Delivery Notes. | Must | PDF/document generated with fields per Appendix B. |
| FR-S-23 | The system shall allow logistics staff to mark delivery as "Confirmed/Closed" upon receiving signed reply slip. | Must | Order closed only after confirmation recorded (BR-05). |
| FR-S-24 | The system shall display accounts receivable (customer payments) for the Finance department. | Must | Aggregated list with overdue highlighting. |
| FR-S-25 | The system shall display accounts payable (supplier material costs) for the Finance department. | Must | Aggregated list with payment due dates. |

**Total: 25 Customer FRs + 25 Staff FRs = 50 Functional Requirements**

---

## 6. Non-Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Performance | Public catalog page shall load within 2 seconds on kiosk hardware with 50 concurrent products displayed. |
| NFR-02 | Performance | Staff DataGridView shall populate within 3 seconds for up to 10,000 records with pagination. |
| NFR-03 | Security | Passwords shall be hashed with BCrypt before storage; plaintext passwords never persisted. |
| NFR-04 | Security | Role-based access control shall restrict staff modules per permissions matrix (Section 7). |
| NFR-05 | Security | Customer session timeout: 60 minutes (kiosk). Staff session timeout: 30 minutes. |
| NFR-06 | Security | Account lockout after 5 consecutive failed login attempts for 15 minutes. |
| NFR-07 | Scalability | Centralized MySQL database shall support 200 store kiosks and HQ staff concurrently. |
| NFR-08 | Reliability | Database transactions for order placement and inventory adjustment shall be ACID-compliant. |
| NFR-09 | Usability | Kiosk touch targets minimum 48×48 px; staff workflows completable in ≤ 3 clicks. |
| NFR-10 | Maintainability | Logging via Serilog for authentication, order, and inventory events. |
| NFR-11 | Compatibility | Windows 10 v1809+ and Windows 11; .NET 8.0 Desktop Runtime. |
| NFR-12 | Availability | System shall tolerate single MySQL connection failure with user-friendly retry message. |

---

## 7. User Roles and Permissions Matrix

| Module / Action | Customer (Public) | Customer (B2C) | Customer (B2B) | CS Staff | Production Clerk | Inventory Staff | Logistics Staff | Finance Staff | Admin |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Browse catalog | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Add to cart | — | ✓ | ✓ | — | — | — | — | — | — |
| Checkout / Pay | — | ✓ | ✓ | — | — | — | — | — | — |
| B2B bulk discount | — | — | ✓ | — | — | — | — | — | — |
| Support mailbox | — | ✓ | ✓ | ✓ | — | — | — | — | ✓ |
| Approve B2B | — | — | — | ✓ | — | — | — | — | ✓ |
| Orders / Production | — | — | — | View | ✓ | View | View | View | ✓ |
| Material requests | — | — | — | — | ✓ | ✓ | — | — | ✓ |
| Inventory / Transfers | — | — | — | — | View | ✓ | — | — | ✓ |
| Logistics / Delivery | — | — | — | View | — | — | ✓ | — | ✓ |
| Finance AR/AP | — | — | — | — | — | — | — | ✓ | ✓ |
| User management | — | — | — | — | — | — | — | — | ✓ |

---

## 8. Initial Design Models

### 8.1 Context Diagram

External actors: Customer (B2C/B2B), CS Staff, Production Clerk, Inventory Staff, Logistics Staff, Finance Staff, Administrator, Material Supplier.

The **PLF Management System** (unified WinForms app + MySQL) sits at the centre, receiving browse/order/support inputs from customers and management inputs from staff departments.

*Source: `docs/diagrams/context-diagram.mmd`*

### 8.2 Use Case Summary

**Public / Customer Use Cases (12):**

| UC-ID | Use Case | Actor | Login Required |
|---|---|---|---|
| UC-C-01 | Browse Product Catalog | Customer | No |
| UC-C-02 | Search and Filter Products | Customer | No |
| UC-C-03 | View Product Details | Customer | No |
| UC-C-04 | Register Account | Customer | No (creates session) |
| UC-C-05 | Login | Customer | No (creates session) |
| UC-C-06 | Add to Cart | Customer | Yes |
| UC-C-07 | Customize Product | Customer | Yes |
| UC-C-08 | Checkout and Pay | Customer | Yes |
| UC-C-09 | View Order Dashboard | Customer | Yes |
| UC-C-10 | Apply for B2B Status | Customer | Yes |
| UC-C-11 | Send Support Message | Customer | Yes |
| UC-C-12 | Resolve Support Ticket | Customer | Yes |

**Staff Use Cases (12):**

| UC-ID | Use Case | Actor |
|---|---|---|
| UC-S-01 | Staff Login | All Staff |
| UC-S-02 | Approve/Reject B2B Application | CS Staff, Admin |
| UC-S-03 | Reply to Support Message | CS Staff |
| UC-S-04 | Edit Order from Support Ticket | CS Staff |
| UC-S-05 | Send Order to Production | CS Staff, Admin |
| UC-S-06 | Track Production Steps | Production Clerk |
| UC-S-07 | Submit Material Request | Production Clerk |
| UC-S-08 | Process Material Request | Inventory Staff |
| UC-S-09 | Create and Authorize Transfer Form | Inventory Staff |
| UC-S-10 | Schedule and Dispatch Delivery | Logistics Staff |
| UC-S-11 | Confirm Delivery (Reply Slip) | Logistics Staff |
| UC-S-12 | View AR/AP Reports | Finance Staff |

### 8.3 Data Flow Diagrams

**DFD Level 0:** Customer and Staff interact with PLF System; system exchanges data with Supplier.

**DFD Level 1 — Order Fulfillment:** Order Request → Process Order → Process Production → Process Inventory → Process Logistics → Delivery Confirmation.

**DFD Level 1 — Material Procurement:** Production Clerk → Material Request → Inventory Staff → Purchase Order → Supplier → Stock Update.

**DFD Level 1 — CS Ticket Resolution:** Customer Message → CS Inbox → Reply / Linked Order Edit → Status Update → Customer Notification.

*Sources: `docs/diagrams/dfd-level0.mmd`, `docs/diagrams/dfd-order-fulfillment.mmd`*

### 8.4 Entity-Relationship Overview

Core entities: **roles**, **users**, **customers**, **customer_addresses**, **b2b_applications**, **products**, **orders**, **order_items**, **production_step_logs**, **serial_numbers**, **materials**, **inventory_stock**, **material_requests**, **transfer_forms**, **deliveries**, **delivery_notes**, **support_tickets**, **support_messages**, **payments**.

| Artifact | Location |
|---|---|
| Conceptual ERD (summary) | `docs/diagrams/er-overview.mmd` |
| **Full ERD (all tables & columns)** | `docs/diagrams/erd-full.mmd` |
| **MySQL DDL** | `docs/database/schema.sql` |
| **Implementation Plan (Phases 1–6)** | `docs/Implementation_Plan.md` |

*Full schema and phased build guide are in the Implementation Plan (Stage 2).*

### 8.5 Staff Path Navigation Map (SaaS Dashboard)

The staff sidebar and breadcrumb trail implement the path-based enterprise workspace defined in §4.3:

```
PLF Management
├── Catalog                          [Browse products — shared with customer store]
├── Clients
│   ├── Pending B2B                  [Action: Review applications]
│   │   └── Application #N
│   │       ├── Approve              [Action: Approve B2B]
│   │       └── Reject               [Action: Reject B2B]
│   └── Approved B2B
├── Sales
│   └── Orders
│       ├── Pending Production       [Action: Review new orders]
│       └── In Progress
├── Production
│   └── Tracking
│       └── Order #N
│           └── Step N [Name]        [Action: Record step completion]
├── Inventory
│   ├── Raw Materials                [Action: Monitor stock]
│   ├── Finished Goods
│   ├── Material Requests            [Action: Process requests]
│   └── Transfer Forms
│       ├── New                      [Action: Create transfer]
│       └── Authorize                [Action: Approve transfer]
├── Logistics
│   ├── Delivery Schedule
│   └── Shipments
│       └── Order #N
│           ├── Generate Delivery Note
│           └── Confirm Delivery
├── Finance
│   ├── Accounts Receivable
│   └── Accounts Payable
└── Support
    └── Inbox
        └── Ticket #N
            ├── Reply
            └── Linked Order #N
                └── Adjust Delivery
```

*Source: `docs/diagrams/staff-path-navigation.mmd`*

### 8.6 Customer Screen Flow

```
Public Home → Catalog Gallery → Product Detail
                                    ↓ (Add to Cart → Login Gate)
                               Customization → Cart → Checkout Wizard
                                    → Address → Delivery → Slot → Payment → Receipt → Public Home

Public Home → Sign In → Account Dashboard
Public Home → Sign In → Support Mailbox
```

*Source: `docs/diagrams/customer-screen-flow.mmd`, `docs/diagrams/login-fork.mmd`*

---

## 9. Business Rules Summary

| ID | Rule | Description |
|---|---|---|
| BR-01 | B2B Bulk Discount | When an approved B2B customer's cart subtotal ≥ configurable threshold (default: HK$10,000), system automatically applies bulk discount percentage (default: 10%). |
| BR-02 | Serial Number Format | `[A-Z]{2}[0-9]{7}` (e.g. AE0000231); generated at production Step 1 (Tapping); unique system-wide. |
| BR-03 | Sequential Production | Eight steps must be completed in order: Tapping → Cutting → F-Jointing → Drilling → Sanding → Painting → Varnishing → Drying. No skipping. |
| BR-04 | Transfer Authorization | Inventory quantities shall not change until transfer form receives supervisor authorization via path action `Transfer Forms / Authorize`. |
| BR-05 | Delivery Confirmation | Order status set to "Confirmed/Closed" only after logistics clerk records signed reply slip receipt. |
| BR-06 | B2B Default State | Accounts with pending B2B application operate as B2C until staff approval. |
| BR-07 | Login Gate | Add to cart, cart view, checkout, account, and support require customer authentication. Catalog browse requires no authentication. |
| BR-08 | Staff Login Required | All management functions require valid staff credentials; no public access to ERP modules. |
| BR-09 | Session Timeouts | Customer kiosk: 60 min idle → public home. Staff: 30 min idle → staff login. |
| BR-10 | Account Lockout | 5 failed login attempts → 15-minute lockout. |

---

## 10. Project Schedule

### 10.1 PBL Milestones

| Stage | Weeks | Deliverables |
|---|---|---|
| **Stage 1: Launch** | 1–4 | **Requirements Specification Report** (this document) |
| **Stage 2: Build Knowledge** | 5–13 | Design Specification Report, data structure prototype, business prototype draft, testing plan draft |
| **Stage 3: Develop and Critique** | 14–24 | Final functional prototype, ITP4523M website |
| **Stage 4: Present** | 25–26 | Final report, testing plan, presentation and demonstration |

### 10.2 Team Task Breakdown (Placeholder)

| Team Member | Role | Stage 1 Tasks | Stage 2+ Focus |
|---|---|---|---|
| Member A | SRS / PM Coordinator | Problem analysis, schedule, traceability matrix | Project management, testing plan |
| Member B | Customer UI Developer | Customer UI/UX requirements, screen flows | Public store + customer shell implementation |
| Member C | Staff UI / ERP Developer | Staff path UI requirements, navigation map | Staff shell + path action UI implementation |
| Member D | Database / Backend Developer | ER overview, business rules, DFDs | MySQL schema, data access layer |

### 10.3 Stage 1 Gantt (Weeks 1–4)

| Task | W1 | W2 | W3 | W4 |
|---|---|---|---|---|
| Case study analysis | ████ | | | |
| Problem identification | ████ | ██ | | |
| Requirements elicitation | | ████ | ██ | |
| UI/UX specification | | ██ | ████ | |
| Functional requirements | | | ████ | ██ |
| Design models (DFD, ER, UC) | | | ██ | ████ |
| SRS report writing | | | ██ | ████ |
| Review and submission | | | | ████ |

---

## 11. Constraints and Assumptions

### 11.1 Constraints

- **C-01:** System must be developed in **C# Windows Forms** with **MySQL** database (case study §7.7, company IT mandate).
- **C-02:** Prototype must run on Windows 10/11 with .NET 8.0 Desktop Runtime.
- **C-03:** Academic submission deadlines per PBL Project Brief milestone table.
- **C-04:** Confidentiality of client business data per PBL Professional Ethics guidelines.

### 11.2 Assumptions

- **A-01:** Payment gateway will use a sandbox/mock integration for prototype; production gateway TBD.
- **A-02:** Kiosk hardware provides touchscreen, 1920×1080 display, and network connectivity to HQ MySQL server.
- **A-03:** Management approves full ERP scope beyond delivery-only ToR (case study §9).
- **A-04:** Design documents for custom products are pre-uploaded by Design Department to database.
- **A-05:** Staff users have individual login accounts provisioned by Admin.

### 11.3 Risks

| Risk | Mitigation |
|---|---|
| Web-style UI on WinForms requires significant custom control development | Build reusable `UserControl` library in Stage 2; prioritize MVP screens |
| Kiosk hardware variance across 200 stores | Document minimum specs; test on target resolution in Stage 3 |
| ToR scope vs. full ERP | Document management approval for extension in Section 2.3 |
| Path UI complexity (action sync between tree, path bar, toolbar) | Define path state manager in Design Spec; unit test navigation logic |

---

## 12. Appendices

### Appendix A — Glossary

| Term | Definition |
|---|---|
| AR | Accounts Receivable — money owed by customers |
| AP | Accounts Payable — money owed to suppliers |
| F-Jointing | Finger jointing — woodworking production step |
| MDF | Medium Density Fiberboard |
| Path Action | A workflow step represented as a segment in the staff path bar |
| Reply Slip | Customer-signed document confirming goods received |
| Transfer Form | Authorized document for moving raw materials or finished products between locations |

### Appendix B — Document Template Field Mappings

**Raw Materials / Products Transfer Form**

| Form Field | System Field |
|---|---|
| Transfer Number | `transfer_form.transfer_number` (auto-generated, e.g. IT2600642) |
| Date of Issue | `transfer_form.issue_date` |
| Order ID | `transfer_form.order_id` (FK) |
| Production ID | `transfer_form.production_id` |
| Type (Raw Materials / Products) | `transfer_form.transfer_type` |
| Requestor Name / Position / Contact | `transfer_form.requestor_*` |
| Item ID, Description, Quantity, Unit | `transfer_item.*` |
| Transfer From / To | `transfer_form.source_location`, `destination_location` |
| Authorization signatures | `transfer_form.approved_by`, `received_by`, dates |

**Delivery Note**

| Form Field | System Field |
|---|---|
| Order Date / Order # | `order.order_date`, `order.order_number` |
| Delivery Note # | `delivery_note.note_number` (auto-generated) |
| Customer ID | `order.customer_id` |
| Dispatch Date / Delivery Method | `delivery.dispatch_date`, `delivery.method` |
| Shipping / Invoice Address | `address.*` |
| Item ID, Description, Ordered, Delivered, Outstanding | `delivery_note_item.*` |

**Reply Slip**

| Form Field | System Field |
|---|---|
| (Same header as Delivery Note) | Linked to `delivery_note` record |
| Received by / Signature | `delivery_confirmation.received_by`, `signature_recorded` |
| Company Stamp | `delivery_confirmation.stamp_recorded` (boolean) |

**Invoice**

| Form Field | System Field |
|---|---|
| Item ID, Description, Quantity, Unit Cost, Discount, Price | `order_item.*`, `payment.*` |
| Subtotal / Other / Total | `order.subtotal`, `order.other_charges`, `order.total` |

### Appendix C — Traceability Matrix

| Problem ID | Functional Requirements | Use Cases |
|---|---|---|
| P-01 | FR-S-16, FR-S-17, FR-S-18 | UC-S-07, UC-S-08 |
| P-02 | FR-C-20..23, FR-S-08, FR-S-09 | UC-C-11, UC-C-12, UC-S-03 |
| P-03 | FR-S-10 | UC-S-04 |
| P-04 | FR-S-01..05, all FR-S | UC-S-01 |
| P-05 | FR-C-01..04, FR-C-09..19 | UC-C-01..09 |
| P-06 | FR-S-13, FR-S-14, FR-S-15 | UC-S-06 |
| P-07 | FR-S-21, FR-S-22, FR-S-23 | UC-S-10, UC-S-11 |
| P-08 | FR-S-24, FR-S-25 | UC-S-12 |
| Login Gate | FR-C-03, FR-C-04, BR-07, BR-08 | UC-C-04, UC-C-05, UC-S-01 |
| Path Action UI | FR-S-03, FR-S-04 | All UC-S-02..12 |

---

*End of Software Requirements Specification Report*

*Premium Living Furniture Co. Ltd. Management System — Version 1.0 — June 2026*
