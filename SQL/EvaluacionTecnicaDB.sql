USE EvaluacionTecnicaDB;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'EvaluacionTecnicaDB')
BEGIN
    CREATE DATABASE EvaluacionTecnicaDB;
END
GO

USE EvaluacionTecnicaDB;
GO

IF OBJECT_ID('dbo.USUARIO', 'U') IS NOT NULL DROP TABLE dbo.USUARIO;
IF OBJECT_ID('dbo.ROLE', 'U') IS NOT NULL DROP TABLE dbo.ROLE;
GO

CREATE TABLE ROLE (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE,
    Usuario_Transaccion NVARCHAR(50) DEFAULT 'USER',
    Fecha_Transaccion DATETIME DEFAULT SYSDATETIME()
);
GO

CREATE TABLE USUARIO (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Cedula BIGINT NOT NULL UNIQUE,
    Usuario_Nombre NVARCHAR(50) NOT NULL UNIQUE,
    Contrasena NVARCHAR(255) NOT NULL,
    Fecha_Nacimiento DATE NOT NULL,
    Usuario_Transaccion NVARCHAR(50) DEFAULT 'USER',
    Fecha_Transaccion DATETIME DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Usuario_Role FOREIGN KEY (RoleId) REFERENCES ROLE(Id)
);
GO

CREATE INDEX IX_Usuario_Fecha_Nacimiento ON USUARIO(Fecha_Nacimiento);
GO
USE EvaluacionTecnicaDB;
GO

-- Insert Roles
INSERT INTO ROLE (Nombre) VALUES ('ADMIN');
INSERT INTO ROLE (Nombre) VALUES ('DESARROLLADOR');
GO

-- Insert Usuarios
-- (1) Simetrica, Consulting, ADMIN, ADMIN, 2532222135, 1990-01-01
INSERT INTO USUARIO (RoleId, Nombre, Apellido, Cedula, Usuario_Nombre, Contrasena, Fecha_Nacimiento)
SELECT Id, 'Simetrica', 'Consulting', 2532222135, 'ADMIN', 'AQAAAAEAACcQAAAAEJFzeSg2WgnVbR0KDKtgAj3MB6h1P7nQdNwZg0+uVBSmdQYyO1FlB3EBgWDf9iMN7Q==', '1990-01-01'
FROM ROLE WHERE Nombre = 'ADMIN';

-- (2) Nombre_desarrollador, Consulting, DESARROLLADOR, APLICANTE, 0000000000, 2000-02-25
INSERT INTO USUARIO (RoleId, Nombre, Apellido, Cedula, Usuario_Nombre, Contrasena, Fecha_Nacimiento)
SELECT Id, 'Nombre_desarrollador', 'Consulting', 0000000000, 'APLICANTE', 'AQAAAAEAACcQAAAAEJFzeSg2WgnVbR0KDKtgAj3MB6h1P7nQdNwZg0+uVBSmdQYyO1FlB3EBgWDf9iMN7Q==', '2000-02-25'
FROM ROLE WHERE Nombre = 'DESARROLLADOR';
GO
USE EvaluacionTecnicaDB;
GO

-- 1. INNER JOIN
-- Obtener usuarios con sus roles
SELECT U.Nombre, U.Apellido, R.Nombre as Rol
FROM USUARIO U
INNER JOIN ROLE R ON U.RoleId = R.Id;
GO

-- 2. LEFT JOIN
-- Obtener todos los roles y los usuarios asignados (si existen)
SELECT R.Nombre as Rol, U.Nombre as Usuario
FROM ROLE R
LEFT JOIN USUARIO U ON R.Id = U.RoleId;
GO

-- 3. RIGHT JOIN
-- Obtener todos los usuarios y sus roles (aunque el rol no exista, lo cual no debería pasar por FK)
SELECT U.Nombre as Usuario, R.Nombre as Rol
FROM ROLE R
RIGHT JOIN USUARIO U ON R.Id = U.RoleId;
GO

-- 4. FULL JOIN
-- Obtener todos los roles y usuarios, coincidan o no
SELECT R.Nombre as Rol, U.Nombre as Usuario
FROM ROLE R
FULL OUTER JOIN USUARIO U ON R.Id = U.RoleId;
GO

-- 5. Sub-consulta
-- Obtener usuarios que tienen el rol de 'ADMIN'
SELECT Nombre, Apellido
FROM USUARIO
WHERE RoleId = (SELECT Id FROM ROLE WHERE Nombre = 'ADMIN');
GO
