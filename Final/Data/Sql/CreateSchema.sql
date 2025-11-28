-- Drop tables if exist (order: dependent first)
IF OBJECT_ID('dbo.Inscripciones', 'U') IS NOT NULL
    DROP TABLE dbo.Inscripciones;

IF OBJECT_ID('dbo.Materias', 'U') IS NOT NULL
    DROP TABLE dbo.Materias;

IF OBJECT_ID('dbo.Estudiantes', 'U') IS NOT NULL
    DROP TABLE dbo.Estudiantes;

-- Create Estudiantes
CREATE TABLE dbo.Estudiantes (
    IdEstudiante INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NombreCompleto NVARCHAR(120) NOT NULL,
    Matricula NVARCHAR(15) NOT NULL,
    Carrera NVARCHAR(80) NOT NULL,
    Correo NVARCHAR(100) NOT NULL
);

-- Unique index on Matricula
CREATE UNIQUE INDEX IX_Estudiantes_Matricula ON dbo.Estudiantes (Matricula);

-- Create Materias
CREATE TABLE dbo.Materias (
    IdMateria INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NombreMateria NVARCHAR(100) NOT NULL,
    Creditos INT NOT NULL,
    Semestre INT NOT NULL,
    ProfesorAsignado NVARCHAR(100) NULL
);

-- Create Inscripciones
CREATE TABLE dbo.Inscripciones (
    IdInscripcion INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdEstudiante INT NOT NULL,
    IdMateria INT NOT NULL,
    Periodo NVARCHAR(20) NOT NULL,
    FechaInscripcion DATE NOT NULL,
    Estado NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Inscripciones_Estudiantes FOREIGN KEY (IdEstudiante) REFERENCES dbo.Estudiantes(IdEstudiante) ON DELETE CASCADE,
    CONSTRAINT FK_Inscripciones_Materias FOREIGN KEY (IdMateria) REFERENCES dbo.Materias(IdMateria) ON DELETE CASCADE
);

-- Optional: sample data
INSERT INTO dbo.Estudiantes (NombreCompleto, Matricula, Carrera, Correo)
VALUES ('Alumno Ejemplo', 'MAT2023001', 'Ingeniería', 'alumno@example.edu');

INSERT INTO dbo.Materias (NombreMateria, Creditos, Semestre, ProfesorAsignado)
VALUES ('Matemáticas I', 5, 1, 'Dr. Profesor');

INSERT INTO dbo.Inscripciones (IdEstudiante, IdMateria, Periodo, FechaInscripcion, Estado)
VALUES (1, 1, '2025-2', GETDATE(), 'Activa');
