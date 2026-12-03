# Sistema de gestión de gimnasio

Aplicación de escritorio en C# (.NET Framework 4.7.2, Windows Forms) y SQL Server para administrar socios, cobros y actividades. Proyecto en equipo, en desarrollo.

## Capas

- `BE`: entidades
- `BLL`: lógica de negocio
- `DAL`: acceso a datos
- `Proyecto Gimnasio`: pantallas

## Configurar la conexión

1. En la carpeta `Proyecto Gimnasio`, copiá `connectionStrings.example.config` como `connectionStrings.config`.
2. Completá el servidor, el usuario y la contraseña de tu SQL Server.
3. Abrí `Proyecto Gimnasio.sln` en Visual Studio y compilá.

Git ignora `connectionStrings.config`, así que no se sube al repositorio.

`BaseDeDatos/ScriptSeguridadYReportes.sql` se ejecuta sobre una base `Gimnasio` ya creada. El script que crea esa base no está en este repositorio.
