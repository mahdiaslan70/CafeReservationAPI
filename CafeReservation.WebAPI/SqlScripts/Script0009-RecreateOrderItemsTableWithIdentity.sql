DROP TABLE OrderItems;

CREATE TABLE OrderItems(
Id		INT		IDENTITY(1,1)		NOT NULL,
OrderId		UNIQUEIDENTIFIER		NOT NULL,
MenuItemId		INT					NOT NULL,
Quantity		INT					NOT NULL,
UnitPrice		DECIMAL(18,2)		NOT NULL,

CONSTRAINT PK_OrderItems PRIMARY KEY (Id),
CONSTRAINT FK_OrderItems_Orders 
	FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
CONSTRAINT FK_OrderItems_MenuItems 
	FOREIGN KEY (MenuItemId) REFERENCES MenuItems(Id),
CONSTRAINT CHK_OrderItems_UnitPrice CHECK (UnitPrice >= 0),
CONSTRAINT CHK_OrderItems_Quantity CHECK (Quantity > 0)
);

CREATE INDEX IX_OrderItems_OrderId ON OrderItems(OrderId);