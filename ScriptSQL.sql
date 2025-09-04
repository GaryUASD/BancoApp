CREATE DATABASE BancoDB;
GO

USE BancoDB;
GO

CREATE TABLE Cuentas (
    Id INT PRIMARY KEY IDENTITY,
    NumeroCuenta NVARCHAR(20) NOT NULL,
    Saldo DECIMAL(18,2) NOT NULL
);

CREATE TABLE Transacciones (
    Id INT PRIMARY KEY IDENTITY,
    CuentaOrigenId INT NOT NULL,
    CuentaDestinoId INT NOT NULL,
    Monto DECIMAL(18,2) NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CuentaOrigenId) REFERENCES Cuentas(Id),
    FOREIGN KEY (CuentaDestinoId) REFERENCES Cuentas(Id)
);

-- Datos de prueba
INSERT INTO Cuentas (NumeroCuenta, Saldo) VALUES ('1001', 5000);
INSERT INTO Cuentas (NumeroCuenta, Saldo) VALUES ('1002', 3000);
INSERT INTO Cuentas (NumeroCuenta, Saldo) VALUES ('1003', 10000);
