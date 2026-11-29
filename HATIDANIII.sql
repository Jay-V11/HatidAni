DROP DATABASE IF EXISTS PROJECT;
CREATE DATABASE IF NOT EXISTS PROJECT;
USE PROJECT;

CREATE TABLE IF NOT EXISTS farmer (
    farmer_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(30) UNIQUE NOT NULL,
    name VARCHAR(80) NOT NULL,
    email VARCHAR(80) UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL,
    backup_password VARCHAR(30) NOT NULL,
    contact_no VARCHAR(15) UNIQUE NOT NULL,
    farm_name VARCHAR(80) NOT NULL,
    location VARCHAR(120) NOT NULL,
    years_farming INT NOT NULL DEFAULT 1,
    credit_balance DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    must_change_password TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    last_online DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS vendor (
    vendor_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(30) UNIQUE NOT NULL,
    name VARCHAR(80) NOT NULL,
    email VARCHAR(80) UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL,
    backup_password VARCHAR(30) NOT NULL,
    contact_no VARCHAR(15) UNIQUE NOT NULL,
    market_location VARCHAR(120) NOT NULL,
    stall_name VARCHAR(80) NOT NULL,
    must_change_password TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    last_online DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS admin (
    admin_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(30) UNIQUE NOT NULL,
    name VARCHAR(80) NOT NULL,
    email VARCHAR(80) UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL,
    backup_password VARCHAR(30) NOT NULL,
    contact_no VARCHAR(15) UNIQUE NOT NULL,
    address VARCHAR(120) NOT NULL,
    department VARCHAR(50) NOT NULL,
    must_change_password TINYINT(1) NOT NULL DEFAULT 0,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    last_online DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS inventory (
    inventory_id INT AUTO_INCREMENT PRIMARY KEY,
    farmer_id INT NOT NULL,
    crop_type VARCHAR(30) NOT NULL,
    variety_name VARCHAR(80) NOT NULL,
    weight DECIMAL(10,2) NOT NULL,
    harvest_date DATE NOT NULL,
    expiry_date DATE NOT NULL,
    shelf_life_days INT NOT NULL DEFAULT 6,
    is_cured TINYINT(1) NULL,
    moisture_percent DECIMAL(5,2) NULL,
    prices DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    is_cancelled TINYINT(1) NOT NULL DEFAULT 0,
    cancellation_reason VARCHAR(255) NOT NULL DEFAULT '',
    FOREIGN KEY (farmer_id) REFERENCES farmer (farmer_id)
) AUTO_INCREMENT = 101;

CREATE TABLE IF NOT EXISTS orders (
    order_id INT AUTO_INCREMENT PRIMARY KEY,
    vendor_id INT NOT NULL,
    requested_crop VARCHAR(80) NOT NULL,
    requested_weight DECIMAL(10,2) NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    total_amount DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    payment_term VARCHAR(20) NOT NULL DEFAULT 'COD',
    date_ordered DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    eta DATETIME NOT NULL,
    order_status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    payment_status VARCHAR(30) NOT NULL DEFAULT 'COD - On Delivery',
    cancellation_reason VARCHAR(255) NOT NULL DEFAULT '',
    FOREIGN KEY (vendor_id) REFERENCES vendor (vendor_id)
) AUTO_INCREMENT = 501;

CREATE TABLE IF NOT EXISTS qcinspection (
    inspection_id INT AUTO_INCREMENT PRIMARY KEY,
    inventory_id INT NOT NULL,
    admin_id INT NOT NULL,
    quality_grade VARCHAR(15) NOT NULL,
    visual_score TINYINT NOT NULL,
    firmness_check VARCHAR(20) NOT NULL DEFAULT 'Firm',
    defect_spoilage_percent DECIMAL(5,2) NOT NULL DEFAULT 0.00,
    QCI_status VARCHAR(15) NOT NULL
        CHECK (QCI_status IN ('Approved','Rejected','Pending')),
    suggested_retail_price DECIMAL(10,2) NOT NULL DEFAULT 0.00,
    review VARCHAR(255) NOT NULL DEFAULT '',
    inspected_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (inventory_id) REFERENCES inventory (inventory_id),
    FOREIGN KEY (admin_id) REFERENCES admin (admin_id)
);

CREATE TABLE IF NOT EXISTS order_details (
    detail_id INT AUTO_INCREMENT PRIMARY KEY,
    inventory_id INT NOT NULL,
    order_id INT NOT NULL,
    admin_id INT NOT NULL,
    dispatched_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    day_delivered DATE NULL,
    ETA_delivery TIME NULL,
    order_status VARCHAR(20) NOT NULL DEFAULT 'Allocated'
        CHECK (order_status IN ('Allocated','Delivering','Delivered','Failed')),
    FOREIGN KEY (inventory_id) REFERENCES inventory (inventory_id),
    FOREIGN KEY (order_id) REFERENCES orders (order_id),
    FOREIGN KEY (admin_id) REFERENCES admin (admin_id)
);

CREATE TABLE IF NOT EXISTS payment (
    payment_id INT AUTO_INCREMENT PRIMARY KEY,
    detail_id INT NOT NULL,
    farmer_id INT NOT NULL,
    vendor_id INT NOT NULL,
    admin_id INT NOT NULL,
    payment_status VARCHAR(15) NOT NULL DEFAULT 'Pending'
        CHECK (payment_status IN ('Pending','Paid','Failed')),
    total_amount DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (detail_id) REFERENCES order_details (detail_id),
    FOREIGN KEY (farmer_id) REFERENCES farmer (farmer_id),
    FOREIGN KEY (vendor_id) REFERENCES vendor (vendor_id),
    FOREIGN KEY (admin_id) REFERENCES admin (admin_id)
) AUTO_INCREMENT = 901;

INSERT INTO farmer (username, name, email, password, backup_password, contact_no, farm_name, location, years_farming, credit_balance, last_online)
VALUES
    ('farmer1', 'Jobert Austria', 'austriajobert@gmail.com', 'Password123', 'BK-FARMER1', '09223513455', 'Austria Family Farm', '14 Santiago St. Valenzuela City', 12, 0.00, NOW()),
    ('juan123', 'Juan Dela Cruz', 'juan@gmail.com', 'juanpass123', 'backupjuan', '09123456789', 'Green Valley Farm', 'Quezon City', 8, 0.00, NOW()),
    ('maria456', 'Maria Santos', 'maria@gmail.com', 'mariapass456', 'backupmaria', '09234567890', 'Sunrise Farm', 'Bulacan', 6, 0.00, NOW());

INSERT INTO vendor (username, name, email, password, backup_password, contact_no, market_location, stall_name, last_online)
VALUES
    ('vendor1', 'Tobias Reyes', 'tobias.reyes@gmail.com', 'Password123', 'BK-VENDOR1', '09175550101', 'Quezon City Central Market', 'Toby''s Fresh Produce Stall', NOW()),
    ('vendor001', 'Carlos Reyes', 'carlos@gmail.com', 'carlospass123', 'backupcarlos', '09123456780', 'Quezon City', 'Fresh Vegetables Stall', NOW()),
    ('vendor002', 'Angela Santos', 'angela@gmail.com', 'angelapass456', 'backupangela', '09234567891', 'Bulacan', 'Fruit Paradise', NOW());

INSERT INTO admin (username, name, email, password, backup_password, contact_no, address, department, last_online)
VALUES
    ('admin', 'Khabib Nurmagovedov', 'admin@hatidani.com', 'AdminPassword123', 'BK-ADMIN01', '09000000000', '14, Schlovic Dagestan', 'System Operations & Logistics', NOW()),
    ('admin001', 'John Smith', 'john@gmail.com', 'johnpass123', 'backupjohn', '09123456781', 'Quezon City', 'IT', NOW()),
    ('admin002', 'Mary Johnson', 'mary@gmail.com', 'marypass456', 'backupmary', '09234567892', 'Manila', 'Finance', NOW());

INSERT INTO inventory (farmer_id, crop_type, variety_name, weight, harvest_date, expiry_date, shelf_life_days, is_cured, moisture_percent, prices, is_cancelled, cancellation_reason)
VALUES
-- Perishables (8) -> inventory_id 101 to 108
    (1, 'Perishables', 'Chinese Cabbage (Pechay)', 120.00, '2026-11-28', '2026-12-04', 6, NULL, NULL,  60.00, 0, ''),
    (1, 'Perishables', 'Kamatis (Tomato)',         110.00, '2026-11-28', '2026-12-04', 6, NULL, NULL,  65.00, 0, ''),
    (2, 'Perishables', 'Talong (Eggplant)',        100.00, '2026-11-28', '2026-12-04', 6, NULL, NULL,  70.00, 0, ''),
    (2, 'Perishables', 'Sitaw (String Beans)',      85.00, '2026-11-28', '2026-12-04', 6, NULL, NULL,  80.00, 0, ''),
    (3, 'Perishables', 'Ampalaya (Bitter Gourd)',   90.00, '2026-11-29', '2026-12-05', 6, NULL, NULL,  95.00, 0, ''),
    (3, 'Perishables', 'Repolyo (Cabbage)',        115.00, '2026-11-27', '2026-12-03', 6, NULL, NULL,  55.00, 0, ''),
    (1, 'Perishables', 'Okra',                      80.00, '2026-11-29', '2026-12-05', 6, NULL, NULL,  65.00, 0, ''),
    (2, 'Perishables', 'Sayote (Chayote)',         140.00, '2026-11-28', '2026-12-04', 6, NULL, NULL,  45.00, 0, ''),

-- Root Crops (5) -> inventory_id 109 to 113
    (1, 'Root Crops',  'Karot (Carrot)',           130.00, '2026-11-27', '2026-12-27', 30, 1,   NULL,  85.00, 0, ''),
    (2, 'Root Crops',  'Patatas (Potato)',         150.00, '2026-11-27', '2026-12-27', 30, 1,   NULL,  90.00, 0, ''),
    (3, 'Root Crops',  'Sibuyas (Red Onion)',       95.00, '2026-11-26', '2026-12-26', 30, 1,   NULL, 120.00, 0, ''),
    (1, 'Root Crops',  'Bawang (Garlic)',           70.00, '2026-11-26', '2026-12-26', 30, 1,   NULL, 140.00, 0, ''),
    (2, 'Root Crops',  'Luya (Ginger)',             80.00, '2026-11-26', '2026-12-26', 30, 1,   NULL, 110.00, 0, ''),

-- Grains & Legumes (5) -> inventory_id 114 to 118
    (1, 'Grains',      'Palay (Well-Milled Rice)', 300.00, '2026-11-25', '2027-05-24', 180, NULL, 12.50,  48.00, 0, ''),
    (2, 'Grains',      'Mais (Yellow Corn)',       220.00, '2026-11-26', '2027-05-25', 180, NULL, 13.00,  38.00, 0, ''),
    (3, 'Grains',      'Mais (White Corn)',        190.00, '2026-11-26', '2027-05-25', 180, NULL, 13.20,  40.00, 0, ''),
    (1, 'Grains',      'Monggo (Mung Beans)',      130.00, '2026-11-25', '2027-05-24', 180, NULL, 11.80,  95.00, 0, ''),
    (3, 'Grains',      'Mani (Peanuts)',           115.00, '2026-11-25', '2027-05-24', 180, NULL, 10.50, 105.00, 0, '');

INSERT INTO qcinspection (inventory_id, admin_id, quality_grade, visual_score, firmness_check, defect_spoilage_percent, QCI_status, suggested_retail_price, review, inspected_at)
VALUES
    (101, 1, 'Grade A', 95, 'Firm',     2.00, 'Approved',  60.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (102, 1, 'Grade A', 94, 'Firm',     2.50, 'Approved',  65.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (103, 2, 'Grade A', 92, 'Firm',     3.00, 'Approved',  70.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (104, 2, 'Grade A', 91, 'Firm',     3.50, 'Approved',  80.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (105, 3, 'Grade A', 96, 'Firm',     1.50, 'Approved',  95.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (106, 3, 'Grade B', 84, 'Moderate', 5.50, 'Approved',  55.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (107, 1, 'Grade A', 93, 'Firm',     2.00, 'Approved',  65.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (108, 2, 'Grade A', 90, 'Firm',     3.00, 'Approved',  45.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (109, 1, 'Grade A', 95, 'Firm',     1.50, 'Approved',  85.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (110, 2, 'Grade A', 93, 'Firm',     2.00, 'Approved',  90.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (111, 3, 'Grade A', 94, 'Firm',     2.00, 'Approved', 120.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (112, 1, 'Grade A', 96, 'Firm',     1.00, 'Approved', 140.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (113, 2, 'Grade A', 92, 'Firm',     2.50, 'Approved', 110.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (114, 1, 'Grade A', 97, 'Firm',     1.00, 'Approved',  48.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (115, 2, 'Grade A', 94, 'Firm',     1.50, 'Approved',  38.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (116, 3, 'Grade B', 85, 'Moderate', 4.50, 'Approved',  40.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (117, 1, 'Grade A', 95, 'Firm',     1.50, 'Approved',  95.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY)),
    (118, 3, 'Grade A', 93, 'Firm',     2.00, 'Approved', 105.00, '', DATE_SUB(NOW(), INTERVAL 1 DAY));
    
INSERT INTO orders (vendor_id, requested_crop, requested_weight, unit_price, total_amount, payment_term, date_ordered, eta, order_status, payment_status)
VALUES
    (1, 'Chinese Cabbage (Pechay)', 50.00, 60.00, 3000.00, 'COD', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_ADD(NOW(), INTERVAL 1 DAY), 'Pending', 'COD - On Delivery');
    
    -- Adds 5 Pending batches across Perishables, Root Crops, and Grains (no qcinspection rows yet)
INSERT INTO inventory (farmer_id, crop_type, variety_name, weight, harvest_date, expiry_date, shelf_life_days, is_cured, moisture_percent, prices, is_cancelled, cancellation_reason)
VALUES
    (1, 'Perishables', 'Kamatis (Tomato)',    65.00, '2026-11-29', '2026-12-05',   6, NULL,  NULL,  65.00, 0, ''),
    (2, 'Perishables', 'Talong (Eggplant)',   75.00, '2026-11-29', '2026-12-05',   6, NULL,  NULL,  70.00, 0, ''),
    (2, 'Root Crops',  'Karot (Carrot)',      90.00, '2026-11-29', '2026-12-29',  30,    1,  NULL,  85.00, 0, ''),
    (3, 'Root Crops',  'Sibuyas (Red Onion)', 80.00, '2026-11-29', '2026-12-29',  30,    1,  NULL, 120.00, 0, ''),
    (3, 'Grains',      'Mani (Peanuts)',     100.00, '2026-11-29', '2027-05-28', 180, NULL, 10.80, 105.00, 0, '');