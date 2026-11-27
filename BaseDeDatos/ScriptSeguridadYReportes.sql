/* =====================================================================
   Sistema de Gestión de Gimnasio
   Script de actualización: seguridad (login + permisos Composite),
   procedimientos faltantes, correcciones y reportes analíticos.

   Ejecutar con un usuario db_owner (tomi / bacque) sobre la base
   [Gimnasio] creada con el script original. Se puede volver a ejecutar:
   las tablas se crean solo si no existen y los SP usan CREATE OR ALTER.

   Usuarios de prueba que crea este script:
     admin      / admin123       -> rol Administrador
     recepcion  / recepcion123   -> rol Usuario
   (Las contraseñas se guardan con hash SHA-256, cambiarlas en producción)
   ===================================================================== */
USE [Gimnasio]
GO

/* =====================================================================
   1. TABLAS DE SEGURIDAD
   Permiso          -> componente del Composite (patente o familia)
   Permiso_Permiso  -> qué permisos contiene cada familia
   Usuario          -> usuarios del sistema, con su rol (una familia)
   ===================================================================== */
IF OBJECT_ID('dbo.Permiso', 'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[Permiso](
		[idPermiso] [int] NOT NULL,
		[nombre] [nvarchar](50) NOT NULL,
		[esFamilia] [bit] NOT NULL,
	 CONSTRAINT [PK_Permiso] PRIMARY KEY CLUSTERED ([idPermiso] ASC),
	 CONSTRAINT [UQ_Permiso_Nombre] UNIQUE NONCLUSTERED ([nombre] ASC)
	)
END
GO

IF OBJECT_ID('dbo.Permiso_Permiso', 'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[Permiso_Permiso](
		[idPadre] [int] NOT NULL,
		[idHijo] [int] NOT NULL,
	 CONSTRAINT [PK_Permiso_Permiso] PRIMARY KEY CLUSTERED ([idPadre] ASC, [idHijo] ASC),
	 CONSTRAINT [FK_PermisoPermiso_Padre] FOREIGN KEY ([idPadre]) REFERENCES [dbo].[Permiso] ([idPermiso]),
	 CONSTRAINT [FK_PermisoPermiso_Hijo] FOREIGN KEY ([idHijo]) REFERENCES [dbo].[Permiso] ([idPermiso]),
	 CONSTRAINT [CK_PermisoPermiso_Distintos] CHECK ([idPadre] <> [idHijo])
	)
END
GO

IF OBJECT_ID('dbo.Usuario', 'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[Usuario](
		[idUsuario] [int] NOT NULL,
		[nombreUsuario] [nvarchar](50) NOT NULL,
		[clave] [nvarchar](64) NOT NULL,
		[idRol] [int] NOT NULL,
		[estado] [bit] NOT NULL,
	 CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED ([idUsuario] ASC),
	 CONSTRAINT [UQ_Usuario_NombreUsuario] UNIQUE NONCLUSTERED ([nombreUsuario] ASC),
	 CONSTRAINT [FK_Usuario_Permiso] FOREIGN KEY ([idRol]) REFERENCES [dbo].[Permiso] ([idPermiso])
	)
END
GO

/* =====================================================================
   2. DATOS INICIALES DE SEGURIDAD
   Patentes (hojas): una por módulo del sistema.
   Familias (compuestos): Usuario (recepción) y Administrador,
   que contiene a la familia Usuario más el resto de las patentes.
   ===================================================================== */
IF NOT EXISTS (SELECT 1 FROM [dbo].[Permiso])
BEGIN
	INSERT INTO [dbo].[Permiso] (idPermiso, nombre, esFamilia) VALUES
	(1,  N'GestionSocios',        0),
	(2,  N'GestionSuscripciones', 0),
	(3,  N'GestionFacturas',      0),
	(4,  N'GestionInscripciones', 0),
	(5,  N'GestionPlanes',        0),
	(6,  N'GestionServicios',     0),
	(7,  N'GestionBeneficios',    0),
	(8,  N'GestionActividades',   0),
	(9,  N'VerReportes',          0),
	(10, N'GestionUsuarios',      0),
	(11, N'Usuario',              1),
	(12, N'Administrador',        1)

	INSERT INTO [dbo].[Permiso_Permiso] (idPadre, idHijo) VALUES
	(11, 1), (11, 2), (11, 3), (11, 4),
	(12, 11), (12, 5), (12, 6), (12, 7), (12, 8), (12, 9), (12, 10)
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuario])
BEGIN
	INSERT INTO [dbo].[Usuario] (idUsuario, nombreUsuario, clave, idRol, estado) VALUES
	(1, N'admin',     CONVERT(nvarchar(64), HASHBYTES('SHA2_256', CAST('admin123' AS varchar(50))), 2),     12, 1),
	(2, N'recepcion', CONVERT(nvarchar(64), HASHBYTES('SHA2_256', CAST('recepcion123' AS varchar(50))), 2), 11, 1)
END
GO

/* =====================================================================
   3. PROCEDIMIENTOS DE USUARIOS
   ===================================================================== */
CREATE OR ALTER PROCEDURE [dbo].[Login]
	@nombreUsuario nvarchar(50),
	@clave nvarchar(64)
AS
BEGIN
	select idUsuario, nombreUsuario, clave, idRol, estado from Usuario
	where nombreUsuario = @nombreUsuario and clave = @clave and estado = 1
END
GO

CREATE OR ALTER PROCEDURE [dbo].[AltaUsuario]
	@nombreUsuario nvarchar(50),
	@clave nvarchar(64),
	@idRol int,
	@estado bit
AS
BEGIN
	declare @idUsuario int = (select ISNULL(max(idUsuario),0)+1 from Usuario)
	insert into Usuario (idUsuario, nombreUsuario, clave, idRol, estado) values (@idUsuario, @nombreUsuario, @clave, @idRol, @estado)
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ModificarUsuario]
	@idUsuario int,
	@nombreUsuario nvarchar(50),
	@idRol int,
	@estado bit
AS
BEGIN
	update Usuario set nombreUsuario = @nombreUsuario, idRol = @idRol, estado = @estado where idUsuario = @idUsuario
END
GO

CREATE OR ALTER PROCEDURE [dbo].[CambiarClaveUsuario]
	@idUsuario int,
	@clave nvarchar(64)
AS
BEGIN
	update Usuario set clave = @clave where idUsuario = @idUsuario
END
GO

-- Baja lógica, igual que en Socio
CREATE OR ALTER PROCEDURE [dbo].[BajaUsuario]
	@idUsuario int
AS
BEGIN
	update Usuario set estado = 0 where idUsuario = @idUsuario
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ExisteNombreUsuario]
	@nombreUsuario nvarchar(50)
AS
BEGIN
	IF EXISTS (SELECT 1 FROM [dbo].[Usuario] WHERE [nombreUsuario] = @nombreUsuario)
		SELECT CAST(1 AS BIT) AS [Existe];
	ELSE
		SELECT CAST(0 AS BIT) AS [Existe];
END
GO

/* =====================================================================
   4. PROCEDIMIENTOS DE PERMISOS (COMPOSITE)
   ===================================================================== */
CREATE OR ALTER PROCEDURE [dbo].[AltaPermiso]
	@nombre nvarchar(50),
	@esFamilia bit
AS
BEGIN
	declare @idPermiso int = (select ISNULL(max(idPermiso),0)+1 from Permiso)
	insert into Permiso (idPermiso, nombre, esFamilia) values (@idPermiso, @nombre, @esFamilia)
END
GO

CREATE OR ALTER PROCEDURE [dbo].[ModificarPermiso]
	@idPermiso int,
	@nombre nvarchar(50)
AS
BEGIN
	update Permiso set nombre = @nombre where idPermiso = @idPermiso
END
GO

-- Primero se desvincula de todas las familias y después se elimina
CREATE OR ALTER PROCEDURE [dbo].[BajaPermiso]
	@idPermiso int
AS
BEGIN
	delete from Permiso_Permiso where idPadre = @idPermiso or idHijo = @idPermiso
	delete from Permiso where idPermiso = @idPermiso
END
GO

CREATE OR ALTER PROCEDURE [dbo].[AsignarPermisoAFamilia]
	@idPadre int,
	@idHijo int
AS
BEGIN
	IF NOT EXISTS (SELECT 1 FROM [dbo].[Permiso_Permiso] WHERE [idPadre] = @idPadre AND [idHijo] = @idHijo)
	BEGIN
		INSERT INTO [dbo].[Permiso_Permiso] ([idPadre], [idHijo]) VALUES (@idPadre, @idHijo);
	END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[QuitarPermisoDeFamilia]
	@idPadre int,
	@idHijo int
AS
BEGIN
	DELETE FROM [dbo].[Permiso_Permiso] WHERE [idPadre] = @idPadre AND [idHijo] = @idHijo;
END
GO

/* =====================================================================
   5. PROCEDIMIENTOS FALTANTES QUE YA USA LA APLICACIÓN
   ===================================================================== */

-- Lo usa MP_Factura.ListarFacturasPorDni
CREATE OR ALTER PROCEDURE [dbo].[ListarFacturasPorSocio]
	@DNI nvarchar(50)
AS
BEGIN
	select f.idFactura, f.idSuscripcion, f.fechaPago, f.monto
	from Factura f
	inner join Suscripcion su on f.idSuscripcion = su.idSuscripcion
	inner join Socio so on su.idSocio = so.idSocio
	where so.DNI = @DNI
END
GO

-- Existía QuitarServicioPlan pero no el de asignar
CREATE OR ALTER PROCEDURE [dbo].[AsignarServicioAPlan]
	@idPlan int,
	@idServicio int
AS
BEGIN
	IF NOT EXISTS (SELECT 1 FROM [dbo].[Plan_Servicio] WHERE [idPlan] = @idPlan AND [idServicio] = @idServicio)
	BEGIN
		INSERT INTO [dbo].[Plan_Servicio] ([idPlan], [idServicio]) VALUES (@idPlan, @idServicio);
	END
END
GO

-- Cupo por sesión: cuántos socios hay inscriptos en un horario en una fecha
CREATE OR ALTER PROCEDURE [dbo].[ContarInscriptos]
	@idHorario int,
	@fecha date
AS
BEGIN
	select COUNT(*) AS cantidad from Inscripcion where idHorario = @idHorario and fecha = @fecha
END
GO

/* =====================================================================
   6. CORRECCIONES A PROCEDIMIENTOS EXISTENTES
   ===================================================================== */

-- DNI es nvarchar(50) en la tabla, el parámetro estaba como int
CREATE OR ALTER PROCEDURE [dbo].[BajaSocio]
	@DNI nvarchar(50)
AS
BEGIN
	update Socio set estado = 0 where DNI = @DNI
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BuscarSocio]
	@DNI nvarchar(50)
AS
BEGIN
	select idSocio,nombre,apellido,genero,edad,DNI,celular,mail,fechaAlta,estado from Socio where DNI = @DNI
END
GO

-- estado es bit en la tabla, el parámetro estaba como nvarchar(20)
CREATE OR ALTER PROCEDURE [dbo].[ModificarSuscripcion]
@idSuscripcion int,
@idSocio int,
@idPlan int,
@fechaInicio date,
@fechaVencimiento date,
@modalidadPago nvarchar(30),
@estado bit
AS
BEGIN
	update Suscripcion set idSocio = @idSocio, idPlan = @idPlan, fechaInicio = @fechaInicio, fechaVencimiento= @fechaVencimiento,modalidadPago = @modalidadPago, estado = @estado where idSuscripcion = @idSuscripcion
END
GO

-- Las bajas de tablas con intermedias primero borran las relaciones.
-- Si hay datos históricos (suscripciones, inscripciones) la FK lo impide
-- y la transacción de Accesos.Escribir hace rollback.
CREATE OR ALTER PROCEDURE [dbo].[BajaPlan]
@idPlan int
AS
BEGIN
	delete from Plan_Servicio where idPlan = @idPlan
	delete from Plan_Beneficio where idPlan = @idPlan
	delete from [Plan] where idPlan = @idPlan
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BajaServicio]
	@idServicio int
AS
BEGIN
	delete from Plan_Servicio where idServicio = @idServicio
	delete from Servicio where idServicio = @idServicio
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BajaBeneficio]
@idBeneficio int
AS
BEGIN
	delete from Plan_Beneficio where idBeneficio = @idBeneficio
	delete from Beneficio where idBeneficio = @idBeneficio
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BajaActividad]
@idActividad int
AS
BEGIN
	delete from Horario_Actividad where idActividad = @idActividad
	delete from Actividad where idActividad = @idActividad
END
GO

CREATE OR ALTER PROCEDURE [dbo].[BajaHorario]
	@idHorario int
AS
BEGIN
	delete from Horario_Actividad where idHorario = @idHorario
	delete from Horario where idHorario = @idHorario
END
GO

/* =====================================================================
   7. REPORTES ANALÍTICOS
   ===================================================================== */

-- Ganancia total del gimnasio
CREATE OR ALTER PROCEDURE [dbo].[ReporteGananciaTotal]
AS
BEGIN
	select ISNULL(SUM(monto),0) AS total from Factura
END
GO

-- Facturación agrupada por mes (para mayor y menor ganancia)
CREATE OR ALTER PROCEDURE [dbo].[ReporteGananciaPorMes]
AS
BEGIN
	select YEAR(fechaPago) AS anio, MONTH(fechaPago) AS mes, SUM(monto) AS valor
	from Factura
	group by YEAR(fechaPago), MONTH(fechaPago)
	order by anio, mes
END
GO

-- Porcentaje de suscripciones activas por plan
CREATE OR ALTER PROCEDURE [dbo].[ReportePlanMasUtilizado]
AS
BEGIN
	declare @total int = (select COUNT(*) from Suscripcion where estado = 1)
	select p.nombre AS descripcion,
		   COUNT(s.idSuscripcion) AS cantidad,
		   CAST(CASE WHEN @total = 0 THEN 0 ELSE COUNT(s.idSuscripcion) * 100.0 / @total END AS decimal(5,2)) AS porcentaje
	from [Plan] p
	left join Suscripcion s on s.idPlan = p.idPlan and s.estado = 1
	group by p.idPlan, p.nombre
	order by cantidad desc
END
GO

-- Porcentaje de inscripciones por actividad y horario
CREATE OR ALTER PROCEDURE [dbo].[ReporteClasesMasInscriptos]
AS
BEGIN
	declare @total int = (select COUNT(*) from Inscripcion)
	select a.nombre + ' - ' + h.diaSemana + ' ' + CONVERT(varchar(5), h.horaInicio, 108) AS descripcion,
		   COUNT(i.idInscripcion) AS cantidad,
		   CAST(CASE WHEN @total = 0 THEN 0 ELSE COUNT(i.idInscripcion) * 100.0 / @total END AS decimal(5,2)) AS porcentaje
	from Horario_Actividad ha
	inner join Actividad a on ha.idActividad = a.idActividad
	inner join Horario h on ha.idHorario = h.idHorario
	left join Inscripcion i on i.idActividad = ha.idActividad and i.idHorario = ha.idHorario
	group by a.nombre, h.diaSemana, h.horaInicio
	order by cantidad desc
END
GO

-- Afluencia medida por altas de suscripción
CREATE OR ALTER PROCEDURE [dbo].[ReporteAltasPorMes]
AS
BEGIN
	select YEAR(fechaInicio) AS anio, MONTH(fechaInicio) AS mes, CAST(COUNT(*) AS decimal(10,2)) AS valor
	from Suscripcion
	group by YEAR(fechaInicio), MONTH(fechaInicio)
	order by anio, mes
END
GO

-- Afluencia medida por inscripciones a clases
CREATE OR ALTER PROCEDURE [dbo].[ReporteInscripcionesPorMes]
AS
BEGIN
	select YEAR(fecha) AS anio, MONTH(fecha) AS mes, CAST(COUNT(*) AS decimal(10,2)) AS valor
	from Inscripcion
	group by YEAR(fecha), MONTH(fecha)
	order by anio, mes
END
GO

-- Suscripciones activas que vencen dentro de @dias días
CREATE OR ALTER PROCEDURE [dbo].[ReporteSuscripcionesPorVencer]
	@dias int
AS
BEGIN
	select su.idSuscripcion,
		   so.nombre + ' ' + so.apellido AS socio,
		   so.DNI, so.celular, so.mail,
		   p.nombre AS [plan],
		   su.fechaVencimiento,
		   DATEDIFF(DAY, CAST(GETDATE() AS date), su.fechaVencimiento) AS diasRestantes
	from Suscripcion su
	inner join Socio so on su.idSocio = so.idSocio
	inner join [Plan] p on su.idPlan = p.idPlan
	where su.estado = 1
	  and su.fechaVencimiento between CAST(GETDATE() AS date) and DATEADD(DAY, @dias, CAST(GETDATE() AS date))
	order by su.fechaVencimiento
END
GO

/* =====================================================================
   8. PERMISOS DEL USUARIO DE LA APLICACIÓN
   app_gimnasio solo tenía db_datareader y db_datawriter: necesita
   EXECUTE para poder correr los procedimientos almacenados.
   ===================================================================== */
GRANT EXECUTE ON SCHEMA::[dbo] TO [app_gimnasio]
GO
