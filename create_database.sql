
CREATE DATABASE CarsDb;


USE CarsDb;
GO

CREATE TABLE dbo.Autos (
    Id               INT IDENTITY(1,1)  NOT NULL,
    Marca            NVARCHAR(100)      NOT NULL,
    Modelo           NVARCHAR(100)      NOT NULL,
    Año              INT                NOT NULL,
    TipoAuto         NVARCHAR(50)       NOT NULL,
    CantidadAsientos INT                NOT NULL,
    Color            NVARCHAR(50)       NOT NULL,
    Transmision      NVARCHAR(50)       NULL,
    Combustible      NVARCHAR(50)       NULL,
    Precio           DECIMAL(10,2)      NULL,
    Placa            NVARCHAR(50)       NULL,
    FechaRegistro    DATETIME2          NOT NULL  DEFAULT GETUTCDATE(),
    Activo           BIT                NOT NULL  DEFAULT 1,

    CONSTRAINT PK_Autos PRIMARY KEY (Id),
    CONSTRAINT CK_Autos_Año CHECK (Año BETWEEN 1886 AND 2100),
    CONSTRAINT CK_Autos_Asientos CHECK (CantidadAsientos BETWEEN 1 AND 20),
    CONSTRAINT CK_Autos_Precio CHECK (Precio IS NULL OR Precio >= 0)
);
GO

CREATE UNIQUE INDEX IX_Autos_Placa
    ON dbo.Autos (Placa)
    WHERE Placa IS NOT NULL;
GO

INSERT INTO dbo.Autos (Marca, Modelo, Año, TipoAuto, CantidadAsientos, Color, Transmision, Combustible, Precio, Placa, FechaRegistro)
VALUES
    ('Toyota',     'Corolla', 2022, 'Sedán',    5, 'Blanco', 'Automático', 'Gasolina',  22000.00, 'ABC-123', '2024-01-15'),
    ('Honda',      'CR-V',    2023, 'SUV',       5, 'Gris',   'Automático', 'Gasolina',  31000.00, 'DEF-456', '2024-02-10'),
    ('Ford',       'F-150',   2021, 'Pickup',    5, 'Negro',  'Automático', 'Gasolina',  38000.00, 'GHI-789', '2024-03-05'),
    ('Tesla',      'Model 3', 2023, 'Sedán',     5, 'Rojo',   'Automático', 'Eléctrico', 42000.00, 'JKL-012', '2024-04-20'),
    ('Volkswagen', 'Golf',    2022, 'Hatchback', 5, 'Azul',   'Manual',     'Gasolina',  25000.00, 'MNO-345', '2024-05-12');
GO
