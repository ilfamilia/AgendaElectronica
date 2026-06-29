# Agenda Electrónica

Aplicación de escritorio desarrollada en C# Windows Forms para gestionar contactos mediante operaciones CRUD: crear, buscar, modificar y eliminar registros.

## Tecnologías utilizadas

- C#
- Windows Forms (.NET Framework 4.8)
- SQL Server
- ADO.NET
- Git y GitHub

## Funcionalidades

- Registrar nuevos contactos.
- Buscar contactos.
- Modificar contactos existentes.
- Eliminar contactos.
- Mostrar contactos mediante tarjetas visuales.
- Validar campos obligatorios.
- Manejar errores básicos.
- Conexión a SQL Server mediante ADO.NET.

## Campos del contacto

- Nombre
- Apellido
- Fecha de nacimiento
- Dirección
- Género
- Estado civil
- Móvil
- Teléfono
- Correo electrónico

## Estructura del proyecto

```text
AgendaElectronica/
├── Forms/
│   └── frmAgenda.cs
├── Models/
│   └── Contacto.cs
├── Data/
│   ├── Conexion.cs
│   └── ContactoDAL.cs
├── Helpers/
│   └── Validaciones.cs
├── Database/
│   └── AgendaElectronicaDB.sql
├── README.md
├── .gitignore
└── Program.cs
```

## Arquitectura

El proyecto aplica separación de responsabilidades:

- Forms: contiene la interfaz gráfica y eventos.
- Models: contiene la clase Contacto.
- Data: contiene la conexión y las operaciones CRUD.
- Helpers: contiene validaciones auxiliares.
- Database: contiene el script SQL de creación de la base de datos.

## Cómo ejecutar el proyecto
1. Abrir SQL Server Management Studio.
2. Ejecutar el script:
```sql
Database/AgendaElectronicaDB.sql
```
3. Abrir la solución en Visual Studio.
4. Verificar la cadena de conexión en:
```txt
Data/Conexion.cs
```
5. Ejecutar el proyecto con F5.

## Capturas de pantalla

### Interfaz

<img src="AgendaElectronica/docs/screenshots/contacto-seleccionado.png" alt="Interfaz de usuario" width="500">

## Autor

Proyecto desarrollado como práctica académica de Programación II.