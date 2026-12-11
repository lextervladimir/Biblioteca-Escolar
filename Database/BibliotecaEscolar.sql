-- Base de datos de la Biblioteca Escolar (SQL Server)
-- Ejecutar completo en SQL Server Management Studio (F5)
IF DB_ID(N'BibliotecaEscolar') IS NULL
    CREATE DATABASE BibliotecaEscolar;
GO
USE BibliotecaEscolar;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE dbo.Autores (
    Id      INT IDENTITY(1,1) CONSTRAINT PK_Autores PRIMARY KEY,
    Nombre  NVARCHAR(100) NOT NULL CONSTRAINT UQ_Autores_Nombre UNIQUE
);

CREATE TABLE dbo.Categorias (
    Id      INT IDENTITY(1,1) CONSTRAINT PK_Categorias PRIMARY KEY,
    Nombre  NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categorias_Nombre UNIQUE
);

CREATE TABLE dbo.Libros (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_Libros PRIMARY KEY,
    Titulo      NVARCHAR(200) NOT NULL,
    AutorId     INT NOT NULL CONSTRAINT FK_Libros_Autores REFERENCES dbo.Autores(Id),
    CategoriaId INT NOT NULL CONSTRAINT FK_Libros_Categorias REFERENCES dbo.Categorias(Id)
);

CREATE TABLE dbo.Estudiantes (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_Estudiantes PRIMARY KEY,
    Matricula NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Estudiantes_Matricula UNIQUE,
    Nombre    NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Prestamos (
    Id              INT IDENTITY(1,1) CONSTRAINT PK_Prestamos PRIMARY KEY,
    LibroId         INT NOT NULL CONSTRAINT FK_Prestamos_Libros REFERENCES dbo.Libros(Id),
    EstudianteId    INT NOT NULL CONSTRAINT FK_Prestamos_Estudiantes REFERENCES dbo.Estudiantes(Id),
    FechaPrestamo   DATE NOT NULL,
    FechaLimite     DATE NOT NULL,
    FechaDevolucion DATE NULL,
    CONSTRAINT CK_Prestamos_Fechas CHECK (FechaLimite >= FechaPrestamo)
);
GO

-- Un libro solo puede tener un prestamo activo a la vez
CREATE UNIQUE INDEX UX_Prestamos_LibroActivo
    ON dbo.Prestamos(LibroId) WHERE FechaDevolucion IS NULL;
GO

-- Datos de ejemplo
INSERT INTO dbo.Autores (Nombre) VALUES (N'Juan Bosch'), (N'Gabriel García Márquez'), (N'Salomé Ureña');
INSERT INTO dbo.Categorias (Nombre) VALUES (N'Cuento'), (N'Novela'), (N'Poesía');
INSERT INTO dbo.Libros (Titulo, AutorId, CategoriaId) VALUES
    (N'La Mañosa', 1, 2), (N'Cien años de soledad', 2, 2), (N'Poesías completas', 3, 3);
INSERT INTO dbo.Estudiantes (Matricula, Nombre) VALUES (N'2026-0001', N'Ana Pérez'), (N'2026-0002', N'Luis Gómez');
GO
