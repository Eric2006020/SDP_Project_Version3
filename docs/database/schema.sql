-- Premium Living Furniture Co. Ltd. — MySQL Schema
-- Phase 1: Database Schema Design
-- Engine: InnoDB | Charset: utf8mb4

CREATE DATABASE IF NOT EXISTS plf_management
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE plf_management;

-- ---------------------------------------------------------------------------
-- ROLES & USERS
-- ---------------------------------------------------------------------------

CREATE TABLE roles (
    role_id         INT AUTO_INCREMENT PRIMARY KEY,
    role_name       VARCHAR(50)  NOT NULL UNIQUE,
    description     VARCHAR(255) NULL,
    created_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

INSERT INTO roles (role_name, description) VALUES
    ('Customer',        'B2C or B2B customer account'),
    ('Admin',           'Full system access'),
    ('CS_Staff',        'Customer service and B2B approval'),
    ('Production_Clerk','Production tracking and material requests'),
    ('Inventory_Staff', 'Stock monitoring and transfer forms'),
    ('Logistics_Staff', 'Delivery scheduling and confirmation'),
    ('Finance_Staff',   'Accounts receivable and payable');

CREATE TABLE users (
    user_id             INT AUTO_INCREMENT PRIMARY KEY,
    role_id             INT          NOT NULL,
    email               VARCHAR(255) NOT NULL UNIQUE,
    password_hash       VARCHAR(255) NOT NULL,
    full_name           VARCHAR(150) NOT NULL,
    phone               VARCHAR(30)  NULL,
    is_active           TINYINT(1)   NOT NULL DEFAULT 1,
    failed_login_count  INT          NOT NULL DEFAULT 0,
    locked_until        DATETIME     NULL,
    created_at          DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at          DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles(role_id)
) ENGINE=InnoDB;

CREATE TABLE customers (
    customer_id           INT AUTO_INCREMENT PRIMARY KEY,
    user_id               INT          NOT NULL UNIQUE,
    tier                  ENUM('B2C','B2B') NOT NULL DEFAULT 'B2C',
    b2b_status            ENUM('None','Pending','Approved','Rejected') NOT NULL DEFAULT 'None',
    company_name          VARCHAR(200) NULL,
    b2b_approved_at       DATETIME     NULL,
    approved_by_user_id   INT          NULL,
    created_at            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_customers_user FOREIGN KEY (user_id) REFERENCES users(user_id),
    CONSTRAINT fk_customers_approved_by FOREIGN KEY (approved_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE customer_addresses (
    address_id            INT AUTO_INCREMENT PRIMARY KEY,
    customer_id           INT          NOT NULL,
    address_type          ENUM('Billing','Shipping','Both') NOT NULL DEFAULT 'Both',
    line1                 VARCHAR(255) NOT NULL,
    line2                 VARCHAR(255) NULL,
    city                  VARCHAR(100) NOT NULL,
    region                VARCHAR(100) NULL,
    postal_code           VARCHAR(20)  NULL,
    is_default_billing    TINYINT(1)   NOT NULL DEFAULT 0,
    is_default_shipping   TINYINT(1)   NOT NULL DEFAULT 0,
    CONSTRAINT fk_addresses_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
) ENGINE=InnoDB;

CREATE TABLE b2b_applications (
    application_id        INT AUTO_INCREMENT PRIMARY KEY,
    customer_id           INT          NOT NULL,
    company_name          VARCHAR(200) NOT NULL,
    status                ENUM('Pending','Approved','Rejected') NOT NULL DEFAULT 'Pending',
    reject_reason         VARCHAR(500) NULL,
    applied_at            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reviewed_at           DATETIME     NULL,
    reviewed_by_user_id   INT          NULL,
    CONSTRAINT fk_b2b_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_b2b_reviewer FOREIGN KEY (reviewed_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- PRODUCTS & CATALOG
-- ---------------------------------------------------------------------------

CREATE TABLE product_categories (
    category_id     INT AUTO_INCREMENT PRIMARY KEY,
    name            VARCHAR(100) NOT NULL UNIQUE,
    description     VARCHAR(255) NULL,
    display_order   INT          NOT NULL DEFAULT 0
) ENGINE=InnoDB;

CREATE TABLE products (
    product_id      INT AUTO_INCREMENT PRIMARY KEY,
    category_id     INT          NOT NULL,
    sku             VARCHAR(50)  NOT NULL UNIQUE,
    name            VARCHAR(200) NOT NULL,
    description     TEXT         NULL,
    base_price      DECIMAL(12,2) NOT NULL,
    image_path      VARCHAR(500) NULL,
    is_customizable TINYINT(1)   NOT NULL DEFAULT 0,
    is_active       TINYINT(1)   NOT NULL DEFAULT 1,
    created_at      DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_products_category FOREIGN KEY (category_id) REFERENCES product_categories(category_id)
) ENGINE=InnoDB;

CREATE TABLE product_options (
    option_id       INT AUTO_INCREMENT PRIMARY KEY,
    product_id      INT          NOT NULL,
    option_type     ENUM('Material','Dimension','Colour','Upholstery','Other') NOT NULL,
    option_name     VARCHAR(100) NOT NULL,
    option_value    VARCHAR(100) NOT NULL,
    price_delta     DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT fk_options_product FOREIGN KEY (product_id) REFERENCES products(product_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- ORDERS & PAYMENTS
-- ---------------------------------------------------------------------------

CREATE TABLE orders (
    order_id          INT AUTO_INCREMENT PRIMARY KEY,
    order_number      VARCHAR(30)  NOT NULL UNIQUE,
    customer_id       INT          NOT NULL,
    status            ENUM('Pending','Paid','Pending_Production','In_Production','Ready_For_Delivery','Dispatched','Delivered','Closed','Cancelled') NOT NULL DEFAULT 'Pending',
    subtotal          DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    discount_amount   DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    other_charges     DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    total             DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    order_date        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_orders_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
) ENGINE=InnoDB;

CREATE TABLE order_items (
    order_item_id       INT AUTO_INCREMENT PRIMARY KEY,
    order_id            INT          NOT NULL,
    product_id          INT          NOT NULL,
    quantity            INT          NOT NULL DEFAULT 1,
    unit_price          DECIMAL(12,2) NOT NULL,
    discount            DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    line_total          DECIMAL(12,2) NOT NULL,
    production_status   ENUM('Not_Started','In_Progress','Completed') NOT NULL DEFAULT 'Not_Started',
    CONSTRAINT fk_order_items_order FOREIGN KEY (order_id) REFERENCES orders(order_id),
    CONSTRAINT fk_order_items_product FOREIGN KEY (product_id) REFERENCES products(product_id)
) ENGINE=InnoDB;

CREATE TABLE order_item_options (
    order_item_option_id INT AUTO_INCREMENT PRIMARY KEY,
    order_item_id        INT          NOT NULL,
    option_id            INT          NULL,
    selected_value       VARCHAR(150) NOT NULL,
    price_delta          DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT fk_oio_item FOREIGN KEY (order_item_id) REFERENCES order_items(order_item_id),
    CONSTRAINT fk_oio_option FOREIGN KEY (option_id) REFERENCES product_options(option_id)
) ENGINE=InnoDB;

CREATE TABLE payments (
    payment_id        INT AUTO_INCREMENT PRIMARY KEY,
    order_id          INT          NOT NULL UNIQUE,
    payment_method    ENUM('Card','FPS','Bank_Transfer','Cash','Mock') NOT NULL,
    payment_status    ENUM('Pending','Completed','Failed','Refunded') NOT NULL DEFAULT 'Pending',
    amount_paid       DECIMAL(12,2) NOT NULL,
    transaction_ref   VARCHAR(100) NULL,
    paid_at           DATETIME     NULL,
    CONSTRAINT fk_payments_order FOREIGN KEY (order_id) REFERENCES orders(order_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- PRODUCTION
-- ---------------------------------------------------------------------------

CREATE TABLE production_step_logs (
    step_log_id           INT AUTO_INCREMENT PRIMARY KEY,
    order_item_id         INT          NOT NULL,
    step_number           TINYINT      NOT NULL,
    step_name             VARCHAR(50)  NOT NULL,
    status                ENUM('Pending','In_Progress','Completed') NOT NULL DEFAULT 'Pending',
    started_at            DATETIME     NULL,
    completed_at          DATETIME     NULL,
    completed_by_user_id  INT          NULL,
    CONSTRAINT fk_step_item FOREIGN KEY (order_item_id) REFERENCES order_items(order_item_id),
    CONSTRAINT fk_step_user FOREIGN KEY (completed_by_user_id) REFERENCES users(user_id),
    UNIQUE KEY uk_item_step (order_item_id, step_number)
) ENGINE=InnoDB;

CREATE TABLE serial_numbers (
    serial_id       INT AUTO_INCREMENT PRIMARY KEY,
    order_item_id   INT          NOT NULL UNIQUE,
    serial_code     CHAR(9)      NOT NULL UNIQUE,
    generated_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_serial_item FOREIGN KEY (order_item_id) REFERENCES order_items(order_item_id),
    CONSTRAINT chk_serial_format CHECK (serial_code REGEXP '^[A-Z]{2}[0-9]{7}$')
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- INVENTORY
-- ---------------------------------------------------------------------------

CREATE TABLE materials (
    material_id               INT AUTO_INCREMENT PRIMARY KEY,
    material_code             VARCHAR(50)  NOT NULL UNIQUE,
    name                      VARCHAR(200) NOT NULL,
    unit                      VARCHAR(20)  NOT NULL,
    replenishment_threshold   DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    is_active                 TINYINT(1)   NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE inventory_stock (
    stock_id            INT AUTO_INCREMENT PRIMARY KEY,
    material_id         INT          NOT NULL,
    stock_type          ENUM('Raw_Material','Finished_Good') NOT NULL,
    quantity_on_hand    DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    warehouse_location  VARCHAR(100) NULL,
    last_updated        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_stock_material FOREIGN KEY (material_id) REFERENCES materials(material_id),
    UNIQUE KEY uk_material_type (material_id, stock_type)
) ENGINE=InnoDB;

CREATE TABLE material_requests (
    request_id            INT AUTO_INCREMENT PRIMARY KEY,
    request_number        VARCHAR(30)  NOT NULL UNIQUE,
    order_id              INT          NULL,
    requested_by_user_id  INT          NOT NULL,
    urgency               ENUM('Low','Normal','High','Critical') NOT NULL DEFAULT 'Normal',
    required_by_date      DATE         NOT NULL,
    status                ENUM('Pending','Approved','Fulfilled','Rejected') NOT NULL DEFAULT 'Pending',
    created_at            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_mr_order FOREIGN KEY (order_id) REFERENCES orders(order_id),
    CONSTRAINT fk_mr_user FOREIGN KEY (requested_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE material_request_items (
    request_item_id       INT AUTO_INCREMENT PRIMARY KEY,
    request_id            INT          NOT NULL,
    material_id             INT          NOT NULL,
    quantity_requested    DECIMAL(12,2) NOT NULL,
    quantity_fulfilled    DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    CONSTRAINT fk_mri_request FOREIGN KEY (request_id) REFERENCES material_requests(request_id),
    CONSTRAINT fk_mri_material FOREIGN KEY (material_id) REFERENCES materials(material_id)
) ENGINE=InnoDB;

CREATE TABLE transfer_forms (
    transfer_id           INT AUTO_INCREMENT PRIMARY KEY,
    transfer_number       VARCHAR(30)  NOT NULL UNIQUE,
    order_id              INT          NULL,
    production_id         VARCHAR(50)  NULL,
    transfer_type         ENUM('Raw_Materials','Products') NOT NULL,
    source_location       VARCHAR(100) NOT NULL,
    destination_location  VARCHAR(100) NOT NULL,
    status                ENUM('Draft','Pending_Approval','Approved','Completed','Cancelled') NOT NULL DEFAULT 'Draft',
    requested_by_user_id  INT          NOT NULL,
    approved_by_user_id   INT          NULL,
    received_by_user_id   INT          NULL,
    issue_date            DATE         NOT NULL,
    approved_at           DATETIME     NULL,
    comments              TEXT         NULL,
    CONSTRAINT fk_tf_order FOREIGN KEY (order_id) REFERENCES orders(order_id),
    CONSTRAINT fk_tf_requested FOREIGN KEY (requested_by_user_id) REFERENCES users(user_id),
    CONSTRAINT fk_tf_approved FOREIGN KEY (approved_by_user_id) REFERENCES users(user_id),
    CONSTRAINT fk_tf_received FOREIGN KEY (received_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE transfer_form_items (
    transfer_item_id    INT AUTO_INCREMENT PRIMARY KEY,
    transfer_id         INT          NOT NULL,
    material_id         INT          NULL,
    product_id          INT          NULL,
    description         VARCHAR(255) NOT NULL,
    quantity            DECIMAL(12,2) NOT NULL,
    unit                VARCHAR(20)  NOT NULL,
    CONSTRAINT fk_tfi_transfer FOREIGN KEY (transfer_id) REFERENCES transfer_forms(transfer_id),
    CONSTRAINT fk_tfi_material FOREIGN KEY (material_id) REFERENCES materials(material_id),
    CONSTRAINT fk_tfi_product FOREIGN KEY (product_id) REFERENCES products(product_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- LOGISTICS
-- ---------------------------------------------------------------------------

CREATE TABLE delivery_time_slots (
    time_slot_id    INT AUTO_INCREMENT PRIMARY KEY,
    slot_label      VARCHAR(50)  NOT NULL,
    start_time      TIME         NOT NULL,
    end_time        TIME         NOT NULL,
    max_orders      INT          NOT NULL DEFAULT 20,
    is_active       TINYINT(1)   NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE deliveries (
    delivery_id           INT AUTO_INCREMENT PRIMARY KEY,
    order_id              INT          NOT NULL UNIQUE,
    shipping_address_id   INT          NOT NULL,
    delivery_method       ENUM('Store_Pickup','Standard','Express','Scheduled') NOT NULL,
    time_slot_id          INT          NULL,
    scheduled_date        DATE         NOT NULL,
    dispatch_date         DATETIME     NULL,
    status                ENUM('Scheduled','Dispatched','Delivered','Confirmed') NOT NULL DEFAULT 'Scheduled',
    CONSTRAINT fk_deliveries_order FOREIGN KEY (order_id) REFERENCES orders(order_id),
    CONSTRAINT fk_deliveries_address FOREIGN KEY (shipping_address_id) REFERENCES customer_addresses(address_id),
    CONSTRAINT fk_deliveries_slot FOREIGN KEY (time_slot_id) REFERENCES delivery_time_slots(time_slot_id)
) ENGINE=InnoDB;

CREATE TABLE delivery_notes (
    delivery_note_id      INT AUTO_INCREMENT PRIMARY KEY,
    note_number           VARCHAR(30)  NOT NULL UNIQUE,
    delivery_id           INT          NOT NULL UNIQUE,
    customer_id           INT          NOT NULL,
    dispatch_date         DATETIME     NOT NULL,
    generated_at          DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    generated_by_user_id  INT          NOT NULL,
    CONSTRAINT fk_dn_delivery FOREIGN KEY (delivery_id) REFERENCES deliveries(delivery_id),
    CONSTRAINT fk_dn_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_dn_user FOREIGN KEY (generated_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

CREATE TABLE delivery_note_items (
    delivery_note_item_id INT AUTO_INCREMENT PRIMARY KEY,
    delivery_note_id      INT          NOT NULL,
    order_item_id         INT          NOT NULL,
    quantity_ordered      INT          NOT NULL,
    quantity_delivered    INT          NOT NULL DEFAULT 0,
    quantity_outstanding  INT          NOT NULL DEFAULT 0,
    CONSTRAINT fk_dni_note FOREIGN KEY (delivery_note_id) REFERENCES delivery_notes(delivery_note_id),
    CONSTRAINT fk_dni_item FOREIGN KEY (order_item_id) REFERENCES order_items(order_item_id)
) ENGINE=InnoDB;

CREATE TABLE delivery_confirmations (
    confirmation_id         INT AUTO_INCREMENT PRIMARY KEY,
    delivery_id             INT          NOT NULL UNIQUE,
    received_by_name        VARCHAR(150) NOT NULL,
    signature_recorded      TINYINT(1)   NOT NULL DEFAULT 0,
    stamp_recorded          TINYINT(1)   NOT NULL DEFAULT 0,
    confirmed_at            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    confirmed_by_user_id    INT          NOT NULL,
    CONSTRAINT fk_dc_delivery FOREIGN KEY (delivery_id) REFERENCES deliveries(delivery_id),
    CONSTRAINT fk_dc_user FOREIGN KEY (confirmed_by_user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- SUPPORT (MAILBOX / TICKETS)
-- ---------------------------------------------------------------------------

CREATE TABLE support_tickets (
    ticket_id       INT AUTO_INCREMENT PRIMARY KEY,
    ticket_number   VARCHAR(30)  NOT NULL UNIQUE,
    customer_id     INT          NOT NULL,
    order_id        INT          NULL,
    subject         VARCHAR(255) NOT NULL,
    status          ENUM('Open','Awaiting_Customer','Resolved','Closed') NOT NULL DEFAULT 'Open',
    opened_at       DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    closed_at       DATETIME     NULL,
    CONSTRAINT fk_tickets_customer FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
    CONSTRAINT fk_tickets_order FOREIGN KEY (order_id) REFERENCES orders(order_id)
) ENGINE=InnoDB;

CREATE TABLE support_messages (
    message_id            INT AUTO_INCREMENT PRIMARY KEY,
    ticket_id             INT          NOT NULL,
    sender_user_id        INT          NULL,
    sender_customer_id    INT          NULL,
    body                  TEXT         NOT NULL,
    is_staff_reply        TINYINT(1)   NOT NULL DEFAULT 0,
    sent_at               DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_messages_ticket FOREIGN KEY (ticket_id) REFERENCES support_tickets(ticket_id),
    CONSTRAINT fk_messages_user FOREIGN KEY (sender_user_id) REFERENCES users(user_id),
    CONSTRAINT fk_messages_customer FOREIGN KEY (sender_customer_id) REFERENCES customers(customer_id)
) ENGINE=InnoDB;

-- ---------------------------------------------------------------------------
-- INDEXES
-- ---------------------------------------------------------------------------

CREATE INDEX idx_orders_customer ON orders(customer_id);
CREATE INDEX idx_orders_status ON orders(status);
CREATE INDEX idx_order_items_order ON order_items(order_id);
CREATE INDEX idx_inventory_qty ON inventory_stock(quantity_on_hand);
CREATE INDEX idx_tickets_status ON support_tickets(status);
CREATE INDEX idx_tickets_customer ON support_tickets(customer_id);
