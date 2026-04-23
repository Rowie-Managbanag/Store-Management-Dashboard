

CREATE DATABASE IF NOT EXISTS StarBuko
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE StarBuko;


CREATE TABLE IF NOT EXISTS Users (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(50) NOT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (Username),
    INDEX idx_role (Role),
    INDEX idx_isactive (IsActive)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


CREATE TABLE IF NOT EXISTS Products (
    ProductId INT AUTO_INCREMENT PRIMARY KEY,
    ProductName VARCHAR(100) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Description TEXT,
    ImagePath VARCHAR(255),
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_productname (ProductName),
    INDEX idx_isactive (IsActive)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


CREATE TABLE IF NOT EXISTS Transactions (
    TransactionId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    TransactionDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TotalAmount DECIMAL(10, 2) NOT NULL,
    AmountTendered DECIMAL(10, 2) NOT NULL,
    ChangeAmount DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    INDEX idx_userid (UserId),
    INDEX idx_transactiondate (TransactionDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;


CREATE TABLE IF NOT EXISTS TransactionItems (
    TransactionItemId INT AUTO_INCREMENT PRIMARY KEY,
    TransactionId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    Size VARCHAR(50),
    UnitPrice DECIMAL(10, 2) NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (TransactionId) REFERENCES Transactions(TransactionId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    INDEX idx_transactionid (TransactionId),
    INDEX idx_productid (ProductId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES
('admin', 'admin123', 'Administrator', 'Administrator', 1),
('cashier1', 'cashier123', 'Juan Dela Cruz', 'Cashier', 1),
('cashier2', 'cashier123', 'Maria Santos', 'Cashier', 1);


INSERT INTO Products (ProductName, Price, Description, ImagePath, IsActive) VALUES
('Chocolate Chip', 180.00, 'Rich chocolate chip frappuccino', 'chocolate_chip', 1),
('Dark Caramel Frappuccino', 220.00, 'Smooth dark caramel flavored drink', 'dark_caramel_frappucino', 1),
('Dragon Drink', 200.00, 'Refreshing tropical dragon fruit drink', 'dragon_drink', 1),
('Matcha Latte', 210.00, 'Creamy green matcha latte', 'matcha_latte', 1),
('Pink Drink', 190.00, 'Fruity pink refresher', 'pink_drink', 1),
('Strawberries & Cream', 215.00, 'Strawberry with cream toppings', 'strawberries_cream', 1),
('Strawberry Acai', 185.00, 'Acai with strawberry blend', 'strawberry_acai', 1),
('Xoxo Frappuccino', 225.00, 'Signature special frappuccino', 'xoxo_frappucino', 1);

