-- PRODUCTS
CREATE TABLE products (
    product_id      SERIAL PRIMARY KEY,
    sku             VARCHAR(50)  UNIQUE NOT NULL,
    name            VARCHAR(200) NOT NULL,
    category        VARCHAR(100),
    mrp             NUMERIC(10,2) NOT NULL,
    cost_price      NUMERIC(10,2),
    stock_quantity  INTEGER NOT NULL DEFAULT 0,
    reorder_level   INTEGER NOT NULL DEFAULT 10,
    is_active       BOOLEAN DEFAULT TRUE,
    platform_meta   JSONB DEFAULT '{}'::jsonb,
    created_at      TIMESTAMPTZ DEFAULT NOW()
);

-- ORDERS
CREATE TABLE orders (
    order_id        VARCHAR(60)  PRIMARY KEY,
    platform        VARCHAR(20)  NOT NULL
                    CHECK (platform IN ('blinkit','zepto','shopify','instamart','bbNow')),
    sku             VARCHAR(50)  NOT NULL REFERENCES products(sku),
    quantity        INTEGER      NOT NULL CHECK (quantity > 0),
    unit_price      NUMERIC(10,2) NOT NULL,
    discount_amount NUMERIC(10,2) DEFAULT 0,
    delivery_fee    NUMERIC(10,2) DEFAULT 0,
    status          VARCHAR(20)  NOT NULL DEFAULT 'pending',
    flags           INTEGER      NOT NULL DEFAULT 0,
    ordered_at      TIMESTAMPTZ  NOT NULL,
    updated_at      TIMESTAMPTZ  DEFAULT NOW()
);

-- STOCK MOVEMENTS (audit ledger)
CREATE TABLE stock_movements (
    movement_id     SERIAL PRIMARY KEY,
    sku             VARCHAR(50) NOT NULL REFERENCES products(sku),
    movement_type   VARCHAR(20) NOT NULL
                    CHECK (movement_type IN ('inward','outward','adjustment','return')),
    quantity        INTEGER     NOT NULL,
    reference_id    VARCHAR(60),
    notes           TEXT,
    moved_at        TIMESTAMPTZ DEFAULT NOW()
);
 --Reconciliation Summary —  PostgreSQL stored function with this exact signature:

   CREATE OR REPLACE FUNCTION get_reconciliation_summary(p_date DATE)
   RETURNS TABLE (
       platform        VARCHAR,
       total_orders    BIGINT,
       delivered_count BIGINT,
       returned_count  BIGINT,
       net_revenue     NUMERIC
   ) ...

   --Filter by
   ordered_at::date = p_date. 
   --Call it from C# as:
   SELECT * FROM get_reconciliation_summary(@date). 
   --Show results in a DataGridView with a date-picker.


--run this query in postgresql for inserting sample products to the products table ( you can also perform crud operations on products manually from product form)
   INSERT INTO products
(sku,name,category,mrp,cost_price,stock_quantity,reorder_level,is_active)
VALUES
('RAZOR001','Razor Blue','Grooming',250,125,7,8,TRUE),

('COMB002','Styling Comb','Grooming',100,30,50,10,TRUE),

('SERUM003','Hair Serum','Grooming',500,370,0,10,TRUE),

('TRIMMER004','Smart Trimmer','Electronics',1499,1050,25,5,TRUE),

('SHAMPOO005','Anti Hairfall Shampoo','Hair Care',349,180,4,10,TRUE),

('BEARDOIL006','Beard Oil Premium','Beard Care',299,120,15,15,TRUE),

('FACEWASH007','Activated Charcoal Face Wash','Skin Care',199,90,2,8,TRUE),

('CREAM008','Moisturizing Cream','Skin Care',249,110,0,5,TRUE),

('WAX009','Hair Styling Wax','Hair Care',399,175,12,10,TRUE),

('BLADES010','Razor Blade Pack','Grooming',149,60,100,20,TRUE);



--run this query in postgresql for inserting sample orders to the orders table ( you can also perform crud operations on orders manually from orders form)

   INSERT INTO orders
(
order_id,
platform,
sku,
quantity,
unit_price,
discount_amount,
delivery_fee,
status,
flags,
ordered_at
)
VALUES

-- Pending Orders (Deactivation Guard)
('ORD1001','blinkit','RAZOR001',2,250,0,0,'pending',1,NOW()),
('ORD1002','zepto','COMB002',1,100,0,40,'processing',0,NOW()),

-- Delivered Orders
('ORD1003','shopify','SERUM003',1,500,0,0,'delivered',0,NOW()),
('ORD1004','instamart','TRIMMER004',1,1499,100,0,'delivered',1,NOW()),
('ORD1005','bbNow','SHAMPOO005',2,349,20,0,'delivered',0,NOW()),

-- COD Orders
('ORD1006','blinkit','BEARDOIL006',2,299,0,0,'pending',1,NOW()),
('ORD1007','zepto','FACEWASH007',3,199,10,40,'processing',1,NOW()),

-- Returned Orders
('ORD1008','shopify','WAX009',1,399,0,0,'cancelled',2,NOW()),
('ORD1009','instamart','BLADES010',4,149,0,40,'cancelled',2,NOW()),

-- COD + Returned
('ORD1010','bbNow','RAZOR001',1,250,0,40,'cancelled',3,NOW()),

-- Partial Delivery Flag
('ORD1011','blinkit','COMB002',5,100,0,40,'processing',4,NOW()),

-- COD + Partial Delivery
('ORD1012','zepto','SERUM003',1,500,0,0,'pending',5,NOW()),

-- More Delivered Orders
('ORD1013','shopify','TRIMMER004',2,1499,200,0,'delivered',0,NOW()),
('ORD1014','instamart','SHAMPOO005',1,349,0,0,'delivered',0,NOW()),
('ORD1015','bbNow','BEARDOIL006',2,299,0,0,'delivered',1,NOW()),

-- Additional Pending Orders
('ORD1016','blinkit','FACEWASH007',2,199,0,40,'pending',0,NOW()),
('ORD1017','zepto','CREAM008',1,249,0,40,'processing',0,NOW()),

-- Additional COD Orders
('ORD1018','shopify','WAX009',2,399,50,0,'pending',1,NOW()),

-- Additional Returned Orders
('ORD1019','instamart','BLADES010',1,149,0,40,'cancelled',2,NOW()),

-- Additional Delivered Orders
('ORD1020','bbNow','RAZOR001',3,250,0,0,'delivered',0,NOW()),

-- Different Dates For Reconciliation Testing
('ORD1021','blinkit','COMB002',2,100,0,40,'pending',0,'2026-06-10'),
('ORD1022','zepto','SERUM003',1,500,0,0,'delivered',0,'2026-06-10'),
('ORD1023','shopify','TRIMMER004',1,1499,100,0,'delivered',1,'2026-06-09'),
('ORD1024','instamart','BEARDOIL006',1,299,0,0,'processing',0,'2026-06-09'),
('ORD1025','bbNow','FACEWASH007',3,199,0,40,'pending',1,'2026-06-08');