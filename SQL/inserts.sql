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
