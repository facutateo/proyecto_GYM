# Sistema de gestión de gimnasio

Aplicación de escritorio para administrar socios, cobros y actividades de un gimnasio. La hacemos en equipo y está en desarrollo.

Está hecha en C# (.NET Framework 4.7.2, Windows Forms) con SQL Server.

## Qué hace

- Alta, baja y modificación de socios
- Planes, suscripciones y facturas
- Actividades, horarios e inscripciones
- Login con permisos por rol
- Reportes de ganancias, altas e inscripciones por mes

## Capas

- `BE`: entidades
- `BLL`: lógica de negocio
- `DAL`: acceso a datos
- `Proyecto Gimnasio`: pantallas

## Cómo abrirlo

1. En la carpeta `Proyecto Gimnasio`, copiá `connectionStrings.example.config` como `connectionStrings.config`.
2. Completá el servidor, el usuario y la contraseña de tu SQL Server.
3. Abrí `Proyecto Gimnasio.sln` en Visual Studio y compilá.

El repositorio no incluye la base de datos, así que el proyecto compila pero necesita una base `Gimnasio` para funcionar.

## Equipo

- Facundo Tateossian
- Damian Bacque
- Tomas Romero
