# RetailPulse – Mini Order & Inventory Tracker

## Overview

RetailPulse is a Windows Forms desktop application built using C# and PostgreSQL for managing products, orders, inventory movements, CSV imports, and business reports for FMCG operations across multiple sales platforms.

Technology Stack:

* C# (.NET 8)
* Windows Forms (WinForms)
* PostgreSQL 15/16
* Npgsql
* Git & GitHub

---

## Features

### Product Management

* Add Product
* Update Product
* Delete Product
* Refresh Product List
* Product Deactivation Guard
* DataGridView Row Coloring

### Row Colors:

* Red → stock_quantity = 0
* Amber → stock_quantity <= reorder_level

### Deactivation Guard

A product cannot be deactivated if there are orders with:

* pending status
* processing status

The application displays the count and order IDs and blocks deactivation.

---

## Order Management

* Add Order
* Update Order
* Delete Order
* Refresh Orders

Supported Platforms:

* blinkit
* zepto
* shopify
* instamart
* bbNow

---

## Bit Flag Logic

Flags column stores multiple boolean states.

| Bit | Value | Meaning                                 |
| --- | ----- | --------------------------------------- |
| 0   | 1     | COD                                     |
| 1   | 2     | Returned                                |
| 2   | 4     | Partial Delivery / Delivery Fee Warning |

Examples:

* 1 = COD
* 2 = Returned
* 3 = COD + Returned
* 5 = COD + Partial Delivery

---

## CSV Bulk Import

Supported CSV Header:

order_id,platform,sku,quantity,unit_price,discount_amount,delivery_fee,status,is_cod,ordered_at

### CSV Rules Implemented

#### SKU Prefix Removal

CSV SKU:

BSC-RAZOR001

Stored SKU:

RAZOR001

---

#### IST to UTC Conversion

ordered_at values are supplied in IST.

The application converts them to UTC before saving.

---

#### COD Mapping

CSV:

is_cod = 1

Stored:

flags |= 1

---

#### Delivery Fee Validation

subtotal = (unit_price × quantity) − discount_amount

Rule:

* subtotal >= 299 → delivery_fee = 0
* subtotal < 299 → delivery_fee = 40

If CSV fee is incorrect:

* Bit 2 is set on flags
* Warning is shown after import

---

## Duplicate Handling Decision

### Definition of a Duplicate

A duplicate is any CSV row whose `order_id` already exists in the `orders` table.

Since `order_id` is the primary key and uniquely identifies an order, the application treats any repeated `order_id` as a duplicate record.

### Chosen Strategy

During CSV import:

1. Check whether the `order_id` already exists in the database.
2. If it exists:

   * Skip the row.
   * Increment the duplicate counter.
   * Continue processing the remaining rows.
3. If it does not exist:

   * Import the order normally.

### Reasoning

I chose a "skip and continue" strategy because an order represents a business transaction and should remain immutable once recorded.

Automatically updating or overwriting an existing order from a CSV file could accidentally modify historical sales data and inventory records.

By skipping duplicate orders and continuing the import process, the application preserves data integrity while ensuring that valid rows are still imported successfully.

### Example

If the database already contains:

Order ID: ORD2001

and the CSV contains:

ORD2001,blinkit,BSC-RAZOR001,...

the row is treated as a duplicate, skipped, and reported in the import summary.

Result:

* Imported Rows: X
* Duplicates: 1
* Import Continues Successfully
  
---

## Stock Movement Logic

Implemented movement types:

* outward
* return

### Delivered Orders

When status becomes delivered:

1. Create outward stock movement
2. Deduct stock quantity

### Returned Orders

When returned flag is set:

1. Create return stock movement
2. Restore stock quantity

---

## Double Count Prevention

Before creating a stock movement:

Check:

* reference_id
* movement_type

If already present:

* Skip movement creation
* Skip stock update

This prevents duplicate stock deductions or restorations caused by repeated updates.

---

## Reports

### Platform Summary

Displays total orders grouped by platform.

### Top 5 SKU Revenue

Revenue Formula:

(unit_price × quantity) − discount_amount

Returns top 5 revenue-generating SKUs.

### Reorder Alert

Shows products where:

stock_quantity <= reorder_level

### Reconciliation Summary

Implemented as PostgreSQL stored function:

get_reconciliation_summary(p_date DATE)

Returns:

* platform
* total_orders
* delivered_count
* returned_count
* net_revenue

Displayed using DateTimePicker and DataGridView.

---

## Setup Steps

### 1. Create Database

CREATE DATABASE retailpulse_db;

### 2. Execute Schema

Run schema.sql

### 3. Update Connection String

Modify App.config:

<connectionStrings>
  <add name="RetailPulseDb"
       connectionString="Host=localhost;Port=5432;Database=retailpulse_db;Username=postgres;Password=YOUR_PASSWORD" />
</connectionStrings>

Update App.config with your PostgreSQL username and password before running the application.

### 4. Build Project

Restore NuGet packages:

* Npgsql
* System.Configuration.ConfigurationManager

### 5. Run Application

Set MainForm as startup form and execute.

---

## Known Limitations

* CSV parser assumes comma-separated values without embedded commas.
* No authentication system.
* No pagination for large datasets.
* No CSV export functionality.

