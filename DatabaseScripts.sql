-- Create Users table for authentication
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username VARCHAR(50) NOT NULL UNIQUE,
        Password VARCHAR(100) NOT NULL,
        FullName VARCHAR(100) NOT NULL,
        UserType VARCHAR(20) NOT NULL, -- 'Admin' or 'Customer'
        Email VARCHAR(100),
        Phone VARCHAR(20),
        CreatedDate DATETIME DEFAULT GETDATE()
    );
    
    -- Insert default admin user
    INSERT INTO Users (Username, Password, FullName, UserType)
    VALUES ('admin', 'admin123', 'System Administrator', 'Admin');
    
    -- Insert default customer user
    INSERT INTO Users (Username, Password, FullName, UserType)
    VALUES ('customer', 'customer123', 'Test Customer', 'Customer');
END

-- Create FoodItems table for food menu
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FoodItems')
BEGIN
    CREATE TABLE FoodItems (
        FoodID INT PRIMARY KEY IDENTITY(1,1),
        FoodName VARCHAR(100) NOT NULL,
        Description VARCHAR(255),
        Category VARCHAR(50),
        Price DECIMAL(10,2) NOT NULL,
        IsAvailable BIT DEFAULT 1,
        ImagePath VARCHAR(255)
    );
    
    -- Insert sample food items
    INSERT INTO FoodItems (FoodName, Description, Category, Price)
    VALUES 
        ('Chicken Adobo', 'Filipino chicken dish marinated in vinegar, soy sauce, and spices', 'Main Course', 150.00),
        ('Sinigang na Baboy', 'Pork in sour tamarind soup with vegetables', 'Soup', 180.00),
        ('Pancit Canton', 'Stir-fried noodles with meat and vegetables', 'Noodles', 120.00),
        ('Halo-Halo', 'Mixed dessert with shaved ice, sweet beans, and fruits', 'Dessert', 90.00),
        ('Lumpia Shanghai', 'Filipino spring rolls with ground pork', 'Appetizer', 80.00),
        ('Lechon Kawali', 'Deep-fried pork belly', 'Main Course', 200.00),
        ('Beef Caldereta', 'Beef stew with tomato sauce and liver spread', 'Main Course', 220.00),
        ('Leche Flan', 'Filipino caramel custard dessert', 'Dessert', 70.00);
END

-- Modify existing FoodOrders table to include new fields
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'FoodOrders')
BEGIN
    -- Check if OrderStatus column exists, if not add it
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'OrderStatus' AND object_id = OBJECT_ID('FoodOrders'))
    BEGIN
        ALTER TABLE FoodOrders
        ADD OrderStatus VARCHAR(20) DEFAULT 'Pending';
    END
    
    -- Check if UserID column exists, if not add it
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'UserID' AND object_id = OBJECT_ID('FoodOrders'))
    BEGIN
        ALTER TABLE FoodOrders
        ADD UserID INT;
    END
    
    -- Check if FoodID column exists, if not add it
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'FoodID' AND object_id = OBJECT_ID('FoodOrders'))
    BEGIN
        ALTER TABLE FoodOrders
        ADD FoodID INT;
    END
    
    -- Add foreign key constraints if they don't exist
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_FoodOrders_Users')
    BEGIN
        ALTER TABLE FoodOrders
        ADD CONSTRAINT FK_FoodOrders_Users FOREIGN KEY (UserID) REFERENCES Users(UserID);
    END
    
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_FoodOrders_FoodItems')
    BEGIN
        ALTER TABLE FoodOrders
        ADD CONSTRAINT FK_FoodOrders_FoodItems FOREIGN KEY (FoodID) REFERENCES FoodItems(FoodID);
    END
END
