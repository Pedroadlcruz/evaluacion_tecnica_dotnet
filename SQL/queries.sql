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
