# Implementation Plan — Premium Living Furniture Co. Ltd. Management System

## Technical Architecture Overview

To achieve the modern, **single-window experience** in C# WinForms, the architecture relies heavily on **`UserControl` swapping**. Instead of opening multiple overlapping `Form` windows, the application loads and unloads `UserControl` instances inside a main container `Panel`, mimicking a modern web Single Page Application (SPA).

```
┌─────────────────────────────────────────────────────────────┐
│  MainForm (FormBorderStyle = None)                          │
│  ┌───────────────────────────────────────────────────────┐  │
│  │ TopBar (custom drag, close/minimize, logo, nav)       │  │
│  ├──────────┬────────────────────────────────────────────┤  │
│  │ Sidebar  │  Breadcrumb + Action Ribbon (Staff only)   │  │
│  │ (Staff)  ├────────────────────────────────────────────┤  │
│  │          │  Workspace Panel (Dock = Fill)             │  │
│  │          │  ┌─────────────────────────────────────┐   │  │
│  │          │  │  Active UserControl swapped here    │   │  │
│  │          │  │  e.g. CatalogControl, OrderList   │   │  │
│  │          │  └─────────────────────────────────────┘   │  │
│  └──────────┴────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

### N-Tier Solution Structure

```
SDP_V3.sln
├── PLF.UI/                          # Presentation Layer
│   ├── Forms/
│   │   ├── MainForm.cs              # Master shell (borderless)
│   │   └── LoginOverlayControl.cs   # Modal login (UserControl, not Form)
│   ├── Shells/
│   │   ├── CustomerShellControl.cs  # Customer layout host
│   │   └── StaffShellControl.cs     # Staff ERP layout host
│   ├── Controls/                    # Custom-painted controls
│   │   ├── ModernButton.cs
│   │   ├── StatusPill.cs
│   │   ├── BreadcrumbBar.cs
│   │   └── SidebarNav.cs
│   ├── Screens/                     # UserControls (SPA pages)
│   │   ├── Customer/
│   │   │   ├── PublicHomeControl.cs
│   │   │   ├── CatalogControl.cs
│   │   │   ├── ProductDetailControl.cs
│   │   │   ├── CustomizationControl.cs
│   │   │   ├── CartPanelControl.cs
│   │   │   ├── CheckoutWizardControl.cs
│   │   │   ├── AccountDashboardControl.cs
│   │   │   └── SupportMailboxControl.cs
│   │   └── Staff/
│   │       ├── B2BApprovalControl.cs
│   │       ├── SupportInboxControl.cs
│   │       ├── OrderListControl.cs
│   │       ├── ProductionTrackingControl.cs
│   │       ├── InventoryMonitorControl.cs
│   │       ├── TransferFormControl.cs
│   │       ├── LogisticsScheduleControl.cs
│   │       └── FinanceDashboardControl.cs
│   ├── Navigation/
│   │   ├── NavigationController.cs  # LoadScreen(), path stack
│   │   └── PathSegment.cs
│   └── Theme/
│       └── ThemeManager.cs          # Colours, grid styling, fonts
├── PLF.BLL/                         # Business Logic Layer
│   ├── AuthService.cs
│   ├── SessionManager.cs
│   ├── CartService.cs               # In-memory cart until checkout
│   ├── PricingService.cs            # B2B discount calculation
│   ├── OrderService.cs
│   ├── ProductionService.cs         # 8-step validation, serial gen
│   ├── InventoryService.cs
│   ├── LogisticsService.cs
│   └── SupportService.cs
├── PLF.DAL/                         # Data Access Layer
│   ├── DatabaseHelper.cs
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   ├── ProductRepository.cs
│   │   ├── OrderRepository.cs
│   │   ├── InventoryRepository.cs
│   │   └── SupportRepository.cs
│   └── Models/                      # POCO entity classes
└── PLF.Core/                        # Shared utilities
    ├── SerialNumberGenerator.cs
    ├── AppSettings.cs
    └── Enums/
```

---

## Phase 1: Foundation & Architecture

**Goal:** Establish a rock-solid structural foundation before drawing any UI.

**Estimated duration:** Weeks 5–7 (Stage 2)

### Step 1: Database Schema Design

Draft exact tables, foreign keys, and relationships in MySQL. The full DDL is provided in [`database/schema.sql`](database/schema.sql). The ERD is in [`diagrams/erd-full.mmd`](diagrams/erd-full.mmd).

#### Core Table Groups

| Group | Tables | Purpose |
|---|---|---|
| **Identity** | `roles`, `users`, `customers`, `customer_addresses`, `b2b_applications` | Authentication, B2B workflow, saved addresses |
| **Catalog** | `product_categories`, `products`, `product_options` | Store catalog and customization options |
| **Orders** | `orders`, `order_items`, `order_item_options`, `payments` | Purchase lifecycle |
| **Production** | `production_step_logs`, `serial_numbers` | 8-step tracking, unique serial codes |
| **Inventory** | `materials`, `inventory_stock`, `material_requests`, `material_request_items`, `transfer_forms`, `transfer_form_items` | Stock, procurement, transfers |
| **Logistics** | `delivery_time_slots`, `deliveries`, `delivery_notes`, `delivery_note_items`, `delivery_confirmations` | Scheduling, dispatch, reply slip |
| **Support** | `support_tickets`, `support_messages` | CS mailbox |

#### Key Relationships

```
roles (1) ──→ (N) users
users (1) ──→ (1) customers          [customer accounts only]
customers (1) ──→ (N) orders
orders (1) ──→ (N) order_items
order_items (1) ──→ (N) production_step_logs
order_items (1) ──→ (1) serial_numbers
customers (1) ──→ (N) support_tickets
support_tickets (1) ──→ (N) support_messages
```

#### Design Decisions

- **`users` + `roles`:** All logins (customer and staff) share the `users` table; `role_id` FK determines access. Customers have an additional `customers` profile row.
- **`b2b_status` on `customers`:** Tracks `None | Pending | Approved | Rejected`; tier remains `B2C` until approved (BR-06).
- **`serial_numbers.serial_code`:** `CHAR(9)` with CHECK constraint `^[A-Z]{2}[0-9]{7}$`.
- **`production_step_logs`:** Unique constraint on `(order_item_id, step_number)` enforces one record per step.
- **`transfer_forms.status`:** Stock is not adjusted until status = `Approved` (BR-04).

#### Seed Data Tasks

1. Insert 7 roles (Customer, Admin, CS_Staff, Production_Clerk, Inventory_Staff, Logistics_Staff, Finance_Staff).
2. Create admin staff user (BCrypt hashed password).
3. Insert sample product categories, products, materials, and delivery time slots.
4. Insert replenishment thresholds for low-stock alert testing.

---

### Step 2: C# Solution Setup (N-Tier Architecture)

Create a new Windows Forms App solution and separate it into logical class library projects:

| Project | Responsibility |
|---|---|
| **PLF.UI** | `WinExe` — Forms, custom controls, UserControls, navigation, theming |
| **PLF.BLL** | Business rules — discounts, production step validation, cart logic |
| **PLF.DAL** | ADO.NET / MySqlConnector — queries, `DatabaseHelper`, repositories |
| **PLF.Core** | Shared enums, utilities, `SerialNumberGenerator`, configuration |

#### Project References

```
PLF.UI  →  PLF.BLL  →  PLF.DAL  →  PLF.Core
```

#### Configuration (`appsettings.json` in PLF.UI)

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Port=3306;Database=plf_management;User=root;Password=your_password;"
  },
  "BusinessRules": {
    "B2BDiscountThreshold": 10000.00,
    "B2BDiscountPercent": 10,
    "CustomerSessionTimeoutMinutes": 60,
    "StaffSessionTimeoutMinutes": 30,
    "MaxLoginAttempts": 5,
    "LockoutMinutes": 15
  }
}
```

#### NuGet Packages

| Package | Project | Purpose |
|---|---|---|
| `MySqlConnector` | PLF.DAL | MySQL connectivity |
| `BCrypt.Net-Next` | PLF.BLL | Password hashing |
| `Serilog` + `Serilog.Sinks.File` | PLF.UI | Logging |
| `Microsoft.Extensions.Configuration.Json` | PLF.Core | Read appsettings |

---

### Step 3: Database Connection Utility

Write a robust `DatabaseHelper` class in `PLF.DAL`:

```csharp
namespace PLF.DAL;

public static class DatabaseHelper
{
    private static readonly string ConnectionString =
        AppSettings.GetConnectionString();

    public static MySqlConnection OpenConnection()
    {
        var conn = new MySqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params MySqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteScalar();
    }

    public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters);
        using var adapter = new MySqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static T? ExecuteTransaction<T>(Func<MySqlConnection, MySqlTransaction, T> action)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        try
        {
            var result = action(conn, tx);
            tx.Commit();
            return result;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
```

#### Repository Pattern

Each repository encapsulates SQL for one entity group:

```csharp
public class OrderRepository
{
    public int InsertOrder(Order order, MySqlConnection conn, MySqlTransaction tx) { ... }
    public List<Order> GetByCustomerId(int customerId) { ... }
    public void UpdateStatus(int orderId, OrderStatus status) { ... }
}
```

---

## Phase 2: The Custom UI Library

**Goal:** Build reusable modern UI components first so they can be dragged and dropped throughout the project.

**Estimated duration:** Weeks 7–8

### Step 1: The Modern Button

Create `ModernButton` inheriting from `Button`. Override `OnPaint`:

```csharp
protected override void OnPaint(PaintEventArgs e)
{
    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
    var rect = ClientRectangle;
    rect.Inflate(-1, -1);

    using var path = ThemeManager.CreateRoundedRect(rect, 8);
    var fill = _isHovered ? ThemeManager.AccentHover : ThemeManager.Accent;
    using var brush = new SolidBrush(fill);
    e.Graphics.FillPath(brush, path);

    TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor,
        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
}
```

| Property | Value |
|---|---|
| `FlatStyle` | `Flat` |
| `FlatAppearance.BorderSize` | `0` |
| Minimum size | 48×48 px (kiosk touch target) |
| States | Normal, Hover, Pressed, Disabled |

Also create: `ModernTextBox`, `ModernPanel` (card container with rounded shadow), `StatusPill` (rounded badge for grid statuses).

### Step 2: The DataGridView Theme

Create `ThemeManager.ApplyModernGridStyle(DataGridView grid)`:

```csharp
public static void ApplyModernGridStyle(DataGridView grid)
{
    grid.BorderStyle = BorderStyle.None;
    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    grid.GridColor = Color.FromArgb(230, 230, 230);
    grid.BackgroundColor = Color.White;
    grid.EnableHeadersVisualStyles = false;
    grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
    grid.ColumnHeadersHeight = 44;
    grid.RowTemplate.Height = 48;
    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
    grid.DefaultCellStyle.SelectionForeColor = Color.Black;
    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
    grid.RowHeadersVisible = false;
    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
}
```

Add `AttachStatusPillColumn(DataGridView grid, string columnName)` to render colour-coded pills for status columns.

### Step 3: Form Shells

Create the master `MainForm`:

| Setting | Value |
|---|---|
| `FormBorderStyle` | `None` |
| `WindowState` | `Maximized` (kiosk) / `Normal` (staff PC) |
| `BackColor` | Theme background |

Implement custom top-bar:

- **Drag logic:** `MouseDown` on top panel → `ReleaseCapture` + `SendMessage(WM_NCLBUTTONDOWN, HTCAPTION, 0)`
- **Custom buttons:** Close (red hover), Minimize — drawn with `OnPaint`, not system chrome
- **Double-click top bar:** Toggle maximize (staff mode only)

`MainForm` hosts either `CustomerShellControl` or `StaffShellControl` — never both simultaneously.

---

## Phase 3: System Shell & Navigation Engine

**Goal:** Build the skeleton where all screens live.

**Estimated duration:** Weeks 8–9

### Step 1: State Management

Create `SessionManager` (singleton in PLF.BLL):

```csharp
public sealed class SessionManager
{
    public static SessionManager Current { get; } = new();

    public int? UserId { get; private set; }
    public string? Email { get; private set; }
    public string RoleName { get; private set; } = "";
    public int? CustomerId { get; private set; }
    public bool IsB2BApproved { get; private set; }
    public bool IsStaff => CustomerId == null;
    public bool IsAuthenticated => UserId.HasValue;

    public void SetCustomerSession(User user, Customer customer) { ... }
    public void SetStaffSession(User user) { ... }
    public void Clear() { ... }
}
```

Also create `CartService` (in-memory until checkout):

```csharp
public class CartService
{
  public List<CartLine> Items { get; } = new();
  public decimal Subtotal => Items.Sum(i => i.LineTotal);
  public decimal DiscountAmount => PricingService.CalculateB2BDiscount(Subtotal);
  public decimal Total => Subtotal - DiscountAmount;
}
```

### Step 2: Customer Shell Layout

Build `CustomerShellControl`:

```
┌────────────────────────────────────────────────────────┐
│ [Logo]  Home   Catalog   Cart(0)   Account   Support  │  ← TopNavBar (Panel, Height=64)
├────────────────────────────────────────────────────────┤
│                                                        │
│              Workspace Panel (Dock=Fill)               │
│                                                        │
└────────────────────────────────────────────────────────┘
```

| Component | Type | Notes |
|---|---|---|
| `pnlTopNav` | `Panel` | Dock Top, 64px, contains `ModernButton` nav items |
| `pnlWorkspace` | `Panel` | Dock Fill, hosts active `UserControl` |
| `cartBadge` | `Label` on Cart button | Shows item count from `CartService` |

**Launch flow:** `MainForm` loads `PublicHomeControl` into workspace immediately — no login required.

### Step 3: Staff Shell Layout

Build `StaffShellControl`:

```
┌────────┬───────────────────────────────────────────────────┐
│        │ Breadcrumb: Sales > Orders > #1042 > Adjust       │  ← FlowLayoutPanel
│ Side   │                        [Save] [Cancel]           │  ← Action Ribbon (right)
│ bar    ├───────────────────────────────────────────────────┤
│ 240px  │                                                   │
│        │           Workspace Panel (Dock=Fill)             │
│        │                                                   │
└────────┴───────────────────────────────────────────────────┘
```

| Component | Type | Notes |
|---|---|---|
| `pnlSidebar` | `Panel` + `SidebarNav` | Collapsible, 240px → 64px icon-only |
| `pnlBreadcrumb` | `FlowLayoutPanel` | Dock Top, interactive path segments |
| `pnlActionRibbon` | `FlowLayoutPanel` | Right-aligned contextual buttons |
| `pnlWorkspace` | `Panel` | Dock Fill |

### Step 4: The Navigation Controller

Central navigation engine in `PLF.UI/Navigation/NavigationController.cs`:

```csharp
public class NavigationController
{
    private readonly Panel _workspace;
    private readonly BreadcrumbBar _breadcrumb;
    private readonly FlowLayoutPanel _actionRibbon;
    private readonly Stack<PathSegment> _pathStack = new();

    public void LoadScreen(UserControl screen, PathSegment segment, IEnumerable<ActionButton>? actions = null)
    {
        _workspace.Controls.Clear();
        screen.Dock = DockStyle.Fill;
        _workspace.Controls.Add(screen);

        _pathStack.Push(segment);
        _breadcrumb.Render(_pathStack);
        _actionRibbon.Render(actions ?? segment.DefaultActions);
    }

    public void NavigateUp(int levels = 1)
    {
        for (int i = 0; i < levels && _pathStack.Count > 1; i++)
            _pathStack.Pop();
        // Re-load screen for new top-of-stack segment
    }

    public void RequireLogin(Action onSuccess)
    {
        if (SessionManager.Current.IsAuthenticated)
            onSuccess();
        else
            ShowLoginOverlay(onSuccess);
    }
}
```

**Breadcrumb click wiring:** Each segment button calls `NavigateUp(stackDepthFromEnd)`.

**Sidebar click wiring:** Clears path stack, pushes module root segment, loads list `UserControl`.

---

## Phase 4: Customer Front-End Implementation

**Goal:** Develop specific `UserControl` screens for the customer journey.

**Estimated duration:** Weeks 9–12

### Step 1: Catalog & Product Detail

#### `PublicHomeControl`
- Hero banner `PictureBox`, featured product carousel
- Category shortcut cards
- "Sign In" button → `LoginOverlayControl`

#### `CatalogControl`
- `FlowLayoutPanel` with product cards (image, name, from-price)
- Filter sidebar: category, price range, material
- Search `TextBox` with debounced query to `ProductRepository.Search()`
- **No login required** to view

#### `ProductDetailControl`
- Large image gallery, specification panel
- Customization options preview (read-only if not logged in)
- **"Add to Cart"** button → `NavigationController.RequireLogin(() => LoadCustomization())`

### Step 2: Shopping Cart & Checkout

#### `CartPanelControl`
- Slide-out panel or full workspace view
- Line items: image thumbnail, name, options summary, qty selector (min 48px), line total
- Subtotal, B2B discount row (visible only if `SessionManager.Current.IsB2BApproved`)
- "Proceed to Checkout" button

#### `CheckoutWizardControl`
- Step 1: **Address** — dropdown of saved addresses + add new
- Step 2: **Delivery Method** — Store Pickup / Standard / Express / Scheduled
- Step 3: **Date/Time Slot** — calendar + slot picker from `delivery_time_slots`
- Step 4: **Payment** — mock card form; calls `OrderService.PlaceOrder()`
- Step 5: **Receipt** — order number, print/save, "Return to Home"

**B2B discount logic** (in `PricingService`):

```csharp
public static decimal CalculateB2BDiscount(decimal subtotal)
{
    var session = SessionManager.Current;
    if (!session.IsB2BApproved) return 0m;
    if (subtotal < AppSettings.B2BDiscountThreshold) return 0m;
    return Math.Round(subtotal * AppSettings.B2BDiscountPercent / 100m, 2);
}
```

### Step 3: Authentication Portal

`LoginOverlayControl` — rendered as a centred panel over a dimmed backdrop (not a new `Form`):

| Tab / Mode | Fields | Action |
|---|---|---|
| Sign In | Email, Password | `AuthService.Login()` → set session → callback |
| Register | Name, Email, Phone, Password | Create `users` + `customers` rows |
| B2B Apply | Company Name (additional field) | Set `b2b_status = Pending` |
| Continue Browsing | — | Hide overlay, no session change |

### Step 4: Customer Account & Mailbox

#### `AccountDashboardControl`
- Order history `DataGridView` with status pills
- Click row → order detail with tracking timeline
- Profile edit, address management tabs

#### `SupportMailboxControl`
- Ticket list (left) + conversation thread (right)
- Compose new message form
- "Mark as Resolved" button → `SupportService.CloseTicket()`

---

## Phase 5: Staff Back-End Implementation (ERP)

**Goal:** Develop management screens using the Path UI workflow.

**Estimated duration:** Weeks 12–18

### Step 1: B2B & CS Administration

#### Path: `Clients > Pending B2B`
- `B2BApprovalControl` — `DataGridView` of pending applications
- Double-click row → path pushes `Application #N`
- Action ribbon: **Approve** | **Reject**
- Approve: `customers.b2b_status = Approved`, `tier = B2B`, `b2b_applications.status = Approved`

#### Path: `Support > Inbox`
- `SupportInboxControl` — open tickets grid
- Click ticket → `Support > Inbox > Ticket #N`
- Action ribbon: **Reply** | **Open Linked Order**
- Reply: append `support_messages` row, `is_staff_reply = 1`
- Open Linked Order: `LoadScreen(new OrderDetailControl(orderId), new PathSegment("Order", orderNumber))`

### Step 2: Order & Production Tracking

#### Path: `Sales > Orders > Pending Production`
- `OrderListControl` filtered by `status = Pending_Production`
- Action: **Send to Production** → status = `In_Production`, create 8 `production_step_logs` rows per item

#### Path: `Production > Tracking > Order #N > Step M`
- `ProductionTrackingControl` — visual step progress bar (8 steps)
- Action: **Complete Step** — validates previous step is `Completed` (BR-03)
- On Step 1 completion: `SerialNumberGenerator.Generate()` → insert `serial_numbers`
- Serial format: two random uppercase letters + 7-digit zero-padded sequence

```csharp
public static string Generate(MySqlConnection conn)
{
    // Query MAX sequence from serial_numbers, increment
    // Format: $"{letters}{seq:D7}"
    // Verify uniqueness, retry if collision
}
```

### Step 3: Inventory Control

#### Path: `Inventory > Raw Materials`
- `InventoryMonitorControl` — stock levels grid
- Rows where `quantity_on_hand < replenishment_threshold` → red background (BR alert)

#### Path: `Inventory > Material Requests`
- Queue from production clerks; action: **Approve** / **Fulfill**

#### Path: `Inventory > Transfer Forms > New`
- `TransferFormControl` — maps to case study transfer form template (Appendix B of SRS)
- Fields: transfer number (auto), order ID, items, from/to locations
- Path pushes `Transfer Forms > New > Authorize`
- **Authorize** action: `transfer_forms.status = Approved`, adjust `inventory_stock` quantities

### Step 4: Logistics & Finance

#### Path: `Logistics > Delivery Schedule`
- Master calendar/grid of `deliveries.scheduled_date` aggregated from customer checkout selections

#### Path: `Logistics > Shipments > Order #N`
- Action: **Generate Delivery Note** → insert `delivery_notes` + items, set `dispatch_date`
- Action: **Confirm Delivery** (reply slip received) → insert `delivery_confirmations`, order status = `Closed` (BR-05)

#### Path: `Finance > Accounts Receivable`
- Aggregated customer payments from `payments` where `payment_status = Completed`
- Overdue highlighting: orders delivered but payment pending

#### Path: `Finance > Accounts Payable`
- Supplier material costs linked to `material_requests` and purchase records

---

## Phase 6: Testing & Polish

**Goal:** Validate end-to-end workflows and refine UX.

**Estimated duration:** Weeks 18–24

### Step 1: Workflow Testing

Execute the full lifecycle test script:

| Step | Actor | Action | Expected Result |
|---|---|---|---|
| 1 | Customer | Register account with Company Name | Account created, `b2b_status = Pending` |
| 2 | CS Staff | `Clients > Pending B2B > Approve` | `tier = B2B`, discount eligible |
| 3 | Customer (guest) | Browse catalog without login | Products visible, no session |
| 4 | Customer | Add to cart → login gate → sign in | Cart item persisted |
| 5 | Customer | Checkout with cart > threshold | 10% B2B discount applied |
| 6 | CS Staff | `Sales > Orders > Send to Production` | 8 step logs created per item |
| 7 | Production Clerk | Complete Step 1 (Tapping) | Serial number `XX0000001` generated |
| 8 | Production Clerk | Complete Steps 2–8 sequentially | Skip attempt rejected |
| 9 | Production Clerk | Submit material request | Appears in Inventory queue |
| 10 | Inventory Staff | Authorize transfer form | Stock quantities updated |
| 11 | Logistics Staff | Generate delivery note | PDF/printable note created |
| 12 | Logistics Staff | Confirm reply slip | Order status = `Closed` |
| 13 | Customer | Send support message, staff replies | Thread visible both sides |
| 14 | Customer | Mark ticket resolved | Status = `Closed` |

### Step 2: UI/UX Refinement

| Check | Criteria |
|---|---|
| Touch targets | All kiosk buttons ≥ 48×48 px |
| Tab order | Logical `TabIndex` on checkout forms and login overlay |
| Grid resize | `DataGridView` columns use `Fill` mode; anchor panels correctly |
| Idle timeout | Kiosk returns to `PublicHomeControl` after 60 min |
| Staff timeout | Returns to staff login after 30 min |
| DPI | Test at 100%, 125%, 150% scaling |
| Empty states | Catalog, cart, inbox show friendly empty-state illustrations |
| Error messages | Plain language; no stack traces shown to users |
| Loading feedback | `Cursor.WaitCursor` or spinner overlay on DB operations > 300ms |

### Step 3: Logging & Diagnostics

- Serilog file sink: `logs/plf-{date}.log`
- Log: login success/failure, order placement, serial generation, transfer authorization, delivery confirmation

---

## Entity-Relationship Diagram

The full ERD with all tables, columns, and cardinalities is maintained in:

- **Mermaid source:** [`diagrams/erd-full.mmd`](diagrams/erd-full.mmd)
- **SQL DDL:** [`database/schema.sql`](database/schema.sql)

### ERD Summary (Text)

```
roles ──< users ──< customers ──< orders ──< order_items ──< production_step_logs
                  │              │              │
                  │              │              └──< serial_numbers
                  │              ├──< payments
                  │              └──< deliveries ──< delivery_notes
                  │                              └──< delivery_confirmations
                  ├──< customer_addresses
                  ├──< b2b_applications
                  └──< support_tickets ──< support_messages

product_categories ──< products ──< product_options
products ──< order_items ──< order_item_options

materials ──< inventory_stock
materials ──< material_request_items >── material_requests
materials ──< transfer_form_items >── transfer_forms
```

### Render ERD

Paste `erd-full.mmd` into [Mermaid Live Editor](https://mermaid.live) or use the Mermaid CLI:

```bash
npx @mermaid-js/mermaid-cli -i docs/diagrams/erd-full.mmd -o docs/diagrams/erd-full.png
```

---

## Phase Summary Timeline

| Phase | Weeks | Key Deliverable |
|---|---|---|
| 1 — Foundation | 5–7 | MySQL schema, solution structure, `DatabaseHelper` |
| 2 — UI Library | 7–8 | `ModernButton`, `ThemeManager`, `MainForm` shell |
| 3 — Navigation | 8–9 | `SessionManager`, shells, `NavigationController` |
| 4 — Customer UI | 9–12 | Catalog, cart, checkout, auth, mailbox |
| 5 — Staff ERP | 12–18 | B2B, production, inventory, logistics, finance |
| 6 — Testing | 18–24 | End-to-end test, UX polish, logging |

---

*Premium Living Furniture Co. Ltd. — Implementation Plan v1.0 — June 2026*
