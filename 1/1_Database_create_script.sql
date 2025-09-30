-- (User, Role, UserRole): La Permite que una persona sea Comprador para una transacción, Vendedor para otra, o incluso Administrador del sistema.
CREATE TABLE [User] (
    IdUser INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Phone NVARCHAR(20),
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE [Role] (
    IdRole INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO [Role] (RoleName) VALUES ('Seller'), ('Buyer'), ('Admin');

CREATE TABLE [UserRole] (
    IdRole INT NOT NULL FOREIGN KEY REFERENCES [Role](IdRole),
    IdUser INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    PRIMARY KEY (IdRole, IdUser)
);
--*******************************************************************************************************************************************************
CREATE TABLE [Location] (
    IdLocation INT PRIMARY KEY IDENTITY(1,1),
    ZipCode NVARCHAR(10) NOT NULL UNIQUE
);

-- (CarMake, CarModel, CarSubModel): Esto elimina la repetición de nombres de texto y garantiza la consistencia de los datos (ej., una marca se escribe solo una vez)
CREATE TABLE [CarMake] (
    IdMake INT PRIMARY KEY IDENTITY(1,1),
    MakeName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE [CarModel] (
    IdModel INT PRIMARY KEY IDENTITY(1,1),
    IdMake INT NOT NULL FOREIGN KEY REFERENCES [CarMake](IdMake),
    ModelName NVARCHAR(50) NOT NULL,
    UNIQUE(IdMake, ModelName)
);

CREATE TABLE [CarSubModel] (
    IdSubModel INT PRIMARY KEY IDENTITY(1,1),
    IdModel INT NOT NULL FOREIGN KEY REFERENCES [CarModel](IdModel),
    SubModelName NVARCHAR(50) NOT NULL,
    UNIQUE(IdModel, SubModelName)
);
-- Tabla Car solo almacena IDs
CREATE TABLE [Car] (
    IdCar INT PRIMARY KEY IDENTITY(1,1),
    [Year] INT NOT NULL,
    IdMake INT NOT NULL FOREIGN KEY REFERENCES [CarMake](IdMake),
    IdModel INT NOT NULL FOREIGN KEY REFERENCES [CarModel](IdModel),
    IdSubModel INT NULL FOREIGN KEY REFERENCES [CarSubModel](IdSubModel),
    IdSeller INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    IdLocation INT NOT NULL FOREIGN KEY REFERENCES [Location](IdLocation),
    CreatedDate DATETIME DEFAULT GETDATE()
);
--*******************************************************************************************************************************************************
CREATE TABLE [BuyerCoverage] (
    IdBuyerCoverage INT PRIMARY KEY IDENTITY(1,1),
    IdBuyer INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    IdLocation INT NOT NULL FOREIGN KEY REFERENCES [Location](IdLocation),
    BaseAmount DECIMAL(10, 2) NOT NULL, 
    IsActive BIT DEFAULT 1,
    UNIQUE(IdBuyer, IdLocation)
);

CREATE TABLE [SaleCase] (
    IdCase INT PRIMARY KEY IDENTITY(1,1), 
    IdCar INT NOT NULL FOREIGN KEY REFERENCES [Car](IdCar),
    IdCreatorUser INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

CREATE TABLE [Quote] (
    IdQuote INT PRIMARY KEY IDENTITY(1,1),
    IdCase INT NOT NULL FOREIGN KEY REFERENCES [SaleCase](IdCase),
    IdBuyer INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    Amount DECIMAL(10, 2) NOT NULL,
    IsCurrent BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE(),
    INDEX IX_Quote_Current UNIQUE (IdCase, IsCurrent) WHERE IsCurrent = 1 -- Garantizar que solo una fila de "SaleCase" esté marcada como "Actual" a la vez y agiliza la búsuqeda en la db buscando sólo por el índie filtrado "IX_Quote_Current" y no en toda la tabla
);

CREATE TABLE [SaleStatus] (
    IdStatus INT PRIMARY KEY IDENTITY(1,1),
    StatusName NVARCHAR(50) NOT NULL UNIQUE,
    RequiresDate BIT DEFAULT 0, 
    [Order] INT NOT NULL
);

INSERT INTO [SaleStatus] (StatusName, RequiresDate, [Order]) VALUES 
('Pending Acceptance', 0, 1),
('Accepted', 0, 2),
('Picked Up', 1, 3),
('Completed', 0, 4),
('Cancelled', 0, 5);

CREATE TABLE [StatusHistory] (
    IdStatusHistory INT PRIMARY KEY IDENTITY(1,1),
    IdCase INT NOT NULL FOREIGN KEY REFERENCES [SaleCase](IdCase),
    IdStatus INT NOT NULL FOREIGN KEY REFERENCES [SaleStatus](IdStatus),
    StatusDate DATETIME NULL, 
    IdModifierUser INT NOT NULL FOREIGN KEY REFERENCES [User](IdUser),
    ModifiedDate DATETIME DEFAULT GETDATE(),
    Notes NVARCHAR(MAX),
    IsCurrent BIT DEFAULT 0,
    INDEX IX_StatusHistory_Current UNIQUE (IdCase, IsCurrent) WHERE IsCurrent = 1 -- Garantizar que solo una fila de "SaleCase" esté marcada como "Actual" a la vez y agiliza la búsuqeda en la db buscando sólo por el índie filtrado "IX_StatusHistory_Current" y no en toda la tabla
);

-- Estos son índices de Clave Foránea (FK), su objetivo es acelerar las consultas de búsqueda y unión, especialmente cuando se busca en tablas grandes como Quote o StatusHistory a partir de la entidad principal SaleCase.
CREATE INDEX IX_Car_Location ON [Car](IdLocation);
CREATE INDEX IX_BuyerCoverage_Buyer ON [BuyerCoverage](IdBuyer);
CREATE INDEX IX_Quote_Case ON [Quote](IdCase);
CREATE INDEX IX_StatusHistory_Case ON [StatusHistory](IdCase);
