CREATE DATABASE AgendaElectronicaDB;
GO

USE AgendaElectronicaDB;
GO

CREATE TABLE Contactos
(
    IdContacto INT IDENTITY(1,1) PRIMARY KEY,

    Nombre NVARCHAR(100) NOT NULL,

    Apellido NVARCHAR(100) NOT NULL,

    FechaNacimiento DATE NOT NULL,

    Direccion NVARCHAR(250) NULL,

    Genero NVARCHAR(20) NOT NULL,

    EstadoCivil NVARCHAR(20) NOT NULL,

    Movil NVARCHAR(20) NULL,

    Telefono NVARCHAR(20) NULL,

    Correo NVARCHAR(150) NULL
);
GO

INSERT INTO Contactos
(
    Nombre,
    Apellido,
    FechaNacimiento,
    Direccion,
    Genero,
    EstadoCivil,
    Movil,
    Telefono,
    Correo
)
VALUES
(
    'Juan',
    'Pérez',
    '1995-03-15',
    'Santo Domingo',
    'Masculino',
    'Soltero',
    '809-555-0101',
    '809-555-1101',
    'juan.perez@correo.com'
),
(
    'María',
    'Gómez',
    '1992-08-21',
    'Santiago',
    'Femenino',
    'Casada',
    '809-555-0202',
    NULL,
    'maria.gomez@correo.com'
),
(
    'Carlos',
    'Rodríguez',
    '1988-11-05',
    'La Vega',
    'Masculino',
    'Divorciado',
    NULL,
    '809-555-3303',
    'carlos.rodriguez@correo.com'
),
(
    'Ana',
    'Martínez',
    '1998-02-14',
    'San Cristóbal',
    'Femenino',
    'Soltera',
    '809-555-0404',
    '809-555-4404',
    'ana.martinez@correo.com'
),
(
    'Luis',
    'Fernández',
    '1985-07-30',
    'Puerto Plata',
    'Masculino',
    'Casado',
    '829-555-0505',
    NULL,
    'luis.fernandez@correo.com'
),
(
    'Patricia',
    'Ramírez',
    '1990-10-12',
    'San Pedro de Macorís',
    'Femenino',
    'Viuda',
    NULL,
    '809-555-6606',
    'patricia.ramirez@correo.com'
),
(
    'José',
    'Morales',
    '1997-01-09',
    'Moca',
    'Masculino',
    'Soltero',
    '849-555-0707',
    '809-555-7707',
    'jose.morales@correo.com'
),
(
    'Laura',
    'Castillo',
    '1993-05-18',
    'Baní',
    'Femenino',
    'Divorciada',
    '829-555-0808',
    NULL,
    'laura.castillo@correo.com'
),
(
    'Miguel',
    'Santos',
    '1989-12-03',
    'Higüey',
    'Masculino',
    'Casado',
    '809-555-0909',
    '809-555-9909',
    'miguel.santos@correo.com'
),
(
    'Daniela',
    'Herrera',
    '1996-09-27',
    'La Romana',
    'Femenino',
    'Soltera',
    '849-555-1010',
    '809-555-2010',
    'daniela.herrera@correo.com'
);
GO