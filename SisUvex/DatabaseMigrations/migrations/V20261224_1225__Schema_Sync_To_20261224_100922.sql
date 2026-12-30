-- =============================================================================
-- Sincronizacion de esquema: 20261224-122014 (base) -> 20261224-100922 (actualizada)
-- Generado automaticamente desde los exports de esquema.
--
-- Fuente de verdad: export 20261224-100922.
-- Todo lo que exista en la base destino y no exista en la fuente se elimina.
--
-- Incluye:
--   * Eliminacion de objetos/procedimientos/triggers/indices/columnas/tablas obsoletas
--   * Creacion de tablas nuevas
--   * Columnas nuevas/eliminadas/alteradas en tablas comunes
--   * PKs, FKs e indices faltantes
--   * Creacion/actualizacion de funciones, vistas, procedimientos y triggers
--
-- Idempotente: valida existencia antes de crear/eliminar.
-- Recomendacion: respaldar la base antes de ejecutar.
--
-- NOTAS:
--   * Antes de crear FK_AstFuelingStation_FuelType se cargan automaticamente en
--     dbo.Ast_FuelType los codigos faltantes usados por Ast_FuelingStation.
--   * Los objetos que dependen de AgroSmart_SanAndres (vistas, procedimientos y
--     triggers) usan automaticamente AgroSmart_SanAndresPruebas si la base
--     original no tiene los objetos requeridos. Si tampoco existen en Pruebas,
--     el script imprime un AVISO y continua.
--   * Las funciones AAAAfn_salary_tabPRUEBA, fn_SalarioMinimo, fn_salary_Festivo,
--     fn_salary_tab y fn_salary_tabPRUEBA siguen referenciando Nom_Deductions en
--     el export actualizado; se mantienen tal como vienen en la fuente.
-- =============================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
SET ANSI_PADDING ON;
GO
-- =============================================================================
-- 1. QUITAR OBJETOS ELIMINADOS EN LA VERSION ACTUALIZADA
-- =============================================================================
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_AddWorkGroupStatus];
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_Add_Nom_Deductions];
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_Delete_Nom_Deductions];
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_UpdateWorkGroupStatus];
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_Update_Nom_Deductions];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_FuelingRecord_Balance_Delete];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_FuelingRecord_Balance_Insert];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_FuelingRecord_Balance_Update];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_TankRefill_Balance_Delete];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_TankRefill_Balance_Insert];
GO
DROP TRIGGER IF EXISTS [dbo].[trg_TankRefill_Balance_Update];
GO

-- Indices eliminados en la version actualizada
GO
IF OBJECT_ID(N'dbo.Payroll_AttendancePeriod', N'U') IS NOT NULL
   AND EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payroll_AttendancePeriod_Season' AND object_id = OBJECT_ID(N'dbo.Payroll_AttendancePeriod'))
BEGIN
    DROP INDEX [IX_Payroll_AttendancePeriod_Season] ON [dbo].[Payroll_AttendancePeriod];
END
GO

-- Columnas eliminadas de tablas existentes
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_litersBalance') IS NOT NULL
BEGIN
    DECLARE @sql_Ast_FuelingStation_n_litersBalance nvarchar(max) = NULL;
    SELECT @sql_Ast_FuelingStation_n_litersBalance = N'ALTER TABLE [dbo].[Ast_FuelingStation] DROP CONSTRAINT ' + QUOTENAME(dc.name)
    FROM sys.default_constraints dc
    JOIN sys.columns col
      ON col.object_id = dc.parent_object_id
     AND col.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Ast_FuelingStation')
      AND col.name = N'n_litersBalance';
    IF @sql_Ast_FuelingStation_n_litersBalance IS NOT NULL
        EXEC(@sql_Ast_FuelingStation_n_litersBalance);
    ALTER TABLE [dbo].[Ast_FuelingStation] DROP COLUMN [n_litersBalance];
END
GO
IF OBJECT_ID(N'dbo.Payroll_AttendancePeriod', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Payroll_AttendancePeriod', N'id_season') IS NOT NULL
BEGIN
    DECLARE @sql_Payroll_AttendancePeriod_id_season nvarchar(max) = NULL;
    SELECT @sql_Payroll_AttendancePeriod_id_season = N'ALTER TABLE [dbo].[Payroll_AttendancePeriod] DROP CONSTRAINT ' + QUOTENAME(dc.name)
    FROM sys.default_constraints dc
    JOIN sys.columns col
      ON col.object_id = dc.parent_object_id
     AND col.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Payroll_AttendancePeriod')
      AND col.name = N'id_season';
    IF @sql_Payroll_AttendancePeriod_id_season IS NOT NULL
        EXEC(@sql_Payroll_AttendancePeriod_id_season);
    ALTER TABLE [dbo].[Payroll_AttendancePeriod] DROP COLUMN [id_season];
END
GO

-- Tablas eliminadas en la version actualizada
GO
DROP TABLE IF EXISTS [dbo].[Nom_Deductions];
GO

-- =============================================================================
-- 2. CREAR TABLAS NUEVAS
-- =============================================================================
GO
IF OBJECT_ID(N'dbo.AsistenteConversacion', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AsistenteConversacion] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [IdUsuario] int NOT NULL,
        [Titulo] nvarchar(MAX) NOT NULL,
        [Conservar] bit NOT NULL DEFAULT ((0)),
        [CreadaUtc] datetime2(0) NOT NULL DEFAULT (sysutcdatetime()),
        [ActualizadaUtc] datetime2(0) NOT NULL DEFAULT (sysutcdatetime()),
        [EliminadaUtc] datetime2(0) NULL,
        [ProcesandoUtc] datetime2(0) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.AsistenteMensaje', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AsistenteMensaje] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [IdConversacion] int NOT NULL,
        [Rol] varchar(12) NOT NULL,
        [Texto] nvarchar(MAX) NOT NULL,
        [GraficasJson] nvarchar(MAX) NULL,
        [Orden] int NOT NULL,
        [CreadaUtc] datetime2(0) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelType', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ast_FuelType] (
        [id_fuelType] char(1) NOT NULL,
        [v_nameFuelType] varchar(30) NOT NULL,
        [c_measure] char(1) NOT NULL,
        [userCreate] varchar(12) NOT NULL,
        [d_create] datetime NOT NULL,
        [userUpdate] varchar(12) NULL,
        [d_update] datetime NULL,
        [c_active] char(1) NOT NULL DEFAULT ('1')
    );
END
GO
IF OBJECT_ID(N'dbo.Ast_TankVolumeFactor', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ast_TankVolumeFactor] (
        [n_levelMin] numeric(10,2) NOT NULL,
        [n_levelMax] numeric(10,2) NOT NULL,
        [n_factor] numeric(10,4) NOT NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ast_VehicleRepair] (
        [id_vehiclerepair] bigint IDENTITY(1,1) NOT NULL,
        [nombre_vehiculo] nvarchar(200) NOT NULL,
        [motivo] nvarchar(1000) NOT NULL,
        [tiempo_estimado_primera_atencion] nvarchar(100) NOT NULL,
        [fecha_registro] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [id_taller] bigint NOT NULL,
        [mecanico] nvarchar(200) NULL,
        [id_usuario] int NOT NULL,
        [c_activo] bit NOT NULL DEFAULT ((1)),
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usumodi] nvarchar(100) NULL,
        [d_usumodi] datetime2(7) NULL,
        [id_vehicle] int NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetail', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ast_VehicleRepairDetail] (
        [id_vehiclerepairdetail] bigint IDENTITY(1,1) NOT NULL,
        [id_vehiclerepair] bigint NOT NULL,
        [texto] nvarchar(2000) NOT NULL,
        [fecha] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [id_usuario] int NOT NULL,
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ast_VehicleRepairDetailMedia] (
        [id_vehiclerepairdetailmedia] bigint IDENTITY(1,1) NOT NULL,
        [id_vehiclerepairdetail] bigint NOT NULL,
        [ruta_local] nvarchar(500) NOT NULL,
        [mime_type] nvarchar(100) NULL,
        [nombre_archivo] nvarchar(260) NULL,
        [d_creacion] datetime2(7) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Com_Apoyo', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_Apoyo] (
        [id_apoyo] bigint IDENTITY(1,1) NOT NULL,
        [nombre_apoyo] nvarchar(200) NOT NULL,
        [id_usuario_solicita] int NOT NULL,
        [d_solicitud] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [notificado] bit NOT NULL DEFAULT ((0)),
        [d_notificacion] datetime2(7) NULL,
        [c_activo] bit NOT NULL DEFAULT ((1)),
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usumodi] nvarchar(100) NULL,
        [d_usumodi] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_ApoyoPedido] (
        [id_apoyo_pedido] bigint IDENTITY(1,1) NOT NULL,
        [id_apoyo] bigint NOT NULL,
        [id_pedido] bigint NOT NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_DeviceToken', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_DeviceToken] (
        [id_device_token] bigint IDENTITY(1,1) NOT NULL,
        [id_usuario] int NOT NULL,
        [token] nvarchar(512) NOT NULL,
        [platform] varchar(20) NOT NULL DEFAULT ('android'),
        [app] varchar(40) NOT NULL DEFAULT ('contrato'),
        [c_activo] bit NOT NULL DEFAULT ((1)),
        [d_registro] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [d_ultimo_uso] datetime2(7) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_Pedido] (
        [id_pedido] bigint IDENTITY(1,1) NOT NULL,
        [id_solicitante] int NULL,
        [telefono_solicitante] varchar(20) NOT NULL,
        [nombre_solicitante] nvarchar(200) NULL,
        [codigo_empleado] varchar(40) NULL,
        [prioridad] varchar(20) NOT NULL DEFAULT ('NORMAL'),
        [estado] varchar(40) NOT NULL DEFAULT ('RECIBIDO'),
        [texto_original] nvarchar(MAX) NULL,
        [notas] nvarchar(MAX) NULL,
        [d_solicitud] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [id_usuario_b] int NULL,
        [d_confirmacion_b] datetime2(7) NULL,
        [d_entrega] datetime2(7) NULL,
        [id_autorizador_c] int NULL,
        [estado_autorizacion] varchar(20) NULL,
        [d_autorizacion] datetime2(7) NULL,
        [whatsapp_message_id] varchar(100) NULL,
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usumodi] nvarchar(100) NULL,
        [d_usumodi] datetime2(7) NULL,
        [tipo_destino] varchar(20) NULL,
        [id_warehouse] char(4) NULL,
        [id_employee_recibe] varchar(6) NULL,
        [destino_texto] nvarchar(200) NULL,
        [notas_anterior] nvarchar(MAX) NULL,
        [texto_original_anterior] nvarchar(MAX) NULL,
        [d_compra] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoAutorizacion', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_PedidoAutorizacion] (
        [id_autorizacion] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [id_usuario_b] int NOT NULL,
        [id_autorizador_c] int NOT NULL,
        [mensaje_solicitud] nvarchar(1000) NULL,
        [estado] varchar(20) NOT NULL DEFAULT ('PENDIENTE'),
        [respuesta] nvarchar(1000) NULL,
        [d_solicitud] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [d_respuesta] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_PedidoItem] (
        [id_pedido_item] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [cantidad] decimal(18,3) NOT NULL DEFAULT ((1)),
        [unidad] nvarchar(40) NULL,
        [descripcion] nvarchar(500) NOT NULL,
        [id_material_catalog] varchar(40) NULL,
        [orden] int NOT NULL DEFAULT ((0)),
        [cantidad_entregada] decimal(18,3) NOT NULL DEFAULT ((0)),
        [tipo_destino] varchar(20) NULL,
        [id_warehouse] char(4) NULL,
        [id_employee_recibe] varchar(6) NULL,
        [destino_texto] nvarchar(200) NULL,
        [cantidad_cancelada] decimal(18,3) NOT NULL DEFAULT ((0)),
        [prioridad] varchar(20) NOT NULL DEFAULT ('NORMAL'),
        [d_compra] datetime2(7) NULL,
        [cantidad_comprada] decimal(18,3) NOT NULL DEFAULT ((0)),
        [id_usuario_b] int NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_PedidoItemEntrega] (
        [id_pedido_item_entrega] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido_item] bigint NOT NULL,
        [id_pedido] bigint NOT NULL,
        [cantidad] decimal(18,3) NOT NULL,
        [tipo_destino] varchar(20) NOT NULL,
        [id_warehouse] char(4) NULL,
        [id_employee_recibe] varchar(6) NULL,
        [destino_texto] nvarchar(200) NULL,
        [d_entrega] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usucrea] nvarchar(100) NULL,
        [notas] nvarchar(500) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoMedia', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_PedidoMedia] (
        [id_pedido_media] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [id_pedido_item] bigint NULL,
        [ruta_local] nvarchar(500) NOT NULL,
        [mime_type] varchar(100) NULL,
        [whatsapp_media_id] varchar(100) NULL,
        [nombre_archivo] nvarchar(260) NULL,
        [d_creacion] datetime2(7) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Com_Taller', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Com_Taller] (
        [id_taller] bigint IDENTITY(1,1) NOT NULL,
        [nombre] nvarchar(200) NOT NULL,
        [rfc] nvarchar(20) NULL,
        [direccion] nvarchar(500) NULL,
        [c_activo] bit NOT NULL DEFAULT ((1)),
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usumodi] nvarchar(100) NULL,
        [d_usumodi] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_Deduccion', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_Deduccion] (
        [id_deduccion] char(2) NOT NULL,
        [v_descripcion_ded] varchar(50) NULL,
        [c_prioridad] char(2) NULL,
        [n_importefijo_ded] numeric(18,2) NULL,
        [c_codigo_cta] char(14) NULL,
        [c_activo_ded] char(1) NOT NULL,
        [userCreate] varchar(50) NULL,
        [d_create] datetime NULL,
        [userUpdate] varchar(50) NULL,
        [d_update] datetime NULL,
        [apply_Payroll] bit NOT NULL DEFAULT ((0))
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeContactToken', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_EmployeeContactToken] (
        [id] bigint IDENTITY(1,1) NOT NULL,
        [id_employee] varchar(6) NOT NULL,
        [v_channel] varchar(20) NOT NULL,
        [v_otpHash] varchar(64) NOT NULL,
        [d_expires] datetime NOT NULL,
        [d_used] datetime NULL,
        [n_attempts] int NOT NULL DEFAULT ((0)),
        [d_created] datetime NOT NULL DEFAULT (getdate()),
        [v_requestIp] varchar(45) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_TransferLocation', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_TransferLocation] (
        [c_codigo_ltr] char(2) NOT NULL,
        [v_descripcion_ltr] varchar(50) NOT NULL,
        [v_responsable_ltr] varchar(50) NULL,
        [n_cuota_ltr] numeric(18,2) NULL,
        [n_descuento_ltr] numeric(18,2) NULL,
        [c_codigo_usu] char(20) NOT NULL,
        [d_creacion_ltr] datetime NOT NULL,
        [c_usumod_ltr] char(20) NULL,
        [d_modifi_ltr] datetime NULL,
        [c_activo_ltr] char(1) NOT NULL,
        [d_fecha_alta_lugar] datetime NULL,
        [d_fecha_baja_lugar] datetime NULL,
        [n_bono_ltr] numeric(18,2) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_abonocontinuo', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_deduccion_abonocontinuo] (
        [id_abonocontinuo] char(10) NOT NULL,
        [id_deduccioncontinua] char(10) NOT NULL,
        [n_importeabonocontinuo] numeric(18,2) NOT NULL,
        [userCreate] char(20) NOT NULL,
        [dCreate] datetime NOT NULL DEFAULT (getdate()),
        [userUpdate] char(20) NULL,
        [dUpdate] datetime NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_abonoprestamo', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_deduccion_abonoprestamo] (
        [id_abonoprestamo] char(10) NOT NULL,
        [id_deduccionprestamo] char(10) NOT NULL,
        [n_importeabonoprestamo] numeric(18,2) NOT NULL,
        [c_esPrestamoCondonado] char(1) NOT NULL DEFAULT ('0'),
        [v_condonador] varchar(100) NULL,
        [userCreate] char(20) NOT NULL,
        [dCreate] datetime NOT NULL DEFAULT (getdate()),
        [userUpdate] char(20) NULL,
        [dUpdate] datetime NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_continua', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_deduccion_continua] (
        [id_deduccioncontinua] char(10) NOT NULL,
        [c_codigo_emp] char(6) NOT NULL,
        [id_deduccion] char(2) NOT NULL,
        [d_aplicacion] datetime NOT NULL,
        [n_importe] numeric(18,2) NOT NULL,
        [c_activo] char(1) NOT NULL DEFAULT ('1'),
        [c_aplica_semana] char(1) NOT NULL DEFAULT ('1'),
        [c_importeFijo] char(1) NOT NULL DEFAULT ('0'),
        [n_topeDeduccion] numeric(18,2) NULL,
        [n_importeTotalDeducido] numeric(18,2) NOT NULL DEFAULT ((0)),
        [v_detalleDeduccion] varchar(500) NULL,
        [userCreate] char(20) NOT NULL,
        [dCreate] datetime NOT NULL DEFAULT (getdate()),
        [userUpdate] char(20) NULL,
        [dUpdate] datetime NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_unica', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_deduccion_unica] (
        [id_deduccionunica] char(10) NOT NULL,
        [c_codigo_emp] char(6) NOT NULL,
        [id_deduccion] char(2) NOT NULL,
        [d_aplicacion] datetime NOT NULL,
        [n_importe] numeric(18,2) NOT NULL,
        [c_activo] char(1) NOT NULL DEFAULT ('1'),
        [v_detalleMotivo] varchar(500) NULL,
        [userCreate] char(20) NOT NULL,
        [dCreate] datetime NOT NULL DEFAULT (getdate()),
        [userUpdate] char(20) NULL,
        [dUpdate] datetime NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccionprestamo', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nom_deduccionprestamo] (
        [id_deduccionprestamo] char(10) NOT NULL,
        [c_codigo_emp] char(6) NOT NULL,
        [id_deduccion] char(2) NOT NULL,
        [d_aplicacion] datetime NOT NULL,
        [n_saldoinicial] numeric(18,2) NOT NULL,
        [n_saldoActual] numeric(18,2) NOT NULL,
        [n_importeperiodico] numeric(18,2) NOT NULL,
        [c_activo] char(1) NOT NULL DEFAULT ('1'),
        [n_condonado] numeric(18,2) NOT NULL DEFAULT ((0)),
        [v_autoriza] varchar(100) NULL,
        [v_motivo] varchar(500) NOT NULL,
        [userCreate] char(20) NOT NULL,
        [dCreate] datetime NOT NULL DEFAULT (getdate()),
        [userUpdate] char(20) NULL,
        [dUpdate] datetime NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Pack_MaterialCatalog_Stage', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Pack_MaterialCatalog_Stage] (
        [id_matCatalog] int NULL,
        [id_distributor] char(2) NULL,
        [v_nameMat] varchar(200) NULL,
        [id_color] char(1) NULL,
        [id_category] char(2) NULL,
        [i_quant] int NULL,
        [id_unit] char(2) NULL,
        [d_create] datetime NULL,
        [userCreate] varchar(12) NULL,
        [d_update] datetime NULL,
        [userUpdate] varchar(12) NULL,
        [id_matType] char(2) NULL,
        [c_active] char(1) NULL,
        [i_balance] int NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Payroll_SpecialPieceworkUniverse] (
        [id_specialPieceworkUniverse] int IDENTITY(1,1) NOT NULL,
        [d_date] date NOT NULL,
        [id_SeasonActivity] int NOT NULL,
        [id_lot] char(4) NULL,
        [id_workGroup] char(4) NULL,
        [n_quantity] decimal(12,2) NOT NULL,
        [c_status] char(1) NOT NULL DEFAULT ('A'),
        [userCreate] varchar(12) NOT NULL,
        [d_create] datetime NOT NULL,
        [userUpdate] varchar(12) NULL,
        [d_update] datetime NULL,
        [id_variety] char(2) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ped_Pedido] (
        [id_pedido] bigint IDENTITY(1,1) NOT NULL,
        [id_solicitante] int NULL,
        [telefono_solicitante] varchar(20) NOT NULL,
        [nombre_solicitante] nvarchar(200) NULL,
        [codigo_empleado] varchar(40) NULL,
        [prioridad] varchar(20) NOT NULL DEFAULT ('NORMAL'),
        [estado] varchar(40) NOT NULL DEFAULT ('RECIBIDO'),
        [texto_original] nvarchar(MAX) NULL,
        [notas] nvarchar(MAX) NULL,
        [d_solicitud] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [id_usuario_b] int NULL,
        [d_confirmacion_b] datetime2(7) NULL,
        [d_entrega] datetime2(7) NULL,
        [id_autorizador_c] int NULL,
        [estado_autorizacion] varchar(20) NULL,
        [d_autorizacion] datetime2(7) NULL,
        [whatsapp_message_id] varchar(100) NULL,
        [v_usucrea] nvarchar(100) NULL,
        [d_usucrea] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [v_usumodi] nvarchar(100) NULL,
        [d_usumodi] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoAutorizacion', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ped_PedidoAutorizacion] (
        [id_autorizacion] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [id_usuario_b] int NOT NULL,
        [id_autorizador_c] int NOT NULL,
        [mensaje_solicitud] nvarchar(1000) NULL,
        [estado] varchar(20) NOT NULL DEFAULT ('PENDIENTE'),
        [respuesta] nvarchar(1000) NULL,
        [d_solicitud] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
        [d_respuesta] datetime2(7) NULL
    );
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoItem', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ped_PedidoItem] (
        [id_pedido_item] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [cantidad] decimal(18,3) NOT NULL DEFAULT ((1)),
        [unidad] nvarchar(40) NULL,
        [descripcion] nvarchar(500) NOT NULL,
        [id_material_catalog] varchar(40) NULL,
        [orden] int NOT NULL DEFAULT ((0))
    );
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoMedia', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ped_PedidoMedia] (
        [id_pedido_media] bigint IDENTITY(1,1) NOT NULL,
        [id_pedido] bigint NOT NULL,
        [id_pedido_item] bigint NULL,
        [ruta_local] nvarchar(500) NOT NULL,
        [mime_type] varchar(100) NULL,
        [whatsapp_media_id] varchar(100) NULL,
        [nombre_archivo] nvarchar(260) NULL,
        [d_creacion] datetime2(7) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Sys_UserGridLayout', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Sys_UserGridLayout] (
        [id_user] varchar(20) NOT NULL,
        [v_gridKey] varchar(150) NOT NULL,
        [v_layoutJson] nvarchar(MAX) NOT NULL,
        [d_update] datetime2(0) NOT NULL DEFAULT (sysdatetime())
    );
END
GO
IF OBJECT_ID(N'dbo.Web_EncuestaNecesidades', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Web_EncuestaNecesidades] (
        [Curp] char(18) NOT NULL,
        [SexoConfirmado] nvarchar(20) NOT NULL,
        [EdadConfirmada] int NOT NULL,
        [EstadoNacimiento] nvarchar(64) NOT NULL,
        [EstadoCivil] nvarchar(40) NULL,
        [RespuestasJson] nvarchar(MAX) NOT NULL,
        [CreatedAtUtc] datetime2(0) NOT NULL DEFAULT (sysutcdatetime()),
        [UpdatedAtUtc] datetime2(0) NOT NULL DEFAULT (sysutcdatetime())
    );
END
GO

-- =============================================================================
-- 3. AGREGAR / ALTERAR COLUMNAS EN TABLAS EXISTENTES
-- =============================================================================
GO
IF OBJECT_ID(N'dbo.Ast_FuelingInvoiceRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingInvoiceRecord', N'c_active') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingInvoiceRecord] ADD [c_active] char(1) NOT NULL DEFAULT ('1');
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'c_active') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [c_active] char(1) NOT NULL DEFAULT ('1');
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'v_procurerCode') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [v_procurerCode] varchar(16) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'v_signatureFile') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [v_signatureFile] nvarchar(260) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'id_vehicleInt') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [id_vehicleInt] int NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'id_truck') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [id_truck] char(3) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingRecord', N'id_freightContainer') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] ADD [id_freightContainer] char(3) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'c_active') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [c_active] char(1) NOT NULL DEFAULT ('1');
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_lengthInches') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_lengthInches] numeric(10,3) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_radiusInches') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_radiusInches] numeric(10,3) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_thicknessInches') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_thicknessInches] numeric(10,4) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_dropCms') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_dropCms] numeric(10,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_minLevelCms') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_minLevelCms] numeric(10,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_maxLevelCms') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_maxLevelCms] numeric(10,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'n_levelLiters') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] ADD [n_levelLiters] numeric(12,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_TankRefill', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_TankRefill', N'c_active') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_TankRefill] ADD [c_active] char(1) NOT NULL DEFAULT ('1');
END
GO
IF OBJECT_ID(N'dbo.Ast_TankRefill', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_TankRefill', N'n_litersBefore') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_TankRefill] ADD [n_litersBefore] numeric(12,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_TankRefill', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_TankRefill', N'n_litersAfter') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_TankRefill] ADD [n_litersAfter] numeric(12,2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Ast_TankRefill', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_TankRefill', N'n_litersMeasured') IS NULL
BEGIN
    ALTER TABLE [dbo].[Ast_TankRefill] ADD [n_litersMeasured] AS ([n_litersAfter]-[n_litersBefore]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_vie') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_vie] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_sab') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_sab] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_dom') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_dom] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_lun') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_lun] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_mar') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_mar] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_mie') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_mie] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeAttendanceWeekly', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeAttendanceWeekly', N'hour_jue') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeAttendanceWeekly] ADD [hour_jue] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_EmployeeWorkGroupPairDaily', N'userUpdate') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeWorkGroupPairDaily] ADD [userUpdate] varchar(12) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'userCreate') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [userCreate] varchar(12) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'd_create') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [d_create] datetime NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'userUpdate') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [userUpdate] varchar(12) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_medicalUnit') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_medicalUnit] char(4) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_active') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_active] char(1) NOT NULL DEFAULT ('1');
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_status') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_status] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_observations') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_observations] varchar(250) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_comments') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_comments] varchar(250) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_emergencyContact') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_emergencyContact] varchar(50) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'n_zipCode') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [n_zipCode] numeric(5,0) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_maritalStatus') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_maritalStatus] char(1) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'id_transferLocation') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [id_transferLocation] char(2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_email') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_email] varchar(100) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_phoneNumber') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_phoneNumber] varchar(15) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_emailVerified') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_emailVerified] char(1) NOT NULL DEFAULT ('0');
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'c_phoneVerified') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [c_phoneVerified] char(1) NOT NULL DEFAULT ('0');
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_passwordHash') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_passwordHash] varchar(100) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'd_passwordUpdate') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [d_passwordUpdate] datetime NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_Employees', N'v_emergencyPhone') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_Employees] ADD [v_emergencyPhone] varchar(15) NULL;
END
GO
IF OBJECT_ID(N'dbo.Nom_WorkGroupStatus', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Nom_WorkGroupStatus', N'c_notas') IS NULL
BEGIN
    ALTER TABLE [dbo].[Nom_WorkGroupStatus] ADD [c_notas] nvarchar(MAX) NULL;
END
GO
IF OBJECT_ID(N'dbo.Pack_Season', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Pack_Season', N'id_agriculturalCycle') IS NULL
BEGIN
    ALTER TABLE [dbo].[Pack_Season] ADD [id_agriculturalCycle] char(2) NULL;
END
GO
IF OBJECT_ID(N'dbo.Payroll_SeasonActivities', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Payroll_SeasonActivities', N'c_specialPiecework') IS NULL
BEGIN
    ALTER TABLE [dbo].[Payroll_SeasonActivities] ADD [c_specialPiecework] char(1) NOT NULL DEFAULT ('0');
END
GO

-- Columnas alteradas (tipo/longitud) en tablas existentes
GO
IF OBJECT_ID(N'dbo.Payroll_PerformanceRecord', N'U') IS NOT NULL
   AND EXISTS (
        SELECT 1 FROM sys.columns col
        JOIN sys.types ty ON ty.user_type_id = col.user_type_id
        WHERE col.object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord')
          AND col.name = N'c_subdivision'
          AND (ty.name <> N'varchar' OR col.max_length <> 40)
   )
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PerfRecord_Analyze_Local' AND object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord'))
        DROP INDEX [IX_PerfRecord_Analyze_Local] ON [dbo].[Payroll_PerformanceRecord];
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PerfRecord_Subdivision' AND object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord'))
        DROP INDEX [IX_PerfRecord_Subdivision] ON [dbo].[Payroll_PerformanceRecord];
    ALTER TABLE [dbo].[Payroll_PerformanceRecord] ALTER COLUMN [c_subdivision] varchar(40) NULL;
END
GO

-- =============================================================================
-- 4. LLAVES PRIMARIAS FALTANTES
-- =============================================================================
GO
IF OBJECT_ID(N'dbo.AsistenteConversacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_AsistenteConversacion'
          AND parent_object_id = OBJECT_ID(N'dbo.AsistenteConversacion')
        )
BEGIN
    ALTER TABLE [dbo].[AsistenteConversacion] ADD CONSTRAINT [PK_AsistenteConversacion] PRIMARY KEY CLUSTERED ([Id]);
END
GO
IF OBJECT_ID(N'dbo.AsistenteMensaje', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_AsistenteMensaje'
          AND parent_object_id = OBJECT_ID(N'dbo.AsistenteMensaje')
        )
BEGIN
    ALTER TABLE [dbo].[AsistenteMensaje] ADD CONSTRAINT [PK_AsistenteMensaje] PRIMARY KEY CLUSTERED ([Id]);
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelType', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ast_FuelType'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_FuelType')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_FuelType] ADD CONSTRAINT [PK_Ast_FuelType] PRIMARY KEY CLUSTERED ([id_fuelType]);
END
GO
IF OBJECT_ID(N'dbo.Ast_TankVolumeFactor', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_AstTankVolumeFactor'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_TankVolumeFactor')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_TankVolumeFactor] ADD CONSTRAINT [PK_AstTankVolumeFactor] PRIMARY KEY CLUSTERED ([n_levelMin]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ast_VehicleRepair'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepair] ADD CONSTRAINT [PK_Ast_VehicleRepair] PRIMARY KEY CLUSTERED ([id_vehiclerepair]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetail', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ast_VehicleRepairDetail'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetail')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepairDetail] ADD CONSTRAINT [PK_Ast_VehicleRepairDetail] PRIMARY KEY CLUSTERED ([id_vehiclerepairdetail]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ast_VehicleRepairDetailMedia'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepairDetailMedia] ADD CONSTRAINT [PK_Ast_VehicleRepairDetailMedia] PRIMARY KEY CLUSTERED ([id_vehiclerepairdetailmedia]);
END
GO
IF OBJECT_ID(N'dbo.Com_Apoyo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_Apoyo'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_Apoyo')
        )
BEGIN
    ALTER TABLE [dbo].[Com_Apoyo] ADD CONSTRAINT [PK_Com_Apoyo] PRIMARY KEY CLUSTERED ([id_apoyo]);
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_ApoyoPedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_ApoyoPedido')
        )
BEGIN
    ALTER TABLE [dbo].[Com_ApoyoPedido] ADD CONSTRAINT [PK_Com_ApoyoPedido] PRIMARY KEY CLUSTERED ([id_apoyo_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_DeviceToken', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_DeviceToken'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_DeviceToken')
        )
BEGIN
    ALTER TABLE [dbo].[Com_DeviceToken] ADD CONSTRAINT [PK_Com_DeviceToken] PRIMARY KEY CLUSTERED ([id_device_token]);
END
GO
IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_Pedido')
        )
BEGIN
    ALTER TABLE [dbo].[Com_Pedido] ADD CONSTRAINT [PK_Com_Pedido] PRIMARY KEY CLUSTERED ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoAutorizacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_PedidoAutorizacion'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoAutorizacion')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoAutorizacion] ADD CONSTRAINT [PK_Com_PedidoAutorizacion] PRIMARY KEY CLUSTERED ([id_autorizacion]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_PedidoItem'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItem] ADD CONSTRAINT [PK_Com_PedidoItem] PRIMARY KEY CLUSTERED ([id_pedido_item]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_PedidoItemEntrega'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItemEntrega] ADD CONSTRAINT [PK_Com_PedidoItemEntrega] PRIMARY KEY CLUSTERED ([id_pedido_item_entrega]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_PedidoMedia'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoMedia] ADD CONSTRAINT [PK_Com_PedidoMedia] PRIMARY KEY CLUSTERED ([id_pedido_media]);
END
GO
IF OBJECT_ID(N'dbo.Com_Taller', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Com_Taller'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_Taller')
        )
BEGIN
    ALTER TABLE [dbo].[Com_Taller] ADD CONSTRAINT [PK_Com_Taller] PRIMARY KEY CLUSTERED ([id_taller]);
END
GO
IF OBJECT_ID(N'dbo.Nom_Deduccion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_Deduccion'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_Deduccion')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_Deduccion] ADD CONSTRAINT [PK_Nom_Deduccion] PRIMARY KEY CLUSTERED ([id_deduccion]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeContactToken', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_EmployeeContactToken'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_EmployeeContactToken')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_EmployeeContactToken] ADD CONSTRAINT [PK_Nom_EmployeeContactToken] PRIMARY KEY CLUSTERED ([id]);
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_abonocontinuo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_deduccion_abonocontinuo'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_deduccion_abonocontinuo')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_deduccion_abonocontinuo] ADD CONSTRAINT [PK_Nom_deduccion_abonocontinuo] PRIMARY KEY CLUSTERED ([id_abonocontinuo]);
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_abonoprestamo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_deduccion_abonoprestamo'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_deduccion_abonoprestamo')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_deduccion_abonoprestamo] ADD CONSTRAINT [PK_Nom_deduccion_abonoprestamo] PRIMARY KEY CLUSTERED ([id_abonoprestamo]);
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_continua', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_deduccion_continua'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_deduccion_continua')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_deduccion_continua] ADD CONSTRAINT [PK_Nom_deduccion_continua] PRIMARY KEY CLUSTERED ([id_deduccioncontinua]);
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccion_unica', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_deduccion_unica'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_deduccion_unica')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_deduccion_unica] ADD CONSTRAINT [PK_Nom_deduccion_unica] PRIMARY KEY CLUSTERED ([id_deduccionunica]);
END
GO
IF OBJECT_ID(N'dbo.Nom_deduccionprestamo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Nom_deduccionprestamo'
          AND parent_object_id = OBJECT_ID(N'dbo.Nom_deduccionprestamo')
        )
BEGIN
    ALTER TABLE [dbo].[Nom_deduccionprestamo] ADD CONSTRAINT [PK_Nom_deduccionprestamo] PRIMARY KEY CLUSTERED ([id_deduccionprestamo]);
END
GO
IF OBJECT_ID(N'dbo.Pack_LabelLegend', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Pack_LabelLegend'
          AND parent_object_id = OBJECT_ID(N'dbo.Pack_LabelLegend')
        )
BEGIN
    ALTER TABLE [dbo].[Pack_LabelLegend] ADD CONSTRAINT [PK_Pack_LabelLegend] PRIMARY KEY CLUSTERED ([id_labelLegend]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Payroll_SpecialPieceworkUniverse'
          AND parent_object_id = OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse')
        )
BEGIN
    ALTER TABLE [dbo].[Payroll_SpecialPieceworkUniverse] ADD CONSTRAINT [PK_Payroll_SpecialPieceworkUniverse] PRIMARY KEY CLUSTERED ([id_specialPieceworkUniverse]);
END
GO
IF OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ped_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_Pedido')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_Pedido] ADD CONSTRAINT [PK_Ped_Pedido] PRIMARY KEY CLUSTERED ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoAutorizacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ped_PedidoAutorizacion'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoAutorizacion')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoAutorizacion] ADD CONSTRAINT [PK_Ped_PedidoAutorizacion] PRIMARY KEY CLUSTERED ([id_autorizacion]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoItem', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ped_PedidoItem'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoItem] ADD CONSTRAINT [PK_Ped_PedidoItem] PRIMARY KEY CLUSTERED ([id_pedido_item]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Ped_PedidoMedia'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoMedia] ADD CONSTRAINT [PK_Ped_PedidoMedia] PRIMARY KEY CLUSTERED ([id_pedido_media]);
END
GO
IF OBJECT_ID(N'dbo.Sys_UserGridLayout', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Sys_UserGridLayout'
          AND parent_object_id = OBJECT_ID(N'dbo.Sys_UserGridLayout')
        )
BEGIN
    ALTER TABLE [dbo].[Sys_UserGridLayout] ADD CONSTRAINT [PK_Sys_UserGridLayout] PRIMARY KEY CLUSTERED ([id_user], [v_gridKey]);
END
GO
IF OBJECT_ID(N'dbo.Web_EncuestaNecesidades', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = N'PK_Web_EncuestaNecesidades'
          AND parent_object_id = OBJECT_ID(N'dbo.Web_EncuestaNecesidades')
        )
BEGIN
    ALTER TABLE [dbo].[Web_EncuestaNecesidades] ADD CONSTRAINT [PK_Web_EncuestaNecesidades] PRIMARY KEY CLUSTERED ([Curp]);
END
GO

-- =============================================================================
-- 5. LLAVES FORANEAS FALTANTES
-- =============================================================================

-- Asegurar catalogo Ast_FuelType con los codigos ya usados por Ast_FuelingStation
IF OBJECT_ID(N'dbo.Ast_FuelType', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Ast_FuelingStation', N'c_FuelType') IS NOT NULL
BEGIN
    INSERT INTO [dbo].[Ast_FuelType]
        ([id_fuelType], [v_nameFuelType], [c_measure], [userCreate], [d_create], [c_active])
    SELECT DISTINCT
        RTRIM(s.[c_FuelType]),
        CASE RTRIM(s.[c_FuelType])
            WHEN 'D' THEN 'Diesel'
            WHEN 'G' THEN 'Gasolina'
            ELSE RTRIM(s.[c_FuelType])
        END,
        'L',
        'migration',
        GETDATE(),
        '1'
    FROM [dbo].[Ast_FuelingStation] s
    WHERE s.[c_FuelType] IS NOT NULL
      AND RTRIM(s.[c_FuelType]) <> ''
      AND NOT EXISTS (
            SELECT 1 FROM [dbo].[Ast_FuelType] f
            WHERE f.[id_fuelType] = RTRIM(s.[c_FuelType])
      );
END
GO
IF OBJECT_ID(N'dbo.AsistenteMensaje', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.AsistenteConversacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_AsistenteMensaje_Conversacion'
          AND parent_object_id = OBJECT_ID(N'dbo.AsistenteMensaje')
        )
BEGIN
    ALTER TABLE [dbo].[AsistenteMensaje] WITH CHECK ADD CONSTRAINT [FK_AsistenteMensaje_Conversacion]
        FOREIGN KEY ([IdConversacion]) REFERENCES [dbo].[AsistenteConversacion] ([Id]);
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_FreightContainer', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_AstFuelingRecord_FreightContainer'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_FuelingRecord')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] WITH CHECK ADD CONSTRAINT [FK_AstFuelingRecord_FreightContainer]
        FOREIGN KEY ([id_freightContainer]) REFERENCES [dbo].[Pack_FreightContainer] ([id_freightContainer]);
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_Truck', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_AstFuelingRecord_Truck'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_FuelingRecord')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] WITH CHECK ADD CONSTRAINT [FK_AstFuelingRecord_Truck]
        FOREIGN KEY ([id_truck]) REFERENCES [dbo].[Pack_Truck] ([id_truck]);
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingRecord', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_Vehicle', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_AstFuelingRecord_Vehicle'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_FuelingRecord')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingRecord] WITH CHECK ADD CONSTRAINT [FK_AstFuelingRecord_Vehicle]
        FOREIGN KEY ([id_vehicleInt]) REFERENCES [dbo].[Ast_Vehicle] ([id_vehicle]);
END
GO
IF OBJECT_ID(N'dbo.Ast_FuelingStation', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_FuelType', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_AstFuelingStation_FuelType'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_FuelingStation')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_FuelingStation] WITH CHECK ADD CONSTRAINT [FK_AstFuelingStation_FuelType]
        FOREIGN KEY ([c_FuelType]) REFERENCES [dbo].[Ast_FuelType] ([id_fuelType]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_Vehicle', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ast_VehicleRepair_Ast_Vehicle'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepair] WITH CHECK ADD CONSTRAINT [FK_Ast_VehicleRepair_Ast_Vehicle]
        FOREIGN KEY ([id_vehicle]) REFERENCES [dbo].[Ast_Vehicle] ([id_vehicle]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Taller', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ast_VehicleRepair_Taller'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepair] WITH CHECK ADD CONSTRAINT [FK_Ast_VehicleRepair_Taller]
        FOREIGN KEY ([id_taller]) REFERENCES [dbo].[Com_Taller] ([id_taller]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetail', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ast_VehicleRepairDetail_Repair'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetail')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepairDetail] WITH CHECK ADD CONSTRAINT [FK_Ast_VehicleRepairDetail_Repair]
        FOREIGN KEY ([id_vehiclerepair]) REFERENCES [dbo].[Ast_VehicleRepair] ([id_vehiclerepair]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ast_VehicleRepairDetail', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ast_VehicleRepairDetailMedia_Detail'
          AND parent_object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Ast_VehicleRepairDetailMedia] WITH CHECK ADD CONSTRAINT [FK_Ast_VehicleRepairDetailMedia_Detail]
        FOREIGN KEY ([id_vehiclerepairdetail]) REFERENCES [dbo].[Ast_VehicleRepairDetail] ([id_vehiclerepairdetail]);
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Apoyo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_ApoyoPedido_Apoyo'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_ApoyoPedido')
        )
BEGIN
    ALTER TABLE [dbo].[Com_ApoyoPedido] WITH CHECK ADD CONSTRAINT [FK_Com_ApoyoPedido_Apoyo]
        FOREIGN KEY ([id_apoyo]) REFERENCES [dbo].[Com_Apoyo] ([id_apoyo]);
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_ApoyoPedido_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_ApoyoPedido')
        )
BEGIN
    ALTER TABLE [dbo].[Com_ApoyoPedido] WITH CHECK ADD CONSTRAINT [FK_Com_ApoyoPedido_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Com_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoAutorizacion', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoAutorizacion_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoAutorizacion')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoAutorizacion] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoAutorizacion_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Com_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItem_Nom_Employees_Recibe'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItem] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItem_Nom_Employees_Recibe]
        FOREIGN KEY ([id_employee_recibe]) REFERENCES [dbo].[Nom_Employees] ([id_employee]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_Warehouses', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItem_Pack_Warehouses'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItem] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItem_Pack_Warehouses]
        FOREIGN KEY ([id_warehouse]) REFERENCES [dbo].[Pack_Warehouses] ([id_warehouses]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItem_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItem] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItem_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Com_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItemEntrega_Item'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItemEntrega] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItemEntrega_Item]
        FOREIGN KEY ([id_pedido_item]) REFERENCES [dbo].[Com_PedidoItem] ([id_pedido_item]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItemEntrega_Nom_Employees_Recibe'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItemEntrega] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItemEntrega_Nom_Employees_Recibe]
        FOREIGN KEY ([id_employee_recibe]) REFERENCES [dbo].[Nom_Employees] ([id_employee]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_Warehouses', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItemEntrega_Pack_Warehouses'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItemEntrega] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItemEntrega_Pack_Warehouses]
        FOREIGN KEY ([id_warehouse]) REFERENCES [dbo].[Pack_Warehouses] ([id_warehouses]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoItemEntrega_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoItemEntrega] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoItemEntrega_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Com_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoMedia', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Com_PedidoMedia_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Com_PedidoMedia] WITH CHECK ADD CONSTRAINT [FK_Com_PedidoMedia_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Com_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_Lot', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Payroll_SpecialPieceworkUniverse_Pack_Lot'
          AND parent_object_id = OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse')
        )
BEGIN
    ALTER TABLE [dbo].[Payroll_SpecialPieceworkUniverse] WITH CHECK ADD CONSTRAINT [FK_Payroll_SpecialPieceworkUniverse_Pack_Lot]
        FOREIGN KEY ([id_lot], [id_variety]) REFERENCES [dbo].[Pack_Lot] ([id_lot], [id_variety]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Payroll_SeasonActivities', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Payroll_SpecialPieceworkUniverse_SeasonActivity'
          AND parent_object_id = OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse')
        )
BEGIN
    ALTER TABLE [dbo].[Payroll_SpecialPieceworkUniverse] WITH CHECK ADD CONSTRAINT [FK_Payroll_SpecialPieceworkUniverse_SeasonActivity]
        FOREIGN KEY ([id_SeasonActivity]) REFERENCES [dbo].[Payroll_SeasonActivities] ([id_SeasonActivity]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Pack_WorkGroup', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Payroll_SpecialPieceworkUniverse_WorkGroup'
          AND parent_object_id = OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse')
        )
BEGIN
    ALTER TABLE [dbo].[Payroll_SpecialPieceworkUniverse] WITH CHECK ADD CONSTRAINT [FK_Payroll_SpecialPieceworkUniverse_WorkGroup]
        FOREIGN KEY ([id_workGroup]) REFERENCES [dbo].[Pack_WorkGroup] ([id_workGroup]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoAutorizacion', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ped_PedidoAutorizacion_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoAutorizacion')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoAutorizacion] WITH CHECK ADD CONSTRAINT [FK_Ped_PedidoAutorizacion_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Ped_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoItem', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ped_PedidoItem_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoItem')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoItem] WITH CHECK ADD CONSTRAINT [FK_Ped_PedidoItem_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Ped_Pedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoMedia', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys
        WHERE name = N'FK_Ped_PedidoMedia_Pedido'
          AND parent_object_id = OBJECT_ID(N'dbo.Ped_PedidoMedia')
        )
BEGIN
    ALTER TABLE [dbo].[Ped_PedidoMedia] WITH CHECK ADD CONSTRAINT [FK_Ped_PedidoMedia_Pedido]
        FOREIGN KEY ([id_pedido]) REFERENCES [dbo].[Ped_Pedido] ([id_pedido]);
END
GO

-- =============================================================================
-- 6. INDICES FALTANTES / RECREADOS
-- =============================================================================
GO
IF OBJECT_ID(N'dbo.AsistenteConversacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_AsistenteConversacion_Usuario_Fecha'
          AND object_id = OBJECT_ID(N'dbo.AsistenteConversacion')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AsistenteConversacion_Usuario_Fecha] ON [dbo].[AsistenteConversacion] ([IdUsuario], [ActualizadaUtc]);
END
GO
IF OBJECT_ID(N'dbo.AsistenteMensaje', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_AsistenteMensaje_Conversacion'
          AND object_id = OBJECT_ID(N'dbo.AsistenteMensaje')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AsistenteMensaje_Conversacion] ON [dbo].[AsistenteMensaje] ([IdConversacion], [Orden]);
END
GO
IF OBJECT_ID(N'dbo.Ast_Vehicle', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_AstVehicle_EcoNumber'
          AND object_id = OBJECT_ID(N'dbo.Ast_Vehicle')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_AstVehicle_EcoNumber] ON [dbo].[Ast_Vehicle] ([id_vehicleType], [v_ecoNumber]);
END
GO
IF OBJECT_ID(N'dbo.Ast_Vehicle', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_AstVehicle_Type_Eco'
          AND object_id = OBJECT_ID(N'dbo.Ast_Vehicle')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_AstVehicle_Type_Eco] ON [dbo].[Ast_Vehicle] ([id_vehicleType], [v_ecoNumber]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepair_fecha'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepair_fecha] ON [dbo].[Ast_VehicleRepair] ([fecha_registro]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepair_id_vehicle'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepair_id_vehicle] ON [dbo].[Ast_VehicleRepair] ([id_vehicle]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepair_taller'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepair_taller] ON [dbo].[Ast_VehicleRepair] ([id_taller], [fecha_registro]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepair_vehiculo'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepair_vehiculo] ON [dbo].[Ast_VehicleRepair] ([nombre_vehiculo]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetail', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepairDetail_repair'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetail')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepairDetail_repair] ON [dbo].[Ast_VehicleRepairDetail] ([id_vehiclerepair], [fecha]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ast_VehicleRepairDetailMedia_detail'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleRepairDetailMedia')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ast_VehicleRepairDetailMedia_detail] ON [dbo].[Ast_VehicleRepairDetailMedia] ([id_vehiclerepairdetail]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleType', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_AstVehicleType_Name'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleType')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_AstVehicleType_Name] ON [dbo].[Ast_VehicleType] ([v_nameVehicleType]);
END
GO
IF OBJECT_ID(N'dbo.Ast_VehicleType', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_AstVehicleType_Prefix'
          AND object_id = OBJECT_ID(N'dbo.Ast_VehicleType')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_AstVehicleType_Prefix] ON [dbo].[Ast_VehicleType] ([v_prefix]);
END
GO
IF OBJECT_ID(N'dbo.Com_Apoyo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Apoyo_dsol'
          AND object_id = OBJECT_ID(N'dbo.Com_Apoyo')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Apoyo_dsol] ON [dbo].[Com_Apoyo] ([d_solicitud]);
END
GO
IF OBJECT_ID(N'dbo.Com_Apoyo', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Apoyo_nombre'
          AND object_id = OBJECT_ID(N'dbo.Com_Apoyo')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Apoyo_nombre] ON [dbo].[Com_Apoyo] ([nombre_apoyo]);
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_ApoyoPedido_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_ApoyoPedido')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_ApoyoPedido_pedido] ON [dbo].[Com_ApoyoPedido] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_ApoyoPedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UX_Com_ApoyoPedido_apoyo_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_ApoyoPedido')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_Com_ApoyoPedido_apoyo_pedido] ON [dbo].[Com_ApoyoPedido] ([id_apoyo], [id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_DeviceToken', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_DeviceToken_usuarios_activos'
          AND object_id = OBJECT_ID(N'dbo.Com_DeviceToken')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_DeviceToken_usuarios_activos] ON [dbo].[Com_DeviceToken] ([id_usuario], [c_activo]);
END
GO
IF OBJECT_ID(N'dbo.Com_DeviceToken', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UX_Com_DeviceToken_usuario_token'
          AND object_id = OBJECT_ID(N'dbo.Com_DeviceToken')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_Com_DeviceToken_usuario_token] ON [dbo].[Com_DeviceToken] ([id_usuario], [token]);
END
GO
IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Pedido_estado_dsol'
          AND object_id = OBJECT_ID(N'dbo.Com_Pedido')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Pedido_estado_dsol] ON [dbo].[Com_Pedido] ([estado], [d_solicitud]);
END
GO
IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Pedido_telefono'
          AND object_id = OBJECT_ID(N'dbo.Com_Pedido')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Pedido_telefono] ON [dbo].[Com_Pedido] ([telefono_solicitante], [estado]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoAutorizacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_PedidoAutorizacion_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_PedidoAutorizacion')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_PedidoAutorizacion_pedido] ON [dbo].[Com_PedidoAutorizacion] ([id_pedido], [estado]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_PedidoItem_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_PedidoItem_pedido] ON [dbo].[Com_PedidoItem] ([id_pedido], [orden]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_PedidoItemEntrega_item'
          AND object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_PedidoItemEntrega_item] ON [dbo].[Com_PedidoItemEntrega] ([id_pedido_item], [d_entrega]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_PedidoItemEntrega_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_PedidoItemEntrega')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_PedidoItemEntrega_pedido] ON [dbo].[Com_PedidoItemEntrega] ([id_pedido], [d_entrega]);
END
GO
IF OBJECT_ID(N'dbo.Com_PedidoMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_PedidoMedia_pedido'
          AND object_id = OBJECT_ID(N'dbo.Com_PedidoMedia')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_PedidoMedia_pedido] ON [dbo].[Com_PedidoMedia] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Com_Taller', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Taller_activo'
          AND object_id = OBJECT_ID(N'dbo.Com_Taller')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Taller_activo] ON [dbo].[Com_Taller] ([c_activo], [nombre]);
END
GO
IF OBJECT_ID(N'dbo.Com_Taller', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Com_Taller_nombre'
          AND object_id = OBJECT_ID(N'dbo.Com_Taller')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Com_Taller_nombre] ON [dbo].[Com_Taller] ([nombre]);
END
GO
IF OBJECT_ID(N'dbo.Grow_PlantsRowLotChangeRequest', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChangeRequest_LotVariety'
          AND object_id = OBJECT_ID(N'dbo.Grow_PlantsRowLotChangeRequest')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ChangeRequest_LotVariety] ON [dbo].[Grow_PlantsRowLotChangeRequest] ([id_lot], [id_variety]);
END
GO
IF OBJECT_ID(N'dbo.Grow_PlantsRowLotChangeRequest', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChangeRequest_Status'
          AND object_id = OBJECT_ID(N'dbo.Grow_PlantsRowLotChangeRequest')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_ChangeRequest_Status] ON [dbo].[Grow_PlantsRowLotChangeRequest] ([status]);
END
GO
IF OBJECT_ID(N'dbo.Nom_CsvGenerated', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_Nom_CsvGenerated'
          AND object_id = OBJECT_ID(N'dbo.Nom_CsvGenerated')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Nom_CsvGenerated] ON [dbo].[Nom_CsvGenerated] ([id_workGroup], [d_fechaNomina]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeContactToken', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Nom_EmployeeContactToken_Employee'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeContactToken')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Nom_EmployeeContactToken_Employee] ON [dbo].[Nom_EmployeeContactToken] ([id_employee], [v_channel], [d_used]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeePairChangeLog', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairChangeLog_Employee'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeePairChangeLog')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairChangeLog_Employee] ON [dbo].[Nom_EmployeePairChangeLog] ([id_employee], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeePairChangeLog', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairChangeLog_User_Wg_Day'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeePairChangeLog')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairChangeLog_User_Wg_Day] ON [dbo].[Nom_EmployeePairChangeLog] ([c_codigo_usu], [id_workGroup], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pair_User_Wg_Number'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pair_User_Wg_Number] ON [dbo].[Nom_EmployeeWorkGroupPair] ([c_codigo_usu], [id_workGroup], [n_pairNumber]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPair', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pair_WorkGroup_Number'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPair')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pair_WorkGroup_Number] ON [dbo].[Nom_EmployeeWorkGroupPair] ([id_workGroup], [n_pairNumber]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairDaily_Sync'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairDaily_Sync] ON [dbo].[Nom_EmployeeWorkGroupPairDaily] ([c_syncStatus]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairDaily_User_Wg_Day_Number'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairDaily_User_Wg_Day_Number] ON [dbo].[Nom_EmployeeWorkGroupPairDaily] ([c_codigo_usu], [id_workGroup], [d_workDay], [n_pairNumber]);
END
GO
IF OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairDaily_Wg_Day_Number'
          AND object_id = OBJECT_ID(N'dbo.Nom_EmployeeWorkGroupPairDaily')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairDaily_Wg_Day_Number] ON [dbo].[Nom_EmployeeWorkGroupPairDaily] ([id_workGroup], [d_workDay], [n_pairNumber]);
END
GO
IF OBJECT_ID(N'dbo.Nom_ProductionTotal', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_ProductionDay'
          AND object_id = OBJECT_ID(N'dbo.Nom_ProductionTotal')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_ProductionDay] ON [dbo].[Nom_ProductionTotal] ([id_productionLine], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Nom_WorkGroup', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UX_Nom_WorkGroup_id'
          AND object_id = OBJECT_ID(N'dbo.Nom_WorkGroup')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_Nom_WorkGroup_id] ON [dbo].[Nom_WorkGroup] ([id_workGroup]);
END
GO
IF OBJECT_ID(N'dbo.Nom_WorkGroupPairDayConfirm', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairDayConfirm_Sync'
          AND object_id = OBJECT_ID(N'dbo.Nom_WorkGroupPairDayConfirm')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairDayConfirm_Sync] ON [dbo].[Nom_WorkGroupPairDayConfirm] ([c_syncStatus]);
END
GO
IF OBJECT_ID(N'dbo.Nom_WorkGroupPairDayConfirm', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PairDayConfirm_WgDay'
          AND object_id = OBJECT_ID(N'dbo.Nom_WorkGroupPairDayConfirm')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PairDayConfirm_WgDay] ON [dbo].[Nom_WorkGroupPairDayConfirm] ([id_workGroup], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_Estado'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_Estado] ON [dbo].[Ocr_Papeleta] ([Estado]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_FechaProceso'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_FechaProceso] ON [dbo].[Ocr_Papeleta] ([FechaProceso]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_FechaSistema'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_FechaSistema] ON [dbo].[Ocr_Papeleta] ([FechaSistema]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_Folio'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_Folio] ON [dbo].[Ocr_Papeleta] ([Folio]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_FolioArchivo'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_FolioArchivo] ON [dbo].[Ocr_Papeleta] ([FolioArchivo]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_NivelConfianza'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_NivelConfianza] ON [dbo].[Ocr_Papeleta] ([NivelConfianza]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_Papeleta_RequiereRevision'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_Papeleta_RequiereRevision] ON [dbo].[Ocr_Papeleta] ([RequiereRevision]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_Papeleta', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_Ocr_Papeleta_RutaImagen'
          AND object_id = OBJECT_ID(N'dbo.Ocr_Papeleta')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Ocr_Papeleta_RutaImagen] ON [dbo].[Ocr_Papeleta] ([RutaImagen]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_PapeletaRenglon', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_PapeletaRenglon_OcrPapeletaId'
          AND object_id = OBJECT_ID(N'dbo.Ocr_PapeletaRenglon')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_PapeletaRenglon_OcrPapeletaId] ON [dbo].[Ocr_PapeletaRenglon] ([OcrPapeletaId]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_PapeletaRenglon', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ocr_PapeletaRenglon_PalletIdOcr'
          AND object_id = OBJECT_ID(N'dbo.Ocr_PapeletaRenglon')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ocr_PapeletaRenglon_PalletIdOcr] ON [dbo].[Ocr_PapeletaRenglon] ([PalletIdOcr]);
END
GO
IF OBJECT_ID(N'dbo.Ocr_PapeletaRenglon', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ__Ocr_Pape__5D2C7BA7D925E43F'
          AND object_id = OBJECT_ID(N'dbo.Ocr_PapeletaRenglon')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ__Ocr_Pape__5D2C7BA7D925E43F] ON [dbo].[Ocr_PapeletaRenglon] ([OcrPapeletaId], [Renglon]);
END
GO
IF OBJECT_ID(N'dbo.Pack_BulkReception', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_BulkReception_d_harvested'
          AND object_id = OBJECT_ID(N'dbo.Pack_BulkReception')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_BulkReception_d_harvested] ON [dbo].[Pack_BulkReception] ([d_harvested]);
END
GO
IF OBJECT_ID(N'dbo.Pack_BulkReceptionLots', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_BulkReceptionLots_id_bulk_lot_var'
          AND object_id = OBJECT_ID(N'dbo.Pack_BulkReceptionLots')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_BulkReceptionLots_id_bulk_lot_var] ON [dbo].[Pack_BulkReceptionLots] ([id_bulk], [id_lot], [id_variety]);
END
GO
IF OBJECT_ID(N'dbo.Pack_Manifest', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_Manifest_FreightOpen'
          AND object_id = OBJECT_ID(N'dbo.Pack_Manifest')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_Manifest_FreightOpen] ON [dbo].[Pack_Manifest] ([id_freightContainer], [c_open]);
END
GO
IF OBJECT_ID(N'dbo.Pack_Manifest', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_Manifest_ScanUser'
          AND object_id = OBJECT_ID(N'dbo.Pack_Manifest')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_Manifest_ScanUser] ON [dbo].[Pack_Manifest] ([scanUser], [d_Scanned]);
END
GO
IF OBJECT_ID(N'dbo.Pack_Pallet', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_Pallet_Manifest'
          AND object_id = OBJECT_ID(N'dbo.Pack_Pallet')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_Pallet_Manifest] ON [dbo].[Pack_Pallet] ([id_manifest], [c_active]);
END
GO
IF OBJECT_ID(N'dbo.Pack_PalletConsolidation', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PalletConsol_Assignment'
          AND object_id = OBJECT_ID(N'dbo.Pack_PalletConsolidation')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PalletConsol_Assignment] ON [dbo].[Pack_PalletConsolidation] ([id_assignment]);
END
GO
IF OBJECT_ID(N'dbo.Pack_PalletConsolidation', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PalletConsol_OrderLoad'
          AND object_id = OBJECT_ID(N'dbo.Pack_PalletConsolidation')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PalletConsol_OrderLoad] ON [dbo].[Pack_PalletConsolidation] ([id_orderLoad]);
END
GO
IF OBJECT_ID(N'dbo.Pack_PalletConsolidation', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_PackPalletConsolidation_Pallet'
          AND object_id = OBJECT_ID(N'dbo.Pack_PalletConsolidation')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_PackPalletConsolidation_Pallet] ON [dbo].[Pack_PalletConsolidation] ([id_pallet]);
END
GO
IF OBJECT_ID(N'dbo.Pack_Season', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Pack_Season_id_agriculturalCycle'
          AND object_id = OBJECT_ID(N'dbo.Pack_Season')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Pack_Season_id_agriculturalCycle] ON [dbo].[Pack_Season] ([id_agriculturalCycle]);
END
GO
IF OBJECT_ID(N'dbo.PackingAttendanceChecker', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_Attendance'
          AND object_id = OBJECT_ID(N'dbo.PackingAttendanceChecker')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_Attendance] ON [dbo].[PackingAttendanceChecker] ([id_employee], [d_Date], [id_workGroup]);
END
GO
IF OBJECT_ID(N'dbo.PayrollPiece_BoxPerNumber', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UX_PayrollPiece_BoxPerNumber_roomkey'
          AND object_id = OBJECT_ID(N'dbo.PayrollPiece_BoxPerNumber')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UX_PayrollPiece_BoxPerNumber_roomkey] ON [dbo].[PayrollPiece_BoxPerNumber] ([id_uuid], [id_number], [id_employee], [n_lotLine]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_Attendance', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Payroll_Attendance_Employee'
          AND object_id = OBJECT_ID(N'dbo.Payroll_Attendance')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Payroll_Attendance_Employee] ON [dbo].[Payroll_Attendance] ([id_employee], [d_attendance_date]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_Attendance', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Payroll_Attendance_SyncStatus'
          AND object_id = OBJECT_ID(N'dbo.Payroll_Attendance')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Payroll_Attendance_SyncStatus] ON [dbo].[Payroll_Attendance] ([c_syncStatus]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_Attendance', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Payroll_Attendance_WorkGroup_Week'
          AND object_id = OBJECT_ID(N'dbo.Payroll_Attendance')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Payroll_Attendance_WorkGroup_Week] ON [dbo].[Payroll_Attendance] ([id_workGroup], [c_semana_cp], [d_attendance_date]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_AttendancePeriod', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Payroll_AttendancePeriod_Dates'
          AND object_id = OBJECT_ID(N'dbo.Payroll_AttendancePeriod')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Payroll_AttendancePeriod_Dates] ON [dbo].[Payroll_AttendancePeriod] ([d_startDate_per], [d_endDate_per]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_DeductionRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_DeductionRec_Sync'
          AND object_id = OBJECT_ID(N'dbo.Payroll_DeductionRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DeductionRec_Sync] ON [dbo].[Payroll_DeductionRecord] ([c_syncStatus]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_DeductionRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_DeductionRec_Wg'
          AND object_id = OBJECT_ID(N'dbo.Payroll_DeductionRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DeductionRec_Wg] ON [dbo].[Payroll_DeductionRecord] ([id_workGroup]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_DeductionRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_DeductionRec_WgEmpDed'
          AND object_id = OBJECT_ID(N'dbo.Payroll_DeductionRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_DeductionRec_WgEmpDed] ON [dbo].[Payroll_DeductionRecord] ([id_workGroup], [id_employee], [id_Deductions]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_LaborerCount', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_LaborerCount_Sync'
          AND object_id = OBJECT_ID(N'dbo.Payroll_LaborerCount')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_LaborerCount_Sync] ON [dbo].[Payroll_LaborerCount] ([c_syncStatus]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_LaborerCount', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_LaborerCount_WgDay'
          AND object_id = OBJECT_ID(N'dbo.Payroll_LaborerCount')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [IX_LaborerCount_WgDay] ON [dbo].[Payroll_LaborerCount] ([id_workGroup], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_LaborerCount', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UQ_PayrollLaborerCount_WgDay'
          AND object_id = OBJECT_ID(N'dbo.Payroll_LaborerCount')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_PayrollLaborerCount_WgDay] ON [dbo].[Payroll_LaborerCount] ([id_workGroup], [d_workDay]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_PerformanceRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PerfRecord_Analyze'
          AND object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PerfRecord_Analyze] ON [dbo].[Payroll_PerformanceRecord] ([d_record], [id_lot], [id_variety], [id_SeasonActivity], [id_workgroup], [n_beginLotLine], [n_endLotLine]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_PerformanceRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PerfRecord_Analyze_Local'
          AND object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PerfRecord_Analyze_Local] ON [dbo].[Payroll_PerformanceRecord] ([d_record], [id_lot], [id_variety], [id_SeasonActivity], [id_workgroup], [c_subdivision], [n_beginLotLine], [n_endLotLine]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_PerformanceRecord', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PerfRecord_Subdivision'
          AND object_id = OBJECT_ID(N'dbo.Payroll_PerformanceRecord')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PerfRecord_Subdivision] ON [dbo].[Payroll_PerformanceRecord] ([id_workgroup], [c_subdivision], [d_record]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Payroll_SpecialPieceworkUniverse_DateActivity'
          AND object_id = OBJECT_ID(N'dbo.Payroll_SpecialPieceworkUniverse')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Payroll_SpecialPieceworkUniverse_DateActivity] ON [dbo].[Payroll_SpecialPieceworkUniverse] ([d_date], [id_SeasonActivity]);
END
GO
IF OBJECT_ID(N'dbo.Payroll_WorkPlan', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_PayrollWorkPlan_WG_Season_Date'
          AND object_id = OBJECT_ID(N'dbo.Payroll_WorkPlan')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PayrollWorkPlan_WG_Season_Date] ON [dbo].[Payroll_WorkPlan] ([id_workGroup], [id_season], [d_packedDate]);
END
GO
IF OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ped_Pedido_estado_dsol'
          AND object_id = OBJECT_ID(N'dbo.Ped_Pedido')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ped_Pedido_estado_dsol] ON [dbo].[Ped_Pedido] ([estado], [d_solicitud]);
END
GO
IF OBJECT_ID(N'dbo.Ped_Pedido', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ped_Pedido_telefono'
          AND object_id = OBJECT_ID(N'dbo.Ped_Pedido')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ped_Pedido_telefono] ON [dbo].[Ped_Pedido] ([telefono_solicitante], [estado]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoAutorizacion', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ped_PedidoAutorizacion_pedido'
          AND object_id = OBJECT_ID(N'dbo.Ped_PedidoAutorizacion')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ped_PedidoAutorizacion_pedido] ON [dbo].[Ped_PedidoAutorizacion] ([id_pedido], [estado]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoItem', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ped_PedidoItem_pedido'
          AND object_id = OBJECT_ID(N'dbo.Ped_PedidoItem')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ped_PedidoItem_pedido] ON [dbo].[Ped_PedidoItem] ([id_pedido], [orden]);
END
GO
IF OBJECT_ID(N'dbo.Ped_PedidoMedia', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Ped_PedidoMedia_pedido'
          AND object_id = OBJECT_ID(N'dbo.Ped_PedidoMedia')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Ped_PedidoMedia_pedido] ON [dbo].[Ped_PedidoMedia] ([id_pedido]);
END
GO
IF OBJECT_ID(N'dbo.Web_EncuestaNecesidades', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Web_EncuestaNecesidades_UpdatedAtUtc'
          AND object_id = OBJECT_ID(N'dbo.Web_EncuestaNecesidades')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Web_EncuestaNecesidades_UpdatedAtUtc] ON [dbo].[Web_EncuestaNecesidades] ([UpdatedAtUtc]);
END
GO
IF OBJECT_ID(N'dbo.Web_PolicyVisitLog', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Web_PolicyVisitLog_PageKey_VisitedAtUtc'
          AND object_id = OBJECT_ID(N'dbo.Web_PolicyVisitLog')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Web_PolicyVisitLog_PageKey_VisitedAtUtc] ON [dbo].[Web_PolicyVisitLog] ([PageKey], [VisitedAtUtc]);
END
GO
IF OBJECT_ID(N'dbo.Web_PolicyVisitLog', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_Web_PolicyVisitLog_VisitedAtUtc'
          AND object_id = OBJECT_ID(N'dbo.Web_PolicyVisitLog')
        )
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Web_PolicyVisitLog_VisitedAtUtc] ON [dbo].[Web_PolicyVisitLog] ([VisitedAtUtc]);
END
GO
IF OBJECT_ID(N'dbo.sysdiagrams', N'U') IS NOT NULL
   AND NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'UK_principal_name'
          AND object_id = OBJECT_ID(N'dbo.sysdiagrams')
        )
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [UK_principal_name] ON [dbo].[sysdiagrams] ([principal_id], [name]);
END
GO

-- =============================================================================
-- 7. FUNCIONES (NUEVAS / MODIFICADAS)
-- =============================================================================

-- [NUEVO] FUNCION (SQL_INLINE_TABLE_VALUED_FUNCTION): ufn_RendimientosAgregadosPorVariedadActividad
GO
-- ============================================================================
-- Función: ufn_RendimientosAgregadosPorVariedadActividad
-- Descripción: Calcula el rendimiento por VARIEDAD y ACTIVIDAD dentro de un
--              rango de fechas (temporada). Suma todas las plantas reportadas
--              y todos los labor days de la variedad en esa actividad, y
--              obtiene Rendimiento = SumaPlants / SumaLaborDays.
--              Equivale al cálculo por lote, pero agrupando toda la variedad.
--
-- Parámetros:
--   @FechaInicial     - Fecha inicial del rango (d_record >= @FechaInicial)
--   @FechaFinal       - Fecha final del rango (d_record <= @FechaFinal)
--   @IdSeasonActivity - Opcional. Si se envía, filtra una sola actividad.
--
-- Resultado:
--   IdVariety       - id de la variedad (Payroll_PerformanceRecord.id_variety)
--   VNameVariety    - Nombre corto de la variedad (Pack_Variety.v_shortName; si está vacío usa v_nameComercial)
--   IdSeasonActivity- id de la actividad
--   VNameActivity   - Nombre de la actividad (Payroll_SeasonActivities)
--   SumaPlants      - Suma de n_plants de todos los lotes/contratistas
--   SumaLaborDays   - Suma de n_laborDays de todos los lotes/contratistas
--   Rendimiento     - SumaPlants / SumaLaborDays (plantas por día laboral)
-- ============================================================================
-- Nota: SQL Server no permite ORDER BY dentro de funciones; ordenar al llamar.
-- ============================================================================

CREATE OR ALTER FUNCTION dbo.ufn_RendimientosAgregadosPorVariedadActividad
(
    @FechaInicial     DATE,
    @FechaFinal       DATE,
    @IdSeasonActivity INT = NULL
)
RETURNS TABLE
AS
RETURN
SELECT
    pr.id_variety                                AS IdVariety,
    COALESCE(NULLIF(LTRIM(RTRIM(var.v_shortName)), ''), var.v_nameComercial, pr.id_variety) AS VNameVariety,
    pr.id_SeasonActivity                         AS IdSeasonActivity,
    sa.v_nameActivities                          AS VNameActivity,
    SUM(pr.n_plants)                             AS SumaPlants,
    SUM(pr.n_laborDays)                          AS SumaLaborDays,
    CASE
        WHEN SUM(pr.n_laborDays) > 0
        THEN CAST(ROUND(SUM(pr.n_plants) * 1.0 / SUM(pr.n_laborDays), 2) AS DECIMAL(12,2))
        ELSE NULL
    END                                          AS Rendimiento
FROM [dbo].[Payroll_PerformanceRecord] pr
INNER JOIN [dbo].[Pack_WorkGroup] wg ON pr.id_workgroup = wg.id_workGroup
INNER JOIN [dbo].[Pack_Contractor] c ON wg.id_contractor = c.id_contractor
INNER JOIN [dbo].[Payroll_SeasonActivities] sa ON pr.id_SeasonActivity = sa.id_SeasonActivity
LEFT JOIN [dbo].[Pack_Variety] var ON var.id_variety = pr.id_variety
WHERE pr.d_record >= @FechaInicial
  AND pr.d_record <= @FechaFinal
  AND pr.c_status = '1'
  AND pr.n_plants IS NOT NULL
  AND pr.n_laborDays IS NOT NULL
  AND (@IdSeasonActivity IS NULL OR pr.id_SeasonActivity = @IdSeasonActivity)
GROUP BY
    pr.id_variety,
    var.v_shortName,
    var.v_nameComercial,
    pr.id_SeasonActivity,
    sa.v_nameActivities;

-- Ejemplos:
-- Todas las actividades de la temporada:
-- SELECT * FROM dbo.ufn_RendimientosAgregadosPorVariedadActividad('2025-07-01','2026-06-30')
-- ORDER BY VNameActivity, VNameVariety;
--
-- Una sola actividad:
-- SELECT * FROM dbo.ufn_RendimientosAgregadosPorVariedadActividad('2025-07-01','2026-06-30', 1)
-- ORDER BY VNameVariety;
GO

-- [MODIFICADO] FUNCION (SQL_INLINE_TABLE_VALUED_FUNCTION): fn_EjecutarNominaAplicador
GO
CREATE OR ALTER FUNCTION [dbo].[fn_EjecutarNominaAplicador]
(
    @FechaNomina DATE,
    @IdWorkGroup VARCHAR(20) = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        D.Fecha AS Fecha,
        A.id_employee AS IdEmpleado,
        D.id_workGroup AS IdCuadrilla,
        A.id_attendance AS IdAsistencia,
        D.id_activity AS IdActividad,
        D.id_variety AS IdVariedad,
        D.id_lot AS IdLote,

        /* =========================================================
           DÍAS TRABAJADOS EN LA SEMANA
           ========================================================= */

        (
            CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
            CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
        ) AS Dias,

        /* =========================================================
           INGRESOS EXTRAS
           ========================================================= */

        ISNULL
        (
            (
                SELECT SUM(ISNULL(M.n_amount, 0))
                FROM dbo.Nom_MiscellaneousIncome M
                WHERE
                    M.id_concept IS NOT NULL
                    AND
                    (
                        /* CAMPO */
                        (
                            M.id_workGroupEmployeeDaily = A.id_attendance
                            AND M.d_date = D.Fecha
                        )
                        OR
                        /* EMPAQUE */
                        (
                            M.id_attendence = A.id_attendance
                            AND M.d_date IS NULL
                        )
                    )
            ),
            0
        ) AS Ingresos,

        /* =========================================================
           SALARIO DIARIO
           SIN SUMAR EL FESTIVO
           ========================================================= */

        CASE

            /* DOMINGO + 7 DÍAS */

            WHEN
                D.Fecha = DATEADD(DAY, 2, A.d_startDate_per)
                AND A.c_dom = '1'
                AND
                (
                    CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
                ) = 7
            THEN
                ISNULL(PC.PagoDiario, 0)
                +
                ISNULL(S7.Valor7DiasTrabajados, 0)

            /* DOMINGO + 6 DÍAS */

            WHEN
                D.Fecha = DATEADD(DAY, 2, A.d_startDate_per)
                AND A.c_dom = '1'
                AND
                (
                    CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
                    CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
                ) = 6
            THEN
                ISNULL(PC.PagoDiario, 0)
                +
                ISNULL(PD.ValorPrimaDominical, 0)

            /* DÍA NORMAL */

            ELSE
                ISNULL(PC.PagoDiario, 0)

        END AS [Salario Diario],

        /* =========================================================
           PAGO ADICIONAL POR DÍA FESTIVO
           SE MUESTRA POR SEPARADO
           ========================================================= */

        CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM dbo.Cat_Festivos F
                WHERE CONVERT(DATE, F.d_fecha) = D.Fecha
            )
            THEN ISNULL(FE.ValorFestivo, 0)
            ELSE 0
        END AS [Pago Festivo],

        /* =========================================================
           TOTAL
           SALARIO + FESTIVO + INGRESOS
           ========================================================= */

        (
            /* SALARIO DIARIO */

            CASE

                /* DOMINGO + 7 DÍAS */

                WHEN
                    D.Fecha = DATEADD(DAY, 2, A.d_startDate_per)
                    AND A.c_dom = '1'
                    AND
                    (
                        CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
                    ) = 7
                THEN
                    ISNULL(PC.PagoDiario, 0)
                    +
                    ISNULL(S7.Valor7DiasTrabajados, 0)

                /* DOMINGO + 6 DÍAS */

                WHEN
                    D.Fecha = DATEADD(DAY, 2, A.d_startDate_per)
                    AND A.c_dom = '1'
                    AND
                    (
                        CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
                        CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
                    ) = 6
                THEN
                    ISNULL(PC.PagoDiario, 0)
                    +
                    ISNULL(PD.ValorPrimaDominical, 0)

                /* DÍA NORMAL */

                ELSE
                    ISNULL(PC.PagoDiario, 0)

            END
        )

        /* SUMAR FESTIVO UNA SOLA VEZ */

        +
        CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM dbo.Cat_Festivos F
                WHERE CONVERT(DATE, F.d_fecha) = D.Fecha
            )
            THEN ISNULL(FE.ValorFestivo, 0)
            ELSE 0
        END

        /* SUMAR INGRESOS EXTRAS */

        +
        ISNULL
        (
            (
                SELECT SUM(ISNULL(M.n_amount, 0))
                FROM dbo.Nom_MiscellaneousIncome M
                WHERE
                    M.id_concept IS NOT NULL
                    AND
                    (
                        (
                            M.id_workGroupEmployeeDaily = A.id_attendance
                            AND M.d_date = D.Fecha
                        )
                        OR
                        (
                            M.id_attendence = A.id_attendance
                            AND M.d_date IS NULL
                        )
                    )
            ),
            0
        ) AS Total

    FROM dbo.Nom_EmployeeAttendanceWeekly A

    /* =============================================================
       CONVERTIR LA SEMANA EN LOS 7 DÍAS
       ============================================================= */

    CROSS APPLY
    (
        VALUES

        /* VIERNES */
        (
            A.d_startDate_per,
            A.c_vie,
            A.id_workGroup_vie,
            A.id_activity_vie,
            A.id_variety_vie,
            A.id_lot_vie
        ),

        /* SÁBADO */
        (
            DATEADD(DAY, 1, A.d_startDate_per),
            A.c_sab,
            A.id_workGroup_sab,
            A.id_activity_sab,
            A.id_variety_sab,
            A.id_lot_sab
        ),

        /* DOMINGO */
        (
            DATEADD(DAY, 2, A.d_startDate_per),
            A.c_dom,
            A.id_workGroup_dom,
            A.id_activity_dom,
            A.id_variety_dom,
            A.id_lot_dom
        ),

        /* LUNES */
        (
            DATEADD(DAY, 3, A.d_startDate_per),
            A.c_lun,
            A.id_workGroup_lun,
            A.id_activity_lun,
            A.id_variety_lun,
            A.id_lot_lun
        ),

        /* MARTES */
        (
            DATEADD(DAY, 4, A.d_startDate_per),
            A.c_mar,
            A.id_workGroup_mar,
            A.id_activity_mar,
            A.id_variety_mar,
            A.id_lot_mar
        ),

        /* MIÉRCOLES */
        (
            DATEADD(DAY, 5, A.d_startDate_per),
            A.c_mie,
            A.id_workGroup_mie,
            A.id_activity_mie,
            A.id_variety_mie,
            A.id_lot_mie
        ),

        /* JUEVES */
        (
            DATEADD(DAY, 6, A.d_startDate_per),
            A.c_jue,
            A.id_workGroup_jue,
            A.id_activity_jue,
            A.id_variety_jue,
            A.id_lot_jue
        )

    ) D
    (
        Fecha,
        Trabajado,
        id_workGroup,
        id_activity,
        id_variety,
        id_lot
    )

    /* =============================================================
       PAGO DIARIO DEL APLICADOR
       ============================================================= */

    OUTER APPLY
    (
        SELECT
            SUM(ISNULL(C.m_importe, 0)) AS PagoDiario
        FROM dbo.Nom_EmployeeCostAplicador C
        WHERE
            C.id_employee = A.id_employee
            AND C.d_fecha = D.Fecha
            AND C.id_workGroup = D.id_workGroup
    ) PC

    /* =============================================================
       PRIMA DOMINICAL
       01 / 003
       ============================================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT
            (
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS ValorPrimaDominical
        FROM dbo.Conf_Parameters P
        WHERE
            P.id_typeParameter = '01'
            AND P.id_parameter = '003'
            AND P.c_active = '1'
    ) PD

    /* =============================================================
       7 DÍAS TRABAJADOS
       01 / 018
       ============================================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT
            (
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS Valor7DiasTrabajados
        FROM dbo.Conf_Parameters P
        WHERE
            P.id_typeParameter = '01'
            AND P.id_parameter = '018'
            AND P.c_active = '1'
    ) S7

    /* =============================================================
       FESTIVO
       01 / 019
       ============================================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT
            (
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS ValorFestivo
        FROM dbo.Conf_Parameters P
        WHERE
            P.id_typeParameter = '01'
            AND P.id_parameter = '019'
            AND P.c_active = '1'
    ) FE

    /* =============================================================
       PERÍODO DE NÓMINA
       ============================================================= */

    WHERE A.c_sequence_per =
    (
        SELECT TOP 1
            c_sequence_per
        FROM dbo.Payroll_AttendancePeriod
        WHERE
            @FechaNomina BETWEEN d_startDate_per
                             AND d_endDate_per
            AND c_active = '1'
    )

    /* SOLO EL DÍA SOLICITADO */

    AND D.Fecha = @FechaNomina

    /* DEBE HABER TRABAJADO */

    AND D.Trabajado = '1'

    /* FILTRO DE CUADRILLA */

    AND
    (
        @IdWorkGroup IS NULL
        OR D.id_workGroup = @IdWorkGroup
    )

    /* SOLO EMPLEADOS QUE EXISTAN EN
       Nom_EmployeeCostAplicador
       PARA ESA FECHA Y CUADRILLA */

    AND EXISTS
    (
        SELECT 1
        FROM dbo.Nom_EmployeeCostAplicador C
        WHERE
            C.id_employee = A.id_employee
            AND C.d_fecha = D.Fecha
            AND C.id_workGroup = D.id_workGroup
    )
);
GO

-- [MODIFICADO] FUNCION (SQL_INLINE_TABLE_VALUED_FUNCTION): fn_EjecutarNominaGeneral
GO
CREATE OR ALTER FUNCTION [dbo].[fn_EjecutarNominaGeneral]
(
    @FechaNomina DATE,
    @IdWorkGroup VARCHAR(20) = NULL
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        D.Fecha AS Fecha,
        A.id_employee AS IdEmpleado,
        D.id_workGroup AS IdCuadrilla,
        A.id_attendance AS IdAsistencia,
        D.id_activity AS IdActividad,
        D.id_variety AS IdVariedad,
        D.id_lot AS IdLote,
        D.Horas AS HorasTrabajadas,

        Dias.DiasTrabajados AS Dias,

        ISNULL(Misc.Importe, 0) AS Ingresos,

        /* =============================================
           PAGO FESTIVO
           SE MUESTRA POR SEPARADO
           ============================================= */

        CAST(
            CASE
                WHEN Info.EsFestivo = 1
                     AND TipoPago.EsDiario = 1
                THEN ISNULL(FE.ValorFestivo, 0)

                WHEN Info.EsFestivo = 1
                     AND TipoPago.EsDiario = 0
                THEN ISNULL(T.n_HolidayBasePay, 0)

                ELSE 0
            END
        AS DECIMAL(18,2)) AS [Pago Festivo],

        /* =============================================
           SALARIO DIARIO
           EN FESTIVO INCLUYE LOS INGRESOS EXTRAS
           ============================================= */

        CAST(
            (Calculos.SalarioBase * Factor.FactorHoras)
            +
            CASE
                WHEN Info.EsFestivo = 1
                THEN ISNULL(Misc.Importe, 0)
                ELSE 0
            END
        AS DECIMAL(18,2)) AS [Salario Diario],

        /* =============================================
           TOTAL
           SALARIO BASE + EXTRAS + INGRESOS
           LOS INGRESOS SE SUMAN UNA SOLA VEZ
           ============================================= */

        CAST(
            (Calculos.SalarioBase * Factor.FactorHoras)
            + Calculos.Extras
            + ISNULL(Misc.Importe, 0)
        AS DECIMAL(18,2)) AS Total

    FROM dbo.Nom_EmployeeAttendanceWeekly A

    /* =============================================
       CONVERTIR LA SEMANA EN LOS 7 DÍAS
       ============================================= */

    CROSS APPLY
    (
        VALUES
            -- VIERNES
            (
                A.d_startDate_per,
                A.c_vie,
                A.id_workGroup_vie,
                A.id_activity_vie,
                A.id_variety_vie,
                A.id_lot_vie,
                A.hour_vie
            ),

            -- SÁBADO
            (
                DATEADD(DAY, 1, A.d_startDate_per),
                A.c_sab,
                A.id_workGroup_sab,
                A.id_activity_sab,
                A.id_variety_sab,
                A.id_lot_sab,
                A.hour_sab
            ),

            -- DOMINGO
            (
                DATEADD(DAY, 2, A.d_startDate_per),
                A.c_dom,
                A.id_workGroup_dom,
                A.id_activity_dom,
                A.id_variety_dom,
                A.id_lot_dom,
                A.hour_dom
            ),

            -- LUNES
            (
                DATEADD(DAY, 3, A.d_startDate_per),
                A.c_lun,
                A.id_workGroup_lun,
                A.id_activity_lun,
                A.id_variety_lun,
                A.id_lot_lun,
                A.hour_lun
            ),

            -- MARTES
            (
                DATEADD(DAY, 4, A.d_startDate_per),
                A.c_mar,
                A.id_workGroup_mar,
                A.id_activity_mar,
                A.id_variety_mar,
                A.id_lot_mar,
                A.hour_mar
            ),

            -- MIÉRCOLES
            (
                DATEADD(DAY, 5, A.d_startDate_per),
                A.c_mie,
                A.id_workGroup_mie,
                A.id_activity_mie,
                A.id_variety_mie,
                A.id_lot_mie,
                A.hour_mie
            ),

            -- JUEVES
            (
                DATEADD(DAY, 6, A.d_startDate_per),
                A.c_jue,
                A.id_workGroup_jue,
                A.id_activity_jue,
                A.id_variety_jue,
                A.id_lot_jue,
                A.hour_jue
            )

    ) D
    (
        Fecha,
        Trabajado,
        id_workGroup,
        id_activity,
        id_variety,
        id_lot,
        Horas
    )

    /* =============================================
       INFORMACIÓN DEL DÍA
       ============================================= */

    CROSS APPLY
    (
        SELECT
            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Cat_Festivos F
                    WHERE CONVERT(DATE, F.d_fecha) = D.Fecha
                )
                THEN 1
                ELSE 0
            END AS EsFestivo,

            (
                CASE WHEN A.c_vie = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_sab = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_dom = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_lun = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_mar = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_mie = '1' THEN 1 ELSE 0 END +
                CASE WHEN A.c_jue = '1' THEN 1 ELSE 0 END
            ) AS DiasTrabajados
    ) Info

    CROSS APPLY
    (
        SELECT Info.DiasTrabajados AS DiasTrabajados
    ) Dias

    /* =============================================
       FACTOR DE HORAS
       NULL = 8 HORAS
       0 = 0 PAGO
       1-7 = PROPORCIONAL
       8+ = SALARIO COMPLETO
       ============================================= */

    CROSS APPLY
    (
        SELECT
            CASE
                WHEN D.Horas IS NULL THEN 1.0
                WHEN D.Horas <= 0 THEN 0.0
                WHEN D.Horas < 8
                    THEN CAST(D.Horas AS DECIMAL(10,4)) / 8.0
                ELSE 1.0
            END AS FactorHoras
    ) Factor

    /* =============================================
       TABULADOR
       ============================================= */

    OUTER APPLY
    (
        SELECT TOP 1
            T.c_codigo_tab,
            T.d_basesalary,
            T.n_SeventhDayPay,
            T.n_HolidayBasePay,
            T.c_campo_tab

        FROM dbo.Nom_Tabulador T

        WHERE TRY_CONVERT(INT, T.c_codigo_tab) =
              TRY_CONVERT(INT, D.id_activity)

          AND T.c_activo_tab = '1'

        ORDER BY T.d_creacion_tab DESC
    ) T

    /* =============================================
       CLASIFICACIÓN DEL TIPO DE SALARIO

       CON SUELDO EN TABULADOR = SUELDO BASE
       SIN SUELDO EN TABULADOR = SALARIO DIARIO
       ============================================= */

    CROSS APPLY
    (
        SELECT
            CASE
                WHEN ISNULL(T.d_basesalary, 0) > 0
                    THEN 0
                ELSE 1
            END AS EsDiario
    ) TipoPago

    /* =============================================
       SALARIO MÍNIMO
       01 / 001
       ============================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT(
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS SalarioMinimo

        FROM dbo.Conf_Parameters P

        WHERE P.id_typeParameter = '01'
          AND P.id_parameter = '001'
          AND P.c_active = '1'
    ) SM

    /* =============================================
       SÉPTIMO DÍA
       01 / 007
       ============================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT(
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS ValorSeptimoDia

        FROM dbo.Conf_Parameters P

        WHERE P.id_typeParameter = '01'
          AND P.id_parameter = '007'
          AND P.c_active = '1'
    ) SD

    /* =============================================
       7 DÍAS - DOMINGO
       01 / 018
       ============================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT(
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS Valor7DiasDomingo

        FROM dbo.Conf_Parameters P

        WHERE P.id_typeParameter = '01'
          AND P.id_parameter = '018'
          AND P.c_active = '1'
    ) S7

    /* =============================================
       PRIMA DOMINICAL
       01 / 003
       ============================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT(
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS ValorPrimaDominical

        FROM dbo.Conf_Parameters P

        WHERE P.id_typeParameter = '01'
          AND P.id_parameter = '003'
          AND P.c_active = '1'
    ) PD

    /* =============================================
       FESTIVO
       01 / 019
       ============================================= */

    OUTER APPLY
    (
        SELECT
            TRY_CONVERT(
                DECIMAL(18,2),
                P.v_valueParameters
            ) AS ValorFestivo

        FROM dbo.Conf_Parameters P

        WHERE P.id_typeParameter = '01'
          AND P.id_parameter = '019'
          AND P.c_active = '1'
    ) FE

    /* =============================================
       INGRESOS EXTRAS
       ============================================= */

    OUTER APPLY
    (
        SELECT
            SUM(ISNULL(M.n_amount, 0)) AS Importe

        FROM dbo.Nom_MiscellaneousIncome M

        WHERE
            M.id_concept IS NOT NULL
            AND
            (
                -- CAMPO
                (
                    M.id_workGroupEmployeeDaily = A.id_attendance
                    AND M.d_date = D.Fecha
                )

                OR

                -- EMPAQUE
                (
                    M.id_attendence = A.id_attendance
                    AND M.d_date IS NULL
                )
            )
    ) Misc

    /* =============================================
       CÁLCULOS SALARIALES
       ============================================= */

    CROSS APPLY
    (
        SELECT

            /* =====================================
               SALARIO BASE
               ===================================== */

            CASE

                -- DOMINGO + SUELDO BASE
                WHEN TipoPago.EsDiario = 0
                     AND D.Fecha = DATEADD(
                         DAY, 2, A.d_startDate_per
                     )
                     AND A.c_dom = '1'
                THEN
                    ISNULL(
                        T.n_SeventhDayPay,
                        T.d_basesalary
                    )

                -- SUELDO BASE NORMAL
                WHEN TipoPago.EsDiario = 0
                THEN
                    ISNULL(T.d_basesalary, 0)

                -- SALARIO DIARIO:
                -- 01/001 + 01/007
                ELSE
                    ISNULL(SM.SalarioMinimo, 0)
                    + ISNULL(SD.ValorSeptimoDia, 0)

            END AS SalarioBase,

            /* =====================================
               EXTRAS
               ===================================== */

            CASE

                -- FESTIVO + SUELDO BASE
                WHEN TipoPago.EsDiario = 0
                     AND Info.EsFestivo = 1
                THEN
                    ISNULL(T.n_HolidayBasePay, 0)

                -- DOMINGO + SUELDO BASE
                WHEN TipoPago.EsDiario = 0
                     AND D.Fecha = DATEADD(
                         DAY, 2, A.d_startDate_per
                     )
                     AND A.c_dom = '1'
                THEN
                    0

                -- SUELDO BASE NORMAL
                WHEN TipoPago.EsDiario = 0
                THEN
                    0

                -- FESTIVO + SALARIO DIARIO
                WHEN TipoPago.EsDiario = 1
                     AND Info.EsFestivo = 1
                THEN
                    ISNULL(FE.ValorFestivo, 0)

                -- DOMINGO + DIARIO + 7 DÍAS
                WHEN TipoPago.EsDiario = 1
                     AND D.Fecha = DATEADD(
                         DAY, 2, A.d_startDate_per
                     )
                     AND A.c_dom = '1'
                     AND Dias.DiasTrabajados = 7
                THEN
                    ISNULL(S7.Valor7DiasDomingo, 0)

                -- DOMINGO + DIARIO + 6 DÍAS
                WHEN TipoPago.EsDiario = 1
                     AND D.Fecha = DATEADD(
                         DAY, 2, A.d_startDate_per
                     )
                     AND A.c_dom = '1'
                     AND Dias.DiasTrabajados = 6
                THEN
                    ISNULL(PD.ValorPrimaDominical, 0)

                -- DÍA NORMAL
                ELSE 0

            END AS Extras

    ) Calculos

    /* =============================================
       FILTROS
       ============================================= */

    WHERE A.c_sequence_per =
    (
        SELECT TOP 1
            c_sequence_per

        FROM dbo.Payroll_AttendancePeriod

        WHERE @FechaNomina BETWEEN d_startDate_per
                               AND d_endDate_per
          AND c_active = '1'
    )

    AND D.Fecha = @FechaNomina

    AND D.Trabajado = 1

    AND
    (
        @IdWorkGroup IS NULL
        OR D.id_workGroup = @IdWorkGroup
    )

    /* =============================================
       NO EJECUTAR A EMPLEADOS QUE YA TIENEN
       COSTOS DE APLICADOR
       ============================================= */

    AND NOT EXISTS
    (
        SELECT 1
        FROM dbo.Nom_EmployeeCostAplicador C

        WHERE C.id_employee = A.id_employee
          AND C.d_fecha = D.Fecha
          AND C.id_workGroup = D.id_workGroup
    )
);
GO

-- [NUEVO] FUNCION (SQL_SCALAR_FUNCTION): fn_Ast_TankVolumeLiters
GO
/* =====================================================================
   3. FUNCION: nivel en cms -> litros
   ===================================================================== */
CREATE OR ALTER FUNCTION dbo.fn_Ast_TankVolumeLiters
(
    @id_fuelingStation char(2),
    @n_levelCms        numeric(10,2)
)
RETURNS numeric(12,2)
AS
BEGIN
    IF @n_levelCms IS NULL
        RETURN NULL;

    DECLARE @lenIn   float, @radIn  float, @thickIn float,
            @dropCms float, @minLvl float, @maxLvl  float;

    SELECT @lenIn   = n_lengthInches,
           @radIn   = n_radiusInches,
           @thickIn = n_thicknessInches,
           @dropCms = n_dropCms,
           @minLvl  = n_minLevelCms,
           @maxLvl  = n_maxLevelCms
    FROM dbo.Ast_FuelingStation
    WHERE id_fuelingStation = @id_fuelingStation;

    -- Estacion sin geometria registrada: no se puede calcular
    IF @lenIn IS NULL OR @radIn IS NULL OR @thickIn IS NULL
       OR @dropCms IS NULL OR @minLvl IS NULL OR @maxLvl IS NULL
        RETURN NULL;

    -- Correccion 1: acotar el nivel al rango fisico medible (Excel C52/I52)
    DECLARE @lvl float =
        CASE WHEN @n_levelCms > @maxLvl THEN @maxLvl
             WHEN @n_levelCms < @minLvl THEN @minLvl
             ELSE @n_levelCms END;

    DECLARE @t float = 0.0254 * @thickIn;           -- grosor de pared (m)
    DECLARE @L float = 0.0254 * @lenIn - 2 * @t;    -- longitud interna (m)
    DECLARE @R float = 0.0254 * @radIn - @t;        -- radio interno (m)
    DECLARE @h float = @lvl / 100.0 - @t;           -- altura del liquido (m)
    DECLARE @tanA float = (@dropCms / 2.54) / @lenIn;

    IF @h < 0 SET @h = 0;
    IF @h > 2 * @R SET @h = 2 * @R;

    DECLARE @v float;

    IF @tanA < 0.000000001
    BEGIN
        -- Correccion 3: tanque a nivel (formula clasica, Excel C10)
        DECLARE @seg float = 2 * @R * @h - @h * @h;
        IF @seg < 0 SET @seg = 0;
        SET @v = 1000.0 * @L * ( PI() * @R * @R / 2.0
                               + (@h - @R) * SQRT(@seg)
                               + @R * @R * ASIN((@h - @R) / @R) );
    END
    ELSE
    BEGIN
        -- Cilindro inclinado (Excel C12 y celdas D17-D29)
        DECLARE @x0 float = 1.0 - @h / @R;                 -- extremo medido
        DECLARE @x1 float = @x0 - (@L * @tanA) / @R;       -- extremo opuesto

        -- Correccion 2: acotar argumentos de ACOS a [-1, 1]
        IF @x0 >  1 SET @x0 =  1;
        IF @x0 < -1 SET @x0 = -1;
        IF @x1 >  1 SET @x1 =  1;
        IF @x1 < -1 SET @x1 = -1;

        -- g(x) = x*ACOS(x) - (1/3)*SQRT(1-x^2)*(x^2+2)
        DECLARE @g0 float = @x0 * ACOS(@x0)
                          - (1.0/3.0) * SQRT(1.0 - @x0 * @x0) * (@x0 * @x0 + 2.0);
        DECLARE @g1 float = @x1 * ACOS(@x1)
                          - (1.0/3.0) * SQRT(1.0 - @x1 * @x1) * (@x1 * @x1 + 2.0);

        SET @v = 1000.0 * (@R * @R * @R / @tanA) * (@g0 - @g1);
    END

    -- Correccion 4: factor de ajuste empirico "Carrillo ajustado"
    DECLARE @factor float =
        (SELECT TOP 1 n_factor
         FROM dbo.Ast_TankVolumeFactor
         WHERE @lvl >= n_levelMin AND @lvl <= n_levelMax);

    SET @v = @v * (1.0 + ISNULL(@factor, 0));

    IF @v < 0 SET @v = 0;

    RETURN CAST(ROUND(@v, 2) AS numeric(12,2));
END
GO

-- =============================================================================
-- 8. VISTAS (NUEVAS / MODIFICADAS)
-- =============================================================================

-- [NUEVO] VISTA: vw_Ast_FuelLevelByStation
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelLevelByStation]
AS
SELECT
    RTRIM(fs.[id_fuelingStation])                                        AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    CASE RTRIM(fs.[c_FuelType])
        WHEN 'D' THEN 'Diesel'
        WHEN 'G' THEN 'Gasolina'
        ELSE RTRIM(fs.[c_FuelType])
    END                                                                  AS [FuelType],
    fs.[n_capacity]                                                      AS [Capacity],
    fs.[n_level]                                                         AS [Level],
    CAST(fs.[n_level] * 100.0 / NULLIF(fs.[n_capacity], 0) AS numeric(5, 1)) AS [LevelPercent],
    fs.[n_capacity] - fs.[n_level]                                       AS [AvailableSpace],
    fs.[n_counter]                                                       AS [Counter],
    fs.[n_levelLiters]                                                   AS [LevelLiters],
    RTRIM(fs.[id_unit])                                                  AS [IdUnit],
    RTRIM(unidad.[v_nameUnit])                                           AS [UnitName],
    fs.[c_active]                                                        AS [Active]
FROM [dbo].[Ast_FuelingStation] AS fs
LEFT JOIN [dbo].[Pack_Unit] AS unidad
    ON unidad.[id_unit] = fs.[id_unit];
GO

-- [NUEVO] VISTA: vw_Ast_FuelLoadsByDriverDaily
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelLoadsByDriverDaily]
AS
SELECT
    RTRIM(fr.[id_employee])                                              AS [IdDriver],
    RTRIM(fr.[c_driverType])                                             AS [DriverTypeCode],
    CASE RTRIM(fr.[c_driverType])
        WHEN 'I' THEN 'Interno'
        WHEN 'E' THEN 'Externo'
        ELSE RTRIM(fr.[c_driverType])
    END                                                                  AS [DriverType],
    CASE RTRIM(fr.[c_driverType])
        WHEN 'E' THEN LTRIM(RTRIM(CONCAT(chofExt.[v_nameDriver], ' ', chofExt.[v_lastNameDriver])))
        ELSE LTRIM(RTRIM(CONCAT(emp.[v_name], ' ', emp.[v_lastNamePat], ' ', emp.[v_lastNameMat])))
    END                                                                  AS [DriverName],
    apodo.[v_nickname]                                                   AS [DriverNickname],
    CAST(fr.[d_record] AS date)                                          AS [RecordDay],
    COUNT(*)                                                             AS [Loads],
    SUM(fr.[n_quantity])                                                 AS [TotalLiters]
FROM [dbo].[Ast_FuelingRecord] AS fr
LEFT JOIN [dbo].[Nom_Employees] AS emp
    ON emp.[id_employee] = RTRIM(fr.[id_employee])
   AND RTRIM(fr.[c_driverType]) <> 'E'
LEFT JOIN [dbo].[Pack_Driver] AS chofExt
    ON chofExt.[id_driver] = RTRIM(fr.[id_employee])
   AND RTRIM(fr.[c_driverType]) = 'E'
LEFT JOIN [dbo].[Ast_DriverNickname] AS apodo
    ON apodo.[id_driver] = RTRIM(fr.[id_employee])
   AND apodo.[c_driverType] = RTRIM(fr.[c_driverType])
WHERE fr.[c_active] = '1'
GROUP BY
    RTRIM(fr.[id_employee]),
    RTRIM(fr.[c_driverType]),
    CASE RTRIM(fr.[c_driverType])
        WHEN 'I' THEN 'Interno'
        WHEN 'E' THEN 'Externo'
        ELSE RTRIM(fr.[c_driverType])
    END,
    CASE RTRIM(fr.[c_driverType])
        WHEN 'E' THEN LTRIM(RTRIM(CONCAT(chofExt.[v_nameDriver], ' ', chofExt.[v_lastNameDriver])))
        ELSE LTRIM(RTRIM(CONCAT(emp.[v_name], ' ', emp.[v_lastNamePat], ' ', emp.[v_lastNameMat])))
    END,
    apodo.[v_nickname],
    CAST(fr.[d_record] AS date);
GO

-- [NUEVO] VISTA: vw_Ast_FuelLoadsByStationDaily
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelLoadsByStationDaily]
AS
SELECT
    RTRIM(inv.[id_fuelingStation])                                       AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    CAST(fr.[d_record] AS date)                                          AS [RecordDay],
    COUNT(*)                                                             AS [Loads],
    SUM(fr.[n_quantity])                                                 AS [TotalLiters]
FROM [dbo].[Ast_FuelingRecord] AS fr
INNER JOIN [dbo].[Ast_FuelingInvoiceRecord] AS inv
    ON inv.[id_fuelingStationInvoice] = fr.[id_fuelingStationInvoice]
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = inv.[id_fuelingStation]
WHERE fr.[c_active] = '1'
GROUP BY
    RTRIM(inv.[id_fuelingStation]),
    RTRIM(fs.[v_nameFuelingStation]),
    CAST(fr.[d_record] AS date);
GO

-- [NUEVO] VISTA: vw_Ast_FuelLoadsByVehicleDaily
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelLoadsByVehicleDaily]
AS
SELECT
    RTRIM(fr.[id_vehicle])                                               AS [IdVehicleRaw],
    fr.[id_vehicleInt]                                                   AS [IdVehicle],
    fr.[id_truck]                                                        AS [IdTruck],
    fr.[id_freightContainer]                                             AS [IdFreightContainer],
    CASE
        WHEN fr.[id_vehicleInt] IS NOT NULL       THEN 'Interno'
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque'
        ELSE 'Sin resolver'
    END                                                                  AS [VehicleOrigin],
    CASE
        WHEN v.[id_vehicle] IS NOT NULL           THEN RTRIM(vt.[v_nameVehicleType])
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque externo'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque externo'
    END                                                                  AS [VehicleType],
    CASE
        WHEN v.[id_vehicle] IS NOT NULL
            THEN CONCAT(RTRIM(vt.[v_prefix]), '-', RTRIM(v.[v_ecoNumber]))
        WHEN camion.[id_truck] IS NOT NULL        THEN RTRIM(camion.[v_ecoNumber])
        WHEN remolque.[id_freightContainer] IS NOT NULL THEN RTRIM(remolque.[v_ecoNumber])
        ELSE RTRIM(fr.[id_vehicle])
    END                                                                  AS [VehicleCode],
    CAST(fr.[d_record] AS date)                                          AS [RecordDay],
    COUNT(*)                                                             AS [Loads],
    SUM(fr.[n_quantity])                                                 AS [TotalLiters],
    MAX(fr.[n_vehicleOdometer])                                          AS [LastOdometer]
FROM [dbo].[Ast_FuelingRecord] AS fr
LEFT JOIN [dbo].[Ast_Vehicle] AS v
    ON v.[id_vehicle] = fr.[id_vehicleInt]
LEFT JOIN [dbo].[Ast_VehicleType] AS vt
    ON vt.[id_vehicleType] = v.[id_vehicleType]
LEFT JOIN [dbo].[Pack_Truck] AS camion
    ON camion.[id_truck] = fr.[id_truck]
LEFT JOIN [dbo].[Pack_FreightContainer] AS remolque
    ON remolque.[id_freightContainer] = fr.[id_freightContainer]
WHERE fr.[c_active] = '1'
GROUP BY
    RTRIM(fr.[id_vehicle]),
    fr.[id_vehicleInt],
    fr.[id_truck],
    fr.[id_freightContainer],
    CASE
        WHEN fr.[id_vehicleInt] IS NOT NULL       THEN 'Interno'
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque'
        ELSE 'Sin resolver'
    END,
    CASE
        WHEN v.[id_vehicle] IS NOT NULL           THEN RTRIM(vt.[v_nameVehicleType])
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque externo'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque externo'
    END,
    CASE
        WHEN v.[id_vehicle] IS NOT NULL
            THEN CONCAT(RTRIM(vt.[v_prefix]), '-', RTRIM(v.[v_ecoNumber]))
        WHEN camion.[id_truck] IS NOT NULL        THEN RTRIM(camion.[v_ecoNumber])
        WHEN remolque.[id_freightContainer] IS NOT NULL THEN RTRIM(remolque.[v_ecoNumber])
        ELSE RTRIM(fr.[id_vehicle])
    END,
    CAST(fr.[d_record] AS date);
GO

-- [NUEVO] VISTA: vw_Ast_FuelingInvoiceRecord
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelingInvoiceRecord]
AS
SELECT
    RTRIM(inv.[id_fuelingStationInvoice])                                AS [IdFuelingStationInvoice],
    RTRIM(inv.[id_fuelingStation])                                       AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    RTRIM(inv.[c_turn])                                                  AS [Turn],
    inv.[d_recordDay]                                                    AS [RecordDay],
    inv.[d_recordHourStart]                                              AS [HourStart],
    inv.[d_recordHourFinal]                                              AS [HourFinal],
    RTRIM(inv.[id_employee])                                             AS [IdEmployee],
    LTRIM(RTRIM(CONCAT(emp.[v_name], ' ', emp.[v_lastNamePat], ' ', emp.[v_lastNameMat]))) AS [EmployeeName],
    apodo.[v_nickname]                                                   AS [EmployeeNickname],
    inv.[n_levelStart]                                                   AS [LevelStart],
    inv.[n_levelFinal]                                                   AS [LevelFinal],
    inv.[n_counterStart]                                                 AS [CounterStart],
    inv.[n_counterFinal]                                                 AS [CounterFinal],
    inv.[n_totalDispensed]                                               AS [TotalDispensed],
    RTRIM(inv.[c_status])                                                AS [StatusCode],
    CASE RTRIM(inv.[c_status])
        WHEN 'O' THEN 'Abierto'
        WHEN 'C' THEN 'Cerrado'
        ELSE RTRIM(inv.[c_status])
    END                                                                  AS [Status],
    inv.[c_active]                                                       AS [Active],
    inv.[userCreate]                                                     AS [UserCreate],
    inv.[d_create]                                                       AS [DateCreate]
FROM [dbo].[Ast_FuelingInvoiceRecord] AS inv
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = inv.[id_fuelingStation]
LEFT JOIN [dbo].[Nom_Employees] AS emp
    ON emp.[id_employee] = RTRIM(inv.[id_employee])
LEFT JOIN [dbo].[Ast_DriverNickname] AS apodo
    ON apodo.[id_driver] = RTRIM(inv.[id_employee])
   AND apodo.[c_driverType] = 'I';
GO

-- [NUEVO] VISTA: vw_Ast_FuelingRecordDetail
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelingRecordDetail]
AS
SELECT
    RTRIM(fr.[id_dieselRecord])                                          AS [IdDieselRecord],
    RTRIM(fr.[id_fuelingStationInvoice])                                 AS [IdFuelingStationInvoice],
    RTRIM(inv.[id_fuelingStation])                                       AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    RTRIM(inv.[c_turn])                                                  AS [Turn],
    fr.[d_record]                                                        AS [RecordDate],
    CAST(fr.[d_record] AS date)                                          AS [RecordDay],
    -- Vehículo: una columna por origen (ver Ast_FuelingRecord_VehicleOrigin.sql)
    RTRIM(fr.[id_vehicle])                                               AS [IdVehicleRaw],
    fr.[id_vehicleInt]                                                   AS [IdVehicle],
    fr.[id_truck]                                                        AS [IdTruck],
    fr.[id_freightContainer]                                             AS [IdFreightContainer],
    CASE
        WHEN fr.[id_vehicleInt] IS NOT NULL       THEN 'Interno'
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque'
        ELSE 'Sin resolver'
    END                                                                  AS [VehicleOrigin],
    CASE
        WHEN v.[id_vehicle] IS NOT NULL           THEN RTRIM(vt.[v_nameVehicleType])
        WHEN fr.[id_truck] IS NOT NULL            THEN 'Troque externo'
        WHEN fr.[id_freightContainer] IS NOT NULL THEN 'Remolque externo'
    END                                                                  AS [VehicleType],
    CASE
        WHEN v.[id_vehicle] IS NOT NULL           THEN RTRIM(v.[v_ecoNumber])
        WHEN camion.[id_truck] IS NOT NULL        THEN RTRIM(camion.[v_ecoNumber])
        WHEN remolque.[id_freightContainer] IS NOT NULL THEN RTRIM(remolque.[v_ecoNumber])
    END                                                                  AS [EcoNumber],
    CASE
        WHEN v.[id_vehicle] IS NOT NULL
            THEN CONCAT(RTRIM(vt.[v_prefix]), '-', RTRIM(v.[v_ecoNumber]))
        WHEN camion.[id_truck] IS NOT NULL        THEN RTRIM(camion.[v_ecoNumber])
        WHEN remolque.[id_freightContainer] IS NOT NULL THEN RTRIM(remolque.[v_ecoNumber])
        ELSE RTRIM(fr.[id_vehicle])
    END                                                                  AS [VehicleCode],
    fr.[n_vehicleOdometer]                                               AS [VehicleOdometer],
    fr.[n_quantity]                                                      AS [Quantity],
    -- Chofer: interno (Nom_Employees) o externo (Pack_Driver)
    RTRIM(fr.[id_employee])                                              AS [IdDriver],
    RTRIM(fr.[c_driverType])                                             AS [DriverTypeCode],
    CASE RTRIM(fr.[c_driverType])
        WHEN 'I' THEN 'Interno'
        WHEN 'E' THEN 'Externo'
        ELSE RTRIM(fr.[c_driverType])
    END                                                                  AS [DriverType],
    CASE RTRIM(fr.[c_driverType])
        WHEN 'E' THEN LTRIM(RTRIM(CONCAT(chofExt.[v_nameDriver], ' ', chofExt.[v_lastNameDriver])))
        ELSE LTRIM(RTRIM(CONCAT(emp.[v_name], ' ', emp.[v_lastNamePat], ' ', emp.[v_lastNameMat])))
    END                                                                  AS [DriverName],
    apodo.[v_nickname]                                                   AS [DriverNickname],
    fr.[v_procurerCode]                                                  AS [ProcurerCode],
    fr.[v_signatureFile]                                                 AS [SignatureFile],
    fr.[c_active]                                                        AS [Active],
    fr.[userCreate]                                                      AS [UserCreate],
    fr.[d_create]                                                        AS [DateCreate]
FROM [dbo].[Ast_FuelingRecord] AS fr
INNER JOIN [dbo].[Ast_FuelingInvoiceRecord] AS inv
    ON inv.[id_fuelingStationInvoice] = fr.[id_fuelingStationInvoice]
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = inv.[id_fuelingStation]
LEFT JOIN [dbo].[Ast_Vehicle] AS v
    ON v.[id_vehicle] = fr.[id_vehicleInt]
LEFT JOIN [dbo].[Ast_VehicleType] AS vt
    ON vt.[id_vehicleType] = v.[id_vehicleType]
LEFT JOIN [dbo].[Pack_Truck] AS camion
    ON camion.[id_truck] = fr.[id_truck]
LEFT JOIN [dbo].[Pack_FreightContainer] AS remolque
    ON remolque.[id_freightContainer] = fr.[id_freightContainer]
LEFT JOIN [dbo].[Nom_Employees] AS emp
    ON emp.[id_employee] = RTRIM(fr.[id_employee])
   AND RTRIM(fr.[c_driverType]) <> 'E'
LEFT JOIN [dbo].[Pack_Driver] AS chofExt
    ON chofExt.[id_driver] = RTRIM(fr.[id_employee])
   AND RTRIM(fr.[c_driverType]) = 'E'
LEFT JOIN [dbo].[Ast_DriverNickname] AS apodo
    ON apodo.[id_driver] = RTRIM(fr.[id_employee])
   AND apodo.[c_driverType] = RTRIM(fr.[c_driverType]);
GO

-- [NUEVO] VISTA: vw_Ast_FuelingShiftReconciliation
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelingShiftReconciliation]
AS
SELECT
    RTRIM(inv.[id_fuelingStationInvoice])                                AS [IdFuelingStationInvoice],
    RTRIM(inv.[id_fuelingStation])                                       AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    RTRIM(inv.[c_turn])                                                  AS [Turn],
    CAST(inv.[d_recordDay] AS date)                                      AS [RecordDay],
    inv.[n_counterStart]                                                 AS [CounterStart],
    inv.[n_counterFinal]                                                 AS [CounterFinal],
    inv.[n_counterFinal] - inv.[n_counterStart]                          AS [CounterDispensed],
    inv.[n_totalDispensed]                                               AS [TotalDispensed],
    ISNULL(despachos.[Loads], 0)                                         AS [Loads],
    ISNULL(despachos.[SumQuantity], 0)                                   AS [SumDispatches],
    (inv.[n_counterFinal] - inv.[n_counterStart]) - ISNULL(despachos.[SumQuantity], 0) AS [Difference],
    RTRIM(inv.[c_status])                                                AS [StatusCode],
    inv.[c_active]                                                       AS [Active]
FROM [dbo].[Ast_FuelingInvoiceRecord] AS inv
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = inv.[id_fuelingStation]
OUTER APPLY (
    SELECT COUNT(*) AS [Loads], SUM(fr.[n_quantity]) AS [SumQuantity]
    FROM [dbo].[Ast_FuelingRecord] AS fr
    WHERE fr.[id_fuelingStationInvoice] = inv.[id_fuelingStationInvoice]
      AND fr.[c_active] = '1'
) AS despachos;
GO

-- [NUEVO] VISTA: vw_Ast_FuelingStationCat
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_FuelingStationCat]
AS
SELECT
    RTRIM(fs.[id_fuelingStation])                                        AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [NameFuelingStation],
    RTRIM(fs.[v_dimfuelingStation])                                      AS [DimFuelingStation],
    fs.[n_capacity]                                                      AS [Capacity],
    RTRIM(fs.[c_FuelType])                                               AS [FuelTypeCode],
    CASE RTRIM(fs.[c_FuelType])
        WHEN 'D' THEN 'Diesel'
        WHEN 'G' THEN 'Gasolina'
        ELSE RTRIM(fs.[c_FuelType])
    END                                                                  AS [FuelType],
    fs.[n_level]                                                         AS [Level],
    fs.[n_counter]                                                       AS [Counter],
    fs.[n_levelLiters]                                                   AS [LevelLiters],
    RTRIM(fs.[id_unit])                                                  AS [IdUnit],
    RTRIM(unidad.[v_nameUnit])                                           AS [UnitName],
    fs.[v_observations]                                                  AS [Observations],
    fs.[c_active]                                                        AS [Active]
FROM [dbo].[Ast_FuelingStation] AS fs
LEFT JOIN [dbo].[Pack_Unit] AS unidad
    ON unidad.[id_unit] = fs.[id_unit];
GO

-- [NUEVO] VISTA: vw_Ast_TankRefill
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_TankRefill]
AS
SELECT
    RTRIM(tr.[id_tankRefill])                                            AS [IdTankRefill],
    RTRIM(tr.[id_fuelingStation])                                        AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    tr.[d_record]                                                        AS [RecordDate],
    RTRIM(tr.[v_supplier])                                               AS [Supplier],
    RTRIM(tr.[id_employee])                                              AS [IdEmployee],
    LTRIM(RTRIM(CONCAT(emp.[v_name], ' ', emp.[v_lastNamePat], ' ', emp.[v_lastNameMat]))) AS [EmployeeName],
    -- Nivel medido en cm y litros equivalentes (formula del tanque, trigger).
    tr.[n_levelBefore]                                                   AS [LevelBefore],
    tr.[n_levelAfter]                                                    AS [LevelAfter],
    tr.[n_litersBefore]                                                  AS [LitersBefore],
    tr.[n_litersAfter]                                                   AS [LitersAfter],
    -- Litros que entraron segun la formula: nivel despues menos nivel antes.
    tr.[n_litersMeasured]                                                AS [LitersCalculated],
    -- Litros capturados a mano (lo que reporta el proveedor).
    tr.[n_liters]                                                        AS [Liters],
    tr.[n_liters]                                                        AS [LitersManual],
    -- Positivo: lo manual supera a la formula (en contra).
    -- Negativo: la formula supera a lo manual (a favor).
    tr.[n_liters] - tr.[n_litersMeasured]                                AS [LitersDifference],
    tr.[n_counter]                                                       AS [Counter],
    tr.[c_active]                                                        AS [Active],
    tr.[userCreate]                                                      AS [UserCreate],
    tr.[d_create]                                                        AS [DateCreate]
FROM [dbo].[Ast_TankRefill] AS tr
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = tr.[id_fuelingStation]
LEFT JOIN [dbo].[Nom_Employees] AS emp
    ON emp.[id_employee] = RTRIM(tr.[id_employee]);
GO

-- [NUEVO] VISTA: vw_Ast_TankRefillBySupplierDaily
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_TankRefillBySupplierDaily]
AS
SELECT
    RTRIM(tr.[id_fuelingStation])                                        AS [IdFuelingStation],
    RTRIM(fs.[v_nameFuelingStation])                                     AS [FuelingStation],
    RTRIM(tr.[v_supplier])                                               AS [Supplier],
    CAST(tr.[d_record] AS date)                                          AS [RecordDay],
    COUNT(*)                                                             AS [Refills],
    SUM(tr.[n_liters])                                                   AS [TotalLiters]
FROM [dbo].[Ast_TankRefill] AS tr
INNER JOIN [dbo].[Ast_FuelingStation] AS fs
    ON fs.[id_fuelingStation] = tr.[id_fuelingStation]
WHERE tr.[c_active] = '1'
GROUP BY
    RTRIM(tr.[id_fuelingStation]),
    RTRIM(fs.[v_nameFuelingStation]),
    RTRIM(tr.[v_supplier]),
    CAST(tr.[d_record] AS date);
GO

-- [NUEVO] VISTA: vw_Ast_VehicleCat
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_VehicleCat]
AS
SELECT
    v.[id_vehicle]                                                       AS [IdVehicle],
    v.[id_vehicleType]                                                   AS [IdVehicleType],
    RTRIM(vt.[v_nameVehicleType])                                        AS [VehicleType],
    RTRIM(vt.[v_prefix])                                                 AS [Prefix],
    RTRIM(v.[v_ecoNumber])                                               AS [EcoNumber],
    CONCAT(RTRIM(vt.[v_prefix]), '-', RTRIM(v.[v_ecoNumber]))            AS [VehicleCode],
    v.[v_serialNumber]                                                   AS [SerialNumber],
    v.[v_plate]                                                          AS [Plate],
    v.[v_make]                                                           AS [Make],
    v.[v_model]                                                          AS [Model],
    RTRIM(v.[c_year])                                                    AS [Year],
    v.[v_vehicleDescription]                                             AS [VehicleDescription],
    v.[v_comments]                                                       AS [Comments],
    RTRIM(v.[id_grower])                                                 AS [IdGrower],
    v.[c_active]                                                         AS [Active]
FROM [dbo].[Ast_Vehicle] AS v
INNER JOIN [dbo].[Ast_VehicleType] AS vt
    ON vt.[id_vehicleType] = v.[id_vehicleType];
GO

-- [NUEVO] VISTA: vw_Ast_VehicleTypeCat
GO
CREATE OR ALTER VIEW [dbo].[vw_Ast_VehicleTypeCat]
AS
SELECT
    vt.[id_vehicleType]                                                  AS [IdVehicleType],
    RTRIM(vt.[v_nameVehicleType])                                        AS [NameVehicleType],
    RTRIM(vt.[v_prefix])                                                 AS [Prefix],
    vt.[v_implements]                                                    AS [Implements],
    RTRIM(vt.[c_meterType])                                              AS [MeterTypeCode],
    CASE RTRIM(vt.[c_meterType])
        WHEN 'K' THEN 'Kilometraje'
        WHEN 'H' THEN 'Horas'
        ELSE RTRIM(vt.[c_meterType])
    END                                                                  AS [MeterType],
    vt.[c_active]                                                        AS [Active]
FROM [dbo].[Ast_VehicleType] AS vt;
GO

-- [NUEVO] VISTA: vw_NominaImporteArea
-- Depende de AgroSmart_SanAndres; si no existe usa AgroSmart_SanAndresPruebas.
DECLARE @ext_db_vw_NominaImporteArea sysname = NULL;
IF DB_ID(N'AgroSmart_SanAndres') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomhojas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomhojas_temp') IS NOT NULL
    SET @ext_db_vw_NominaImporteArea = N'AgroSmart_SanAndres';
ELSE IF DB_ID(N'AgroSmart_SanAndresPruebas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomhojas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomhojas_temp') IS NOT NULL
    SET @ext_db_vw_NominaImporteArea = N'AgroSmart_SanAndresPruebas';

IF @ext_db_vw_NominaImporteArea IS NOT NULL
BEGIN
    DECLARE @sql_obj_vw_NominaImporteArea nvarchar(max) = N'CREATE OR ALTER VIEW [dbo].[vw_NominaImporteArea]
AS
WITH [hojas] AS (
    SELECT
        RTRIM(periodo.[id_period]) AS [IdPeriod],
        RTRIM(periodo.[c_sequence_per]) AS [Semana],
        RTRIM(h.[c_codigo_emp]) AS [IdEmployee],
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'        CAST(ISNULL(h.[n_importe_hoj], 0) AS decimal(18, 4)) AS [Importe]
    FROM [__AGROSMART_DB__].[dbo].[nomhojas] AS h
    INNER JOIN [dbo].[Payroll_AttendancePeriod] AS periodo
        ON RTRIM(periodo.[c_sequence_per]) = RTRIM(h.[c_semana_cpn])
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'       AND CAST(h.[d_fecha_cpn] AS date) >= CAST(periodo.[d_startDate_per] AS date)
       AND CAST(h.[d_fecha_cpn] AS date) <= CAST(periodo.[d_endDate_per] AS date)
    INNER JOIN [dbo].[Nom_AgriculturalCycle] AS ciclo
        ON ciclo.[c_activo_tem] = ''1''
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'       AND ciclo.[c_codigo_tem] = periodo.[id_period]
    WHERE h.[c_activo_hoj] = ''1''

    UNION ALL

    SELECT
        RTRIM(periodo.[id_period]) AS [IdPeriod],
        RTRIM(periodo.[c_sequence_per]) AS [Semana],
        RTRIM(h.[c_codigo_emp]) AS [IdEmployee],
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'        CAST(ISNULL(h.[n_importe_hoj], 0) AS decimal(18, 4)) AS [Importe]
    FROM [__AGROSMART_DB__].[dbo].[nomhojas_temp] AS h
    INNER JOIN [dbo].[Payroll_AttendancePeriod] AS periodo
        ON periodo.[id_period] = h.[c_codigo_tem]
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'       AND RTRIM(periodo.[c_sequence_per]) = RTRIM(h.[c_semana_cpn])
       AND CAST(h.[d_fecha_cpn] AS date) >= CAST(periodo.[d_startDate_per] AS date)
       AND CAST(h.[d_fecha_cpn] AS date) <= CAST(periodo.[d_endDate_per] AS date)
    WHERE h.[c_activo_hoj] = ''1''
),
[importe] AS (
    SELECT
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'        [IdPeriod],
        [Semana],
        [IdEmployee],
        SUM([Importe]) AS [Importe],
        COUNT(*) AS [Dias]
    FROM [hojas]
    GROUP BY [IdPeriod], [Semana], [IdEmployee]
),
[lista] AS (
    SELECT
        RTRIM(periodo.[id_period]) AS [IdPeriod],
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'        RTRIM(periodo.[c_sequence_per]) AS [Semana],
        RTRIM(a.[id_employee]) AS [IdEmployee],
        RTRIM(a.[id_workGroup]) AS [IdWorkGroup],
        ROW_NUMBER() OVER (
            PARTITION BY RTRIM(periodo.[id_period]), RTRIM(periodo.[c_sequence_per]), RTRIM(a.[id_employee])
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'            ORDER BY RTRIM(a.[id_workGroup])
        ) AS [rn]
    FROM [dbo].[Nom_EmployeeAttendenceList] AS a
    INNER JOIN [dbo].[Payroll_AttendancePeriod] AS periodo
        ON RTRIM(periodo.[c_sequence_per]) = RTRIM(a.[c_sequence_per])
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'       AND CAST(periodo.[d_startDate_per] AS date) = CAST(a.[d_startDate_per] AS date)
       AND CAST(periodo.[d_endDate_per] AS date) = CAST(a.[d_endDate_per] AS date)
)
SELECT
    i.[IdPeriod],
    i.[Semana],
    ISNULL(NULLIF(RTRIM(dep.[c_name]), ''''), N''Sin área'') AS [Area],
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'    CAST(SUM(i.[Importe]) AS decimal(18, 4)) AS [Importe],
    SUM(i.[Dias]) AS [Dias],
    COUNT(*) AS [Trabajadores]
FROM [importe] AS i
LEFT JOIN [lista] AS l
    ON l.[IdPeriod] = i.[IdPeriod]
   AND l.[Semana] = i.[Semana]
   AND l.[IdEmployee] = i.[IdEmployee]
   AND l.[rn] = 1
';
    SET @sql_obj_vw_NominaImporteArea = @sql_obj_vw_NominaImporteArea + N'LEFT JOIN [dbo].[Nom_WorkGroup] AS wg
    ON RTRIM(wg.[id_workGroup]) = l.[IdWorkGroup]
LEFT JOIN [dbo].[Cat_Departament] AS dep
    ON dep.[id_department] = wg.[id_department]
GROUP BY
    i.[IdPeriod],
    i.[Semana],
    ISNULL(NULLIF(RTRIM(dep.[c_name]), ''''), N''Sin área'');
';
    SET @sql_obj_vw_NominaImporteArea = REPLACE(@sql_obj_vw_NominaImporteArea, N'__AGROSMART_DB__', @ext_db_vw_NominaImporteArea);
    EXEC(@sql_obj_vw_NominaImporteArea);
END
ELSE
BEGIN
    PRINT N'AVISO: no se creo/actualizo VISTA vw_NominaImporteArea porque faltan objetos (nomhojas, nomhojas_temp) en AgroSmart_SanAndres y AgroSmart_SanAndresPruebas.';
END
GO

-- [MODIFICADO] VISTA: vw_Employees_Info
GO
CREATE OR ALTER VIEW [dbo].[vw_Employees_Info] AS
SELECT
    e.[id_employee],
    LTRIM(RTRIM(ISNULL(e.[v_name], '') + ' ' + ISNULL(e.[v_lastNamePat], '') + ' ' + ISNULL(e.[v_lastNameMat], '') )) AS [Nombre], -- Nombre completo
    DATEDIFF(YEAR, e.d_dateBirth, GETDATE()) - IIF(DATEADD(YEAR, DATEDIFF(YEAR, e.d_dateBirth, GETDATE()), e.d_dateBirth) > GETDATE(), 1, 0) AS [Edad], --Edad
    e.[d_dateBirth] AS [Nacimiento],    -- Nacimiento
    e.[v_stateName] AS [Estado],        -- Estado
    e.[v_curp] AS [CURP],               -- CURP
    e.[c_numimss] AS [NSS],             -- NSS
    e.[v_rfcEmp] AS [RFC],              -- RFC
    g.[v_regPat] AS [RPatronal],        -- Registro patronal
    g.[v_nameGrower] AS [Patron],       -- Patrón
    NULLIF(CONCAT_WS(' - ', pp.id_placePayment, pp.v_namePlace), '') AS [LugarDePago], --Lugar de pago
    c.[v_nameContractor] AS [Contratista],      -- Contratista
    e.[d_startDate] AS [Ingreso],               -- Ingreso
    e.[d_reentrydDate] AS [Reingreso],          -- Reingreso
    CuadrillaActual.[Cuadrilla] AS [Cuadrilla]  -- Cuadrilla (nombre)
FROM [dbo].[Nom_Employees] e
LEFT JOIN [dbo].[Nom_PlacePayment] pp
    ON pp.[id_placePayment] = e.[id_paymentPlace]
LEFT JOIN [dbo].[Pack_Grower] g
    ON g.[id_grower] = pp.[id_grower]
LEFT JOIN [dbo].[Pack_Contractor] c
    ON c.[id_contractor] = pp.[id_contractor]
OUTER APPLY
(   SELECT TOP 1
        COALESCE(
            wg_jue.[v_nameWorkGroup],
            wg_mie.[v_nameWorkGroup],
            wg_mar.[v_nameWorkGroup],
            wg_lun.[v_nameWorkGroup],
            wg_dom.[v_nameWorkGroup],
            wg_sab.[v_nameWorkGroup],
            wg_vie.[v_nameWorkGroup]
        ) AS [Cuadrilla]
    FROM [dbo].[Nom_EmployeeAttendanceWeekly] aw 
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_vie  ON wg_vie.[id_workGroup] = aw.[id_workGroup_vie]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_sab  ON wg_sab.[id_workGroup] = aw.[id_workGroup_sab]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_dom  ON wg_dom.[id_workGroup] = aw.[id_workGroup_dom]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_lun  ON wg_lun.[id_workGroup] = aw.[id_workGroup_lun]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_mar  ON wg_mar.[id_workGroup] = aw.[id_workGroup_mar]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_mie  ON wg_mie.[id_workGroup] = aw.[id_workGroup_mie]
        LEFT JOIN [dbo].[Nom_WorkGroup] wg_jue  ON wg_jue.[id_workGroup] = aw.[id_workGroup_jue]
    WHERE aw.[id_employee] = e.[id_employee]
    ORDER BY
        aw.[d_endDate_per] DESC,
        aw.[id_attendance] DESC
) AS CuadrillaActual;
GO

-- [MODIFICADO] VISTA: vw_Nom_EmployeeWorkGroupPair
GO
CREATE OR ALTER VIEW [dbo].[vw_Nom_EmployeeWorkGroupPair]
AS  
    SELECT
        BOX.id_number               AS NUMERO,
        pair.[n_pair_sort_order]    AS ORDEN_NUM, --PAREJA,
        pair.[n_pair_sort_order]    AS PAREJA,
        box.[id_employee]           AS CODIGO,
        emp.[v_lastNamePat]         AS [APELLIDO PAT],
        emp.[v_lastNameMat]         AS [APELLIDO MAT],
        emp.[v_name]                AS NOMBRE,
        emp.[id_paymentPlace]       AS LP,
        BOX.id_workGroup           AS [idWorkGroup],
        wgp.[v_nameWorkGroup]       AS CUADRILLA,
        wgp.id_contractor           AS [idContractor],
        con.v_nameContractor        AS CONTRATISTA,
        BOX.userCreate              AS [idUser],
        dpro.v_nameDinerProvider    AS COMEDOR,
        emp.[d_changeFoodServed]    AS [FECHA AJUSTE COMEDOR],
        emp.[c_numimss]             AS NSS,
        emp.[v_curp]                AS CURP,
        emp.[v_rfcEmp]              AS RFC,
        emp.[d_reentrydDate]        AS REINGRESO,
        est.c_clavealterna2_est     AS [ESTADO],
        emp.[c_gender]              AS GENERO,
        wgp.id_season              AS [idSeason]  
    FROM dbo.PayrollPack_BoxPerNumber box --REGISTRO DE CAJAS
    LEFT JOIN Nom_EmployeeWorkGroupPairDaily    pair ON pair.id_employee = box.id_employee AND pair.id_workGroup = box.id_workGroup AND pair.c_codigo_usu = box.userCreate --RELACION DE LISTADO DE NUMERO DE EMPLEADO POR ANORADOR - CON REGISTRO DE CAJAS
    LEFT JOIN [Nom_Employees]               emp ON emp.id_employee = box.id_employee
    LEFT JOIN [dbo].[Pack_WorkGroup]        wgp ON wgp.[id_workGroup] = BOX.[id_workGroup]
    LEFT JOIN dbo.Pack_Contractor           con ON con.id_contractor = wgp.id_contractor
    LEFT JOIN dbo.Nom_DinerProvider        dpro ON dpro.id_dinerProvider = emp.id_dinerProvider
    LEFT JOIN dbo.Info_EstadosMx            est ON est.c_stateCode = emp.c_stateCode
    GROUP BY --TODAS LAS FILAS
    BOX.id_number, BOX.id_employee, BOX.userCreate, pair.[n_pair_sort_order], emp.[v_lastNamePat], emp.[v_lastNameMat], emp.[v_name], emp.[id_paymentPlace], BOX.id_workGroup, wgp.[v_nameWorkGroup], wgp.id_contractor, con.v_nameContractor, BOX.userCreate, dpro.v_nameDinerProvider, emp.[d_changeFoodServed],emp.[c_numimss],emp.[v_curp],emp.[v_rfcEmp],emp.d_reentrydDate,est.c_clavealterna2_est,emp.[c_gender],wgp.id_season
GO

-- [MODIFICADO] VISTA: vw_NominaCostoLoteActividad
-- Depende de AgroSmart_SanAndres; si no existe usa AgroSmart_SanAndresPruebas.
DECLARE @ext_db_vw_NominaCostoLoteActividad sysname = NULL;
IF DB_ID(N'AgroSmart_SanAndres') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.coslote') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomcpnomina') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomcpnomina_temp') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomtabulador') IS NOT NULL
    SET @ext_db_vw_NominaCostoLoteActividad = N'AgroSmart_SanAndres';
ELSE IF DB_ID(N'AgroSmart_SanAndresPruebas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.coslote') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomcpnomina') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomcpnomina_temp') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomtabulador') IS NOT NULL
    SET @ext_db_vw_NominaCostoLoteActividad = N'AgroSmart_SanAndresPruebas';

IF @ext_db_vw_NominaCostoLoteActividad IS NOT NULL
BEGIN
    DECLARE @sql_obj_vw_NominaCostoLoteActividad nvarchar(max) = N'CREATE OR ALTER VIEW [dbo].[vw_NominaCostoLoteActividad]
AS
SELECT
    periodo.[id_period]                                                                        AS [IdPeriod],
    ciclo.[v_nombre_tem]                                                                       AS [Temporada],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    periodo.[c_sequence_per]                                                                   AS [Semana],
    CONCAT(
        CONVERT(varchar(10), CAST(periodo.[d_startDate_per] AS date), 23),
        ''---'',
        CONVERT(varchar(10), CAST(periodo.[d_endDate_per] AS date), 23)
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    )                                                                                          AS [Fechas],
    coslote.[c_codigo_lot]                                                                     AS [IdLot],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    coslote.[v_nombre_lot]                                                                     AS [Lote],
    tabulador.[c_codigo_tab]                                                                   AS [CodigoActividad],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    tabulador.[v_descripcion_tab]                                                              AS [Actividad],
    SUM(ISNULL(nomina.[n_totaltrabajador_cpn], 0))                                             AS [Jornales],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    SUM(nomina.[n_importe_cpn])                                                                AS [Importe]
FROM [__AGROSMART_DB__].[dbo].[nomcpnomina] AS nomina
INNER JOIN [dbo].[Nom_AgriculturalCycle] AS ciclo
    ON ciclo.[c_activo_tem] = ''1''
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'INNER JOIN [dbo].[Payroll_AttendancePeriod] AS periodo
    ON periodo.[id_period] = ciclo.[c_codigo_tem]
   AND periodo.[c_sequence_per] = nomina.[c_semana_cpn]
INNER JOIN [__AGROSMART_DB__].[dbo].[coslote] AS coslote
    ON coslote.[c_codigo_lot] = nomina.[c_codigo_lot]
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'INNER JOIN [__AGROSMART_DB__].[dbo].[nomtabulador] AS tabulador
    ON tabulador.[c_codigo_tab] = nomina.[c_codigo_tab]
WHERE nomina.[c_activo_cpn] = ''1''
GROUP BY
    periodo.[id_period],
    ciclo.[v_nombre_tem],
    periodo.[c_sequence_per],
    periodo.[d_startDate_per],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    periodo.[d_endDate_per],
    coslote.[c_codigo_lot],
    coslote.[v_nombre_lot],
    tabulador.[c_codigo_tab],
    tabulador.[v_descripcion_tab]

UNION ALL

SELECT
    periodo.[id_period]                                                                        AS [IdPeriod],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    ciclo.[v_nombre_tem]                                                                       AS [Temporada],
    periodo.[c_sequence_per]                                                                   AS [Semana],
    CONCAT(
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'        CONVERT(varchar(10), CAST(periodo.[d_startDate_per] AS date), 23),
        ''---'',
        CONVERT(varchar(10), CAST(periodo.[d_endDate_per] AS date), 23)
    )                                                                                          AS [Fechas],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    coslote.[c_codigo_lot]                                                                     AS [IdLot],
    coslote.[v_nombre_lot]                                                                     AS [Lote],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    tabulador.[c_codigo_tab]                                                                   AS [CodigoActividad],
    tabulador.[v_descripcion_tab]                                                              AS [Actividad],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    SUM(ISNULL(nomina.[n_totaltrabajador_cpn], 0))                                             AS [Jornales],
    SUM(nomina.[n_importe_cpn])                                                                AS [Importe]
FROM [__AGROSMART_DB__].[dbo].[nomcpnomina_temp] AS nomina
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'INNER JOIN [dbo].[Nom_AgriculturalCycle] AS ciclo
    ON ciclo.[c_codigo_tem] = nomina.[c_codigo_tem]
   AND ciclo.[c_activo_tem] <> ''1''
INNER JOIN [dbo].[Payroll_AttendancePeriod] AS periodo
    ON periodo.[id_period] = nomina.[c_codigo_tem]
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'   AND periodo.[c_sequence_per] = nomina.[c_semana_cpn]
INNER JOIN [__AGROSMART_DB__].[dbo].[coslote] AS coslote
    ON coslote.[c_codigo_lot] = nomina.[c_codigo_lot]
INNER JOIN [__AGROSMART_DB__].[dbo].[nomtabulador] AS tabulador
    ON tabulador.[c_codigo_tab] = nomina.[c_codigo_tab]
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'WHERE nomina.[c_activo_cpn] = ''1''
GROUP BY
    periodo.[id_period],
    ciclo.[v_nombre_tem],
    periodo.[c_sequence_per],
    periodo.[d_startDate_per],
    periodo.[d_endDate_per],
    coslote.[c_codigo_lot],
    coslote.[v_nombre_lot],
    tabulador.[c_codigo_tab],
';
    SET @sql_obj_vw_NominaCostoLoteActividad = @sql_obj_vw_NominaCostoLoteActividad + N'    tabulador.[v_descripcion_tab];
';
    SET @sql_obj_vw_NominaCostoLoteActividad = REPLACE(@sql_obj_vw_NominaCostoLoteActividad, N'__AGROSMART_DB__', @ext_db_vw_NominaCostoLoteActividad);
    EXEC(@sql_obj_vw_NominaCostoLoteActividad);
END
ELSE
BEGIN
    PRINT N'AVISO: no se creo/actualizo VISTA vw_NominaCostoLoteActividad porque faltan objetos (coslote, nomcpnomina, nomcpnomina_temp, nomtabulador) en AgroSmart_SanAndres y AgroSmart_SanAndresPruebas.';
END
GO

-- =============================================================================
-- 9. PROCEDIMIENTOS (NUEVOS / MODIFICADOS)
-- =============================================================================

-- [NUEVO] PROCEDIMIENTO: sp_GetEstadoDeCuadrillas
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_GetEstadoDeCuadrillas]
    @sequencePer CHAR(2),
    @fechaInicio DATE,
    @fechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @hoy DATE = CAST(GETDATE() AS DATE);

    ;WITH Dias AS
    (
        SELECT @fechaInicio AS d_fecha

        UNION ALL

        SELECT DATEADD(DAY, 1, d_fecha)
        FROM Dias
        WHERE d_fecha < @fechaFin
    ),
    ListaEmpleados AS
    (
        SELECT DISTINCT
            L.id_employee,
            L.id_workGroup,
            L.id_period,
            L.c_sequence_per,
            L.d_startDate_per,
            L.d_endDate_per
        FROM dbo.Nom_EmployeeAttendenceList L
        WHERE L.c_sequence_per = @sequencePer
          AND L.d_startDate_per = @fechaInicio
          AND L.d_endDate_per = @fechaFin
    ),
    EmpleadosDia AS
    (
        SELECT
            L.id_employee,
            L.id_workGroup,
            D.d_fecha,

            CASE DATEDIFF(DAY, A.d_startDate_per, D.d_fecha)
                WHEN 0 THEN 'VIE'
                WHEN 1 THEN 'SAB'
                WHEN 2 THEN 'DOM'
                WHEN 3 THEN 'LUN'
                WHEN 4 THEN 'MAR'
                WHEN 5 THEN 'MIE'
                WHEN 6 THEN 'JUE'
            END AS dia,

            CASE DATEDIFF(DAY, A.d_startDate_per, D.d_fecha)
                WHEN 0 THEN NULLIF(LTRIM(RTRIM(A.c_vie)), '')
                WHEN 1 THEN NULLIF(LTRIM(RTRIM(A.c_sab)), '')
                WHEN 2 THEN NULLIF(LTRIM(RTRIM(A.c_dom)), '')
                WHEN 3 THEN NULLIF(LTRIM(RTRIM(A.c_lun)), '')
                WHEN 4 THEN NULLIF(LTRIM(RTRIM(A.c_mar)), '')
                WHEN 5 THEN NULLIF(LTRIM(RTRIM(A.c_mie)), '')
                WHEN 6 THEN NULLIF(LTRIM(RTRIM(A.c_jue)), '')
            END AS marca,

            CASE DATEDIFF(DAY, A.d_startDate_per, D.d_fecha)
                WHEN 0 THEN A.id_activity_vie
                WHEN 1 THEN A.id_activity_sab
                WHEN 2 THEN A.id_activity_dom
                WHEN 3 THEN A.id_activity_lun
                WHEN 4 THEN A.id_activity_mar
                WHEN 5 THEN A.id_activity_mie
                WHEN 6 THEN A.id_activity_jue
            END AS id_activity,

            CASE DATEDIFF(DAY, A.d_startDate_per, D.d_fecha)
                WHEN 0 THEN A.id_lot_vie
                WHEN 1 THEN A.id_lot_sab
                WHEN 2 THEN A.id_lot_dom
                WHEN 3 THEN A.id_lot_lun
                WHEN 4 THEN A.id_lot_mar
                WHEN 5 THEN A.id_lot_mie
                WHEN 6 THEN A.id_lot_jue
            END AS id_lot,

            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM dbo.Nom_Attendance_AS I
                    INNER JOIN dbo.Nom_AttendanceType T
                        ON T.id_attendanceType = I.id_attendanceType
                    WHERE I.id_employee = L.id_employee
                      AND I.d_attendance >= D.d_fecha
                      AND I.d_attendance < DATEADD(DAY, 1, D.d_fecha)
                      AND T.c_active = 1
                )
                THEN 1
                ELSE 0
            END AS TieneIncidencia

        FROM ListaEmpleados L
        CROSS JOIN Dias D

        LEFT JOIN dbo.Nom_EmployeeAttendanceWeekly A
            ON A.id_employee = L.id_employee
           AND A.c_sequence_per = L.c_sequence_per
           AND A.d_startDate_per = L.d_startDate_per
           AND A.d_startDate_per <= D.d_fecha
           AND A.d_endDate_per >= D.d_fecha
    ),
    Revision AS
    (
        SELECT
            W.id_workGroup,
            W.c_order,
            W.v_nameWorkGroup,
            D.d_fecha,

            COUNT(E.id_employee) AS TotalEmpleados,

            SUM(
                CASE
                    WHEN E.marca IN ('0', '1')
                    THEN 1 ELSE 0
                END
            ) AS TotalConMarca,

            SUM(
                CASE
                    WHEN COALESCE(E.marca, '2') = '2'
                         AND E.TieneIncidencia = 0
                    THEN 1 ELSE 0
                END
            ) AS TotalDosSinIncidencia,

            SUM(
                CASE
                    WHEN E.marca IN ('0', '1')
                         AND
                         (
                             NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_activity)
                             )), '') IS NULL
                             OR
                             NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_lot)
                             )), '') IS NULL
                         )
                    THEN 1 ELSE 0
                END
            ) AS TotalFaltanDatos,

            STRING_AGG(
                CAST(
                    CASE
                        WHEN COALESCE(E.marca, '2') = '2'
                             AND E.TieneIncidencia = 0
                        THEN CONCAT(
                            'Empleado ',
                            LTRIM(RTRIM(
                                CONVERT(VARCHAR(20), E.id_employee)
                            )),
                            ': falta capturar asistencia o falta.'
                        )

                        WHEN E.marca IN ('0', '1')
                             AND NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_activity)
                             )), '') IS NULL
                             AND NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_lot)
                             )), '') IS NULL
                        THEN CONCAT(
                            'Empleado ',
                            LTRIM(RTRIM(
                                CONVERT(VARCHAR(20), E.id_employee)
                            )),
                            ': falta actividad y lote.'
                        )

                        WHEN E.marca IN ('0', '1')
                             AND NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_activity)
                             )), '') IS NULL
                        THEN CONCAT(
                            'Empleado ',
                            LTRIM(RTRIM(
                                CONVERT(VARCHAR(20), E.id_employee)
                            )),
                            ': falta actividad.'
                        )

                        WHEN E.marca IN ('0', '1')
                             AND NULLIF(LTRIM(RTRIM(
                                 CONVERT(VARCHAR(50), E.id_lot)
                             )), '') IS NULL
                        THEN CONCAT(
                            'Empleado ',
                            LTRIM(RTRIM(
                                CONVERT(VARCHAR(20), E.id_employee)
                            )),
                            ': falta lote.'
                        )
                    END AS NVARCHAR(MAX)
                ),
                CHAR(13) + CHAR(10)
            ) AS Observaciones

        FROM dbo.Nom_WorkGroup W
        CROSS JOIN Dias D

        LEFT JOIN EmpleadosDia E
            ON E.id_workGroup = W.id_workGroup
           AND E.d_fecha = D.d_fecha

        WHERE W.c_active = 1

        GROUP BY
            W.id_workGroup,
            W.c_order,
            W.v_nameWorkGroup,
            D.d_fecha
    )

    SELECT
        R.id_workGroup,
        R.c_order,
        R.v_nameWorkGroup,
        R.d_fecha,
        N.c_notas AS c_notas,

        CASE DATEPART(WEEKDAY, R.d_fecha)
            WHEN 1 THEN 'DOM'
            WHEN 2 THEN 'LUN'
            WHEN 3 THEN 'MAR'
            WHEN 4 THEN 'MIE'
            WHEN 5 THEN 'JUE'
            WHEN 6 THEN 'VIE'
            WHEN 7 THEN 'SAB'
        END AS dia,

        CASE
            -- Prioridad al estado terminado manualmente
            WHEN N.id_Status = 'TER'
                THEN 'TERMINADA'

            WHEN R.d_fecha > @hoy
                THEN NULL

            WHEN R.TotalEmpleados = 0
                THEN NULL

            WHEN R.TotalConMarca = 0
                THEN NULL

            WHEN R.TotalDosSinIncidencia > 0
              OR R.TotalFaltanDatos > 0
                THEN 'EN PROCESO'

            ELSE 'TERMINADA'
        END AS Estado,

        CASE
            WHEN N.id_Status = 'TER'
                THEN 'Terminada manualmente.'

            WHEN R.d_fecha > @hoy
                THEN NULL

            WHEN R.TotalEmpleados = 0
                THEN NULL

            WHEN R.TotalConMarca = 0
                THEN NULL

            WHEN R.TotalDosSinIncidencia > 0
              OR R.TotalFaltanDatos > 0
                THEN R.Observaciones

            ELSE 'Todos los empleados tienen sus datos completos.'
        END AS Observaciones

    FROM Revision R

    OUTER APPLY
    (
        SELECT TOP (1)
            S.id_Status,
            S.c_notas
        FROM dbo.Nom_WorkGroupStatus S
        WHERE S.id_workGroup = R.id_workGroup
          AND S.c_sequence_per = @sequencePer
          AND S.d_startDate_per = @fechaInicio
          AND S.d_endDate_per = @fechaFin
          AND S.d_fecha = R.d_fecha
        ORDER BY
            CASE WHEN S.id_Status = 'TER' THEN 0 ELSE 1 END,
            S.d_update DESC,
            S.id_Registro DESC
    ) N

    ORDER BY
        R.d_fecha,
        R.c_order

    OPTION (MAXRECURSION 1000);
END;
GO

-- [NUEVO] PROCEDIMIENTO: sp_NomEmployeesExecute
GO
CREATE OR ALTER PROC [dbo].[sp_NomEmployeesExecute]
    @action               VARCHAR(10),
    @id                   VARCHAR(6)    = NULL,
    @active               CHAR(1)       = NULL,
    @lastNamePat          VARCHAR(30)   = NULL,
    @lastNameMat          VARCHAR(30)   = NULL,
    @name                 VARCHAR(50)   = NULL,
    @idPaymentPlace       CHAR(4)       = NULL,
    @idSeason             CHAR(2)       = NULL,
    @idWorkGroup          CHAR(4)       = NULL,
    @idDinerProvider      CHAR(3)       = NULL,
    @idProductionLine     CHAR(3)       = NULL,
    @idTransferLocation   CHAR(2)       = NULL,
    @numImss              CHAR(11)      = NULL,
    @curp                 VARCHAR(18)   = NULL,
    @rfc                  VARCHAR(13)   = NULL,
    @startDate            DATETIME      = NULL,
    @reentryDate          DATETIME      = NULL,
    @exitDate             DATETIME      = NULL,
    @reasonTerm           CHAR(50)      = NULL,
    @dateBirth            DATETIME      = NULL,
    @stateCode            CHAR(2)       = NULL,
    @stateName            VARCHAR(50)   = NULL,
    @gender               CHAR(1)       = NULL,
    @status               CHAR(1)       = NULL,
    @medicalUnit          CHAR(4)       = NULL,
    @observations         VARCHAR(250)  = NULL,
    @comments             VARCHAR(250)  = NULL,
    @emergencyContact     VARCHAR(50)   = NULL,
    @emergencyPhone       VARCHAR(15)   = NULL,
    @zipCode              NUMERIC(5, 0) = NULL,
    @maritalStatus        CHAR(1)       = NULL,
    @email                VARCHAR(100)  = NULL,
    @phoneNumber          VARCHAR(15)   = NULL,
    @user                 VARCHAR(12)   = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @id = UPPER(NULLIF(LTRIM(RTRIM(@id)), ''));
    SET @lastNamePat = NULLIF(LTRIM(RTRIM(@lastNamePat)), '');
    SET @lastNameMat = NULLIF(LTRIM(RTRIM(@lastNameMat)), '');
    SET @name = NULLIF(LTRIM(RTRIM(@name)), '');
    SET @idPaymentPlace = NULLIF(LTRIM(RTRIM(@idPaymentPlace)), '');
    SET @idSeason = NULLIF(LTRIM(RTRIM(@idSeason)), '');
    SET @idWorkGroup = NULLIF(LTRIM(RTRIM(@idWorkGroup)), '');
    SET @idDinerProvider = NULLIF(LTRIM(RTRIM(@idDinerProvider)), '');
    SET @idProductionLine = NULLIF(LTRIM(RTRIM(@idProductionLine)), '');
    SET @idTransferLocation = NULLIF(LTRIM(RTRIM(@idTransferLocation)), '');
    SET @numImss = NULLIF(LTRIM(RTRIM(@numImss)), '');
    SET @curp = NULLIF(LTRIM(RTRIM(@curp)), '');
    SET @rfc = NULLIF(LTRIM(RTRIM(@rfc)), '');
    SET @reasonTerm = NULLIF(LTRIM(RTRIM(@reasonTerm)), '');
    SET @stateCode = NULLIF(LTRIM(RTRIM(@stateCode)), '');
    SET @stateName = NULLIF(LTRIM(RTRIM(@stateName)), '');
    SET @gender = NULLIF(LTRIM(RTRIM(@gender)), '');
    SET @status = NULLIF(LTRIM(RTRIM(@status)), '');
    SET @medicalUnit = NULLIF(LTRIM(RTRIM(@medicalUnit)), '');
    SET @observations = NULLIF(LTRIM(RTRIM(@observations)), '');
    SET @comments = NULLIF(LTRIM(RTRIM(@comments)), '');
    SET @emergencyContact = NULLIF(LTRIM(RTRIM(@emergencyContact)), '');
    SET @emergencyPhone = NULLIF(LTRIM(RTRIM(@emergencyPhone)), '');
    SET @maritalStatus = NULLIF(LTRIM(RTRIM(@maritalStatus)), '');
    SET @email = NULLIF(LTRIM(RTRIM(@email)), '');
    SET @phoneNumber = NULLIF(LTRIM(RTRIM(@phoneNumber)), '');
    SET @user = NULLIF(LTRIM(RTRIM(@user)), '');
    SET @active = NULLIF(LTRIM(RTRIM(@active)), '');

    /* ========================= AÑADIR ========================= */
    IF UPPER(@action) = 'ADD'
    BEGIN
        INSERT INTO Nom_Employees
        (
            id_employee,
            v_lastNamePat,
            v_lastNameMat,
            v_name,
            id_paymentPlace,
            id_season,
            id_workGroup,
            id_dinerProvider,
            id_productionLine,
            id_transferLocation,
            c_numimss,
            v_curp,
            v_rfcEmp,
            d_startDate,
            d_reentrydDate,
            d_exitDate,
            c_reasonTerm,
            d_dateBirth,
            c_stateCode,
            v_stateName,
            c_gender,
            c_active,
            c_status,
            c_medicalUnit,
            v_observations,
            v_comments,
            v_emergencyContact,
            v_emergencyPhone,
            n_zipCode,
            c_maritalStatus,
            v_email,
            v_phoneNumber,
            userCreate,
            d_create,
            userUpdate,
            d_update
        )
        VALUES
        (
            @id,
            @lastNamePat,
            @lastNameMat,
            @name,
            @idPaymentPlace,
            @idSeason,
            @idWorkGroup,
            @idDinerProvider,
            @idProductionLine,
            @idTransferLocation,
            @numImss,
            @curp,
            @rfc,
            @startDate,
            @reentryDate,
            @exitDate,
            @reasonTerm,
            @dateBirth,
            @stateCode,
            @stateName,
            @gender,
            ISNULL(@active, '1'),
            @status,
            ISNULL(@medicalUnit, '0032'),
            @observations,
            @comments,
            @emergencyContact,
            @emergencyPhone,
            @zipCode,
            @maritalStatus,
            @email,
            @phoneNumber,
            @user,
            GETDATE(),
            @user,
            GETDATE()
        );

        SELECT * FROM Nom_Employees WHERE id_employee = @id;
    END

    /* ========================= MODIFICAR ========================= */
    IF UPPER(@action) = 'MODIFY'
    BEGIN
        UPDATE Nom_Employees
        SET
            v_lastNamePat       = @lastNamePat,
            v_lastNameMat       = @lastNameMat,
            v_name              = @name,
            id_paymentPlace     = @idPaymentPlace,
            id_season           = @idSeason,
            id_workGroup        = @idWorkGroup,
            id_dinerProvider    = @idDinerProvider,
            id_productionLine   = @idProductionLine,
            id_transferLocation = @idTransferLocation,
            c_numimss           = @numImss,
            v_curp              = @curp,
            v_rfcEmp            = @rfc,
            d_startDate         = @startDate,
            d_reentrydDate      = @reentryDate,
            d_exitDate          = @exitDate,
            c_reasonTerm        = @reasonTerm,
            d_dateBirth         = @dateBirth,
            c_stateCode         = @stateCode,
            v_stateName         = @stateName,
            c_gender            = @gender,
            c_active            = ISNULL(@active, c_active),
            c_status            = @status,
            c_medicalUnit       = ISNULL(@medicalUnit, '0032'),
            v_observations      = @observations,
            v_comments          = @comments,
            v_emergencyContact  = @emergencyContact,
            v_emergencyPhone    = @emergencyPhone,
            n_zipCode           = @zipCode,
            c_maritalStatus     = @maritalStatus,
            v_email             = @email,
            v_phoneNumber       = @phoneNumber,
            userUpdate          = @user,
            d_update            = GETDATE()
        WHERE
            id_employee = @id;

        SELECT * FROM Nom_Employees WHERE id_employee = @id;
    END

    /* ========================= CAMBIAR STATUS ========================= */
    IF UPPER(@action) = 'STATUS'
    BEGIN
        UPDATE Nom_Employees
        SET
            c_active   = @active,
            d_update   = GETDATE(),
            userUpdate = @user
        WHERE
            id_employee = @id;

        SELECT * FROM Nom_Employees WHERE id_employee = @id;
    END
END
GO

-- [NUEVO] PROCEDIMIENTO: sp_Pack_Balance
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Pack_Balance]
    @id_matCatalog int = NULL,
    @userUpdate varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @filas int;
    DECLARE @msg nvarchar(200);

    SET @userUpdate = LTRIM(RTRIM(@userUpdate));

    IF @userUpdate IS NULL OR @userUpdate = ''
    BEGIN
        THROW 50003, 'userUpdate es obligatorio.', 1;
    END;

    UPDATE [SisUvex].[dbo].[Pack_MaterialCatalog]
       SET i_balance = i_quant,
           d_update = GETDATE(),
           userUpdate = @userUpdate
     WHERE @id_matCatalog IS NULL
        OR id_matCatalog = @id_matCatalog;

    SET @filas = @@ROWCOUNT;

    IF @filas = 0
    BEGIN
        SET @msg = CONCAT(N'No existe el material ', @id_matCatalog, N'.');
        THROW 50004, @msg, 1;
    END;

    SELECT id_matCatalog,
           v_nameMat,
           i_quant,
           i_balance,
           d_update,
           userUpdate
      FROM [SisUvex].[dbo].[Pack_MaterialCatalog]
     WHERE @id_matCatalog IS NULL
        OR id_matCatalog = @id_matCatalog;
END;


--EXEC [SisUvex].[dbo].[sp_Pack_Balance]
--    @id_matCatalog = NULL,
--    @userUpdate = 'IsamarR';
GO

-- [NUEVO] PROCEDIMIENTO: sp_UpdateHorasAsistenciaDia
GO
CREATE OR ALTER PROCEDURE dbo.sp_UpdateHorasAsistenciaDia
    @c_sequence_per CHAR(2),
    @d_startDate_per DATE,
    @d_endDate_per DATE,
    @id_employee CHAR(6),
    @id_workGroup CHAR(4),
    @dia VARCHAR(3),
    @hour CHAR(1)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Nom_EmployeeAttendanceWeekly
    SET
        hour_vie = CASE WHEN @dia = 'VIE' THEN @hour ELSE hour_vie END,
        hour_sab = CASE WHEN @dia = 'SAB' THEN @hour ELSE hour_sab END,
        hour_dom = CASE WHEN @dia = 'DOM' THEN @hour ELSE hour_dom END,
        hour_lun = CASE WHEN @dia = 'LUN' THEN @hour ELSE hour_lun END,
        hour_mar = CASE WHEN @dia = 'MAR' THEN @hour ELSE hour_mar END,
        hour_mie = CASE WHEN @dia = 'MIE' THEN @hour ELSE hour_mie END,
        hour_jue = CASE WHEN @dia = 'JUE' THEN @hour ELSE hour_jue END,

        d_update = GETDATE()

    WHERE c_sequence_per = @c_sequence_per
      AND d_startDate_per = @d_startDate_per
      AND d_endDate_per = @d_endDate_per
      AND id_employee = @id_employee

      AND (
            (@dia = 'VIE' AND c_vie = 1 AND id_workGroup_vie = @id_workGroup)
         OR (@dia = 'SAB' AND c_sab = 1 AND id_workGroup_sab = @id_workGroup)
         OR (@dia = 'DOM' AND c_dom = 1 AND id_workGroup_dom = @id_workGroup)
         OR (@dia = 'LUN' AND c_lun = 1 AND id_workGroup_lun = @id_workGroup)
         OR (@dia = 'MAR' AND c_mar = 1 AND id_workGroup_mar = @id_workGroup)
         OR (@dia = 'MIE' AND c_mie = 1 AND id_workGroup_mie = @id_workGroup)
         OR (@dia = 'JUE' AND c_jue = 1 AND id_workGroup_jue = @id_workGroup)
      );
END;
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_ConsultaActividadesEmpleado
-- Depende de AgroSmart_SanAndres; si no existe usa AgroSmart_SanAndresPruebas.
DECLARE @ext_db_sp_ConsultaActividadesEmpleado sysname = NULL;
IF DB_ID(N'AgroSmart_SanAndres') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomdeduccion') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomdeduccionsemana') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomdeduccionsemana_hist') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomrecibo') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomrecibo_hist') IS NOT NULL
    SET @ext_db_sp_ConsultaActividadesEmpleado = N'AgroSmart_SanAndres';
ELSE IF DB_ID(N'AgroSmart_SanAndresPruebas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomdeduccion') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomdeduccionsemana') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomdeduccionsemana_hist') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomrecibo') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomrecibo_hist') IS NOT NULL
    SET @ext_db_sp_ConsultaActividadesEmpleado = N'AgroSmart_SanAndresPruebas';

IF @ext_db_sp_ConsultaActividadesEmpleado IS NOT NULL
BEGIN
    DECLARE @sql_obj_sp_ConsultaActividadesEmpleado nvarchar(max) = N'CREATE OR ALTER PROCEDURE [dbo].[sp_ConsultaActividadesEmpleado]
(
    @Semana CHAR(2),
    @Empleado CHAR(6)
)
AS
BEGIN
    SET NOCOUNT ON;

    /* =========================================================
       FECHAS DE LA SEMANA
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'       ========================================================= */

    DECLARE @FechaInicio DATE;
    DECLARE @FechaFin DATE;

    SELECT TOP 1
        @FechaInicio = CAST(d_startDate_per AS DATE)
    FROM SisUvex.dbo.Nom_EmployeeAttendanceWeekly
    WHERE c_sequence_per = @Semana
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'      AND id_employee = @Empleado;

    SET @FechaFin = DATEADD(DAY, 7, @FechaInicio);


    /* =========================================================
       1. DETALLE DE ACTIVIDADES POR DÍA
       ========================================================= */

    ;WITH Nomina AS
    (
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        SELECT
            c_codigo_emp AS FOLIO,
            n_vierd_rec,
            n_sab_rec,
            n_dom_rec,
            n_lun_rec,
            n_mar_rec,
            n_mierd_rec,
            n_jue_rec,
            n_diastrabajados_rec AS DIAS_TRABAJADOS,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            n_totaldeduc_rec AS DESCUENTO,
            n_importeneto_rec AS IMPORTE_NETO,
            c_secuencia_per AS SEMANA,
            c_codigo_lug AS LP
        FROM __AGROSMART_DB__.dbo.nomrecibo_hist

        UNION ALL

        SELECT
            c_codigo_emp AS FOLIO,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            n_vierd_rec,
            n_sab_rec,
            n_dom_rec,
            n_lun_rec,
            n_mar_rec,
            n_mierd_rec,
            n_jue_rec,
            n_diastrabajados_rec AS DIAS_TRABAJADOS,
            n_totaldeduc_rec AS DESCUENTO,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            n_importeneto_rec AS IMPORTE_NETO,

            (
                SELECT TOP 1 c_secuencia_per
                FROM __AGROSMART_DB__.dbo.nomrecibo_hist
                ORDER BY c_secuencia_per DESC
            ) + 1 AS SEMANA,

            c_codigo_lug AS LP

';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        FROM __AGROSMART_DB__.dbo.nomrecibo
    ),

    Detalle AS
    (
        SELECT
            x.Fecha,
            x.IdLote,
            x.IdVariedad,
            x.IdActividad,
            x.ImporteDia,
            n.LP,

            ROW_NUMBER() OVER
            (
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                PARTITION BY x.Fecha, x.IdVariedad
                ORDER BY x.IdLote
            ) AS RN

        FROM SisUvex.dbo.Nom_EmployeeAttendanceWeekly aw

        INNER JOIN Nomina n
            ON n.FOLIO = aw.id_employee
           AND n.SEMANA = aw.c_sequence_per

        CROSS APPLY
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        (
            VALUES
                (
                    aw.d_startDate_per,
                    aw.id_lot_vie,
                    aw.id_variety_vie,
                    aw.id_activity_vie,
                    n.n_vierd_rec
                ),
                (
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                    DATEADD(DAY, 1, aw.d_startDate_per),
                    aw.id_lot_sab,
                    aw.id_variety_sab,
                    aw.id_activity_sab,
                    n.n_sab_rec
                ),
                (
                    DATEADD(DAY, 2, aw.d_startDate_per),
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                    aw.id_lot_dom,
                    aw.id_variety_dom,
                    aw.id_activity_dom,
                    n.n_dom_rec
                ),
                (
                    DATEADD(DAY, 3, aw.d_startDate_per),
                    aw.id_lot_lun,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                    aw.id_variety_lun,
                    aw.id_activity_lun,
                    n.n_lun_rec
                ),
                (
                    DATEADD(DAY, 4, aw.d_startDate_per),
                    aw.id_lot_mar,
                    aw.id_variety_mar,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                    aw.id_activity_mar,
                    n.n_mar_rec
                ),
                (
                    DATEADD(DAY, 5, aw.d_startDate_per),
                    aw.id_lot_mie,
                    aw.id_variety_mie,
                    aw.id_activity_mie,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'                    n.n_mierd_rec
                ),
                (
                    DATEADD(DAY, 6, aw.d_startDate_per),
                    aw.id_lot_jue,
                    aw.id_variety_jue,
                    aw.id_activity_jue,
                    n.n_jue_rec
                )
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        ) x
        (
            Fecha,
            IdLote,
            IdVariedad,
            IdActividad,
            ImporteDia
        )

        WHERE aw.c_sequence_per = @Semana
          AND aw.id_employee = @Empleado
          AND x.IdActividad IS NOT NULL
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'          AND x.IdLote IS NOT NULL
    )

    SELECT
        d.Fecha AS FECHA,

        CONCAT(
            d.IdLote,
            '' - '',
            ISNULL(l.v_nameLot, '''')
        ) AS LOTE,

        CONCAT(
            d.IdActividad,
            '' - '',
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            ISNULL(a.v_descripcion_tab, '''')
        ) AS ACTIVIDAD,

        CAST(
            ISNULL(d.ImporteDia, 0)
            AS DECIMAL(18,2)
        ) AS IMPORTE,

        d.LP AS LP

    FROM Detalle d

    LEFT JOIN SisUvex.dbo.Pack_Lot l
        ON l.c_codigo_lot = d.IdLote
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'       AND l.id_variety = d.IdVariedad

    LEFT JOIN SisUvex.dbo.Nom_Tabulador a
        ON a.c_codigo_tab = d.IdActividad

    WHERE d.RN = 1

    ORDER BY d.Fecha;


    /* =========================================================
       2. RESUMEN DE LA NÓMINA
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'       ========================================================= */

    ;WITH Nomina AS
    (
        SELECT
            c_codigo_emp AS FOLIO,
            n_diastrabajados_rec AS DIAS_TRABAJADOS,
            n_totaldeduc_rec AS DESCUENTO,
            n_importeneto_rec AS IMPORTE_NETO,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            c_secuencia_per AS SEMANA,
            c_codigo_lug AS LP
        FROM __AGROSMART_DB__.dbo.nomrecibo_hist

        UNION ALL

        SELECT
            c_codigo_emp AS FOLIO,
            n_diastrabajados_rec AS DIAS_TRABAJADOS,
            n_totaldeduc_rec AS DESCUENTO,
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'            n_importeneto_rec AS IMPORTE_NETO,

            (
                SELECT TOP 1 c_secuencia_per
                FROM __AGROSMART_DB__.dbo.nomrecibo_hist
                ORDER BY c_secuencia_per DESC
            ) + 1 AS SEMANA,

            c_codigo_lug AS LP

';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        FROM __AGROSMART_DB__.dbo.nomrecibo
    )

    SELECT TOP 1
        n.DIAS_TRABAJADOS AS DIAS,

        ISNULL(n.IMPORTE_NETO, 0)
        + ISNULL(n.DESCUENTO, 0) AS IMPORTE,

        ISNULL(n.DESCUENTO, 0) AS DESCUENTO,

        ISNULL(n.IMPORTE_NETO, 0) AS TOTAL_A_PAGAR,

';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        n.LP AS LP

    FROM Nomina n

    WHERE n.FOLIO = @Empleado
      AND n.SEMANA = @Semana;


/* =========================================================
   3. DESCUENTOS REALMENTE APLICADOS EN LA SEMANA
   ========================================================= */

;WITH Descuentos AS
(
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'    -- DESCUENTOS HISTÓRICOS
    SELECT
        c_codigo_emp,
        c_secuencia_per,
        c_codigo_ded,
        n_importe_dxs,
        n_saldo_dxs,
        c_consecutivop_din
    FROM __AGROSMART_DB__.dbo.nomdeduccionsemana_hist

    UNION ALL

    -- DESCUENTOS DE LA SEMANA ACTUAL
    SELECT
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        c_codigo_emp,
        c_numsem_dxs,
        c_codigo_ded,
        n_importe_dxs,
        n_saldo_dxs,
        c_consecutivop_din
    FROM __AGROSMART_DB__.dbo.nomdeduccionsemana
)

SELECT
    x.c_codigo_ded AS CODIGO_DESCUENTO,
    d.v_descripcion_ded AS DESCRIPCION,

    CAST(
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        ISNULL(x.n_importe_dxs, 0)
        AS DECIMAL(18,2)
    ) AS IMPORTE,

    CAST(
        ISNULL(x.n_saldo_dxs, 0)
        AS DECIMAL(18,2)
    ) AS SALDO_RESTANTE,

    x.c_consecutivop_din AS CONSECUTIVO

FROM Descuentos x

INNER JOIN __AGROSMART_DB__.dbo.nomdeduccion d
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'    ON d.c_codigo_ded = x.c_codigo_ded

WHERE x.c_codigo_emp = @Empleado
  AND x.c_secuencia_per = @Semana
  AND x.n_importe_dxs > 0

ORDER BY d.c_ordenrecibo_ded;

/* =========================================================
   4. HISTORIAL DE DESCUENTOS SEMANALES
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'   ========================================================= */

SELECT
    h.c_codigo_emp AS EMPLEADO,
    h.c_consecutivop_din AS CONSECUTIVO,
    h.c_secuencia_per AS SEMANA,
    h.c_codigo_ded AS CODIGO_DESCUENTO,

    d.v_descripcion_ded AS DESCRIPCION,

    CAST(
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        ISNULL(h.n_importe_dxs, 0)
        AS DECIMAL(18,2)
    ) AS IMPORTE_DESCONTADO,

    CAST(
        ISNULL(h.n_saldo_dxs, 0)
        AS DECIMAL(18,2)
    ) AS SALDO_RESTANTE,

    h.d_fecha_dxs AS FECHA,
    h.d_creacion_dxs AS FECHA_REGISTRO,
    h.c_codigo_usu AS USUARIO

';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'FROM __AGROSMART_DB__.dbo.nomdeduccionsemana_hist h

INNER JOIN __AGROSMART_DB__.dbo.nomdeduccion d
    ON d.c_codigo_ded = h.c_codigo_ded


WHERE h.c_codigo_emp = @Empleado

ORDER BY
    h.c_secuencia_per,
    d.c_ordenrecibo_ded;


/* =========================================================
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'   5. SALDO PENDIENTE DE PRÉSTAMOS
   ========================================================= */

SELECT
    CAST(
        ISNULL(SUM(P.SALDO), 0)
        AS DECIMAL(18,2)
    ) AS SALDO_PENDIENTE

FROM
(
    -- PRÉSTAMOS DE LA SEMANA ACTUAL
    SELECT
        ISNULL(n_saldo_dxs, 0) AS SALDO
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'    FROM __AGROSMART_DB__.dbo.nomdeduccionsemana
    WHERE LTRIM(RTRIM(c_codigo_emp)) = LTRIM(RTRIM(@Empleado))
      AND LTRIM(RTRIM(c_numsem_dxs)) = LTRIM(RTRIM(@Semana))
      AND c_tipopres_din = ''P''
      AND c_activo_dxs = 1

    UNION ALL

    -- PRÉSTAMOS HISTÓRICOS
    SELECT
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = @sql_obj_sp_ConsultaActividadesEmpleado + N'        ISNULL(n_saldo_dxs, 0) AS SALDO
    FROM __AGROSMART_DB__.dbo.nomdeduccionsemana_hist
    WHERE LTRIM(RTRIM(c_codigo_emp)) = LTRIM(RTRIM(@Empleado))
      AND LTRIM(RTRIM(c_secuencia_per)) = LTRIM(RTRIM(@Semana))
      AND c_tipopres_din = ''P''
      AND c_activo_dxs = 1

) P;

END
';
    SET @sql_obj_sp_ConsultaActividadesEmpleado = REPLACE(@sql_obj_sp_ConsultaActividadesEmpleado, N'__AGROSMART_DB__', @ext_db_sp_ConsultaActividadesEmpleado);
    EXEC(@sql_obj_sp_ConsultaActividadesEmpleado);
END
ELSE
BEGIN
    PRINT N'AVISO: no se creo/actualizo PROCEDIMIENTO sp_ConsultaActividadesEmpleado porque faltan objetos (nomdeduccion, nomdeduccionsemana, nomdeduccionsemana_hist, nomrecibo, nomrecibo_hist) en AgroSmart_SanAndres y AgroSmart_SanAndresPruebas.';
END
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_CopyEmployeesFromPreviousWeek
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CopyEmployeesFromPreviousWeek]
    @id_period_anterior CHAR(2),
    @c_sequence_per_anterior CHAR(2),
    @d_startDate_anterior DATE,
    @d_endDate_anterior DATE,

    @id_period_nueva CHAR(2),
    @c_sequence_per_nueva CHAR(2),
    @d_startDate_nueva DATE,
    @d_endDate_nueva DATE,

    @userCreate VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- ==========================================
        -- VALIDAR QUE SEAN SEMANAS DIFERENTES
        -- ==========================================

        IF @id_period_anterior = @id_period_nueva
           AND @c_sequence_per_anterior = @c_sequence_per_nueva
           AND @d_startDate_anterior = @d_startDate_nueva
           AND @d_endDate_anterior = @d_endDate_nueva
        BEGIN
            THROW 50001,
                'La semana de origen y destino no pueden ser iguales.',
                1;
        END;


        -- ==========================================
        -- GUARDAR EMPLEADOS DE LA SEMANA ANTERIOR
        -- ==========================================

        CREATE TABLE #Empleados
        (
            id_employee CHAR(6),
            id_paymentPlace CHAR(10),
            id_workGroup CHAR(3),
            id_activity CHAR(10)
        );

        INSERT INTO #Empleados
        (
            id_employee,
            id_paymentPlace,
            id_workGroup,
            id_activity
        )
        SELECT
            D.id_employee,
            D.id_paymentPlace,
            D.id_workGroup,
            D.id_activity
        FROM dbo.Nom_EmployeeAttendenceList D
        WHERE D.id_period = @id_period_anterior
          AND D.c_sequence_per = @c_sequence_per_anterior
          AND D.d_startDate_per = @d_startDate_anterior
          AND D.d_endDate_per = @d_endDate_anterior;


        -- ==========================================
        -- VALIDAR QUE EXISTAN EMPLEADOS PARA COPIAR
        -- ==========================================

        IF NOT EXISTS (SELECT 1 FROM #Empleados)
        BEGIN
            THROW 50002,
                'No existen empleados registrados en la semana anterior.',
                1;
        END;


        -- ==========================================
        -- ELIMINAR DATOS DE LA SEMANA NUEVA
        -- ==========================================

        DELETE FROM dbo.Nom_EmployeeAttendenceList
        WHERE id_period = @id_period_nueva
          AND c_sequence_per = @c_sequence_per_nueva
          AND d_startDate_per = @d_startDate_nueva
          AND d_endDate_per = @d_endDate_nueva;


        -- ==========================================
        -- OBTENER ULTIMO ID REGISTRADO
        -- ==========================================

        DECLARE @ultimoID BIGINT;

        SELECT
            @ultimoID = ISNULL(
                MAX(TRY_CONVERT(BIGINT, id_employeeAttendenceList)),
                0
            )
        FROM dbo.Nom_EmployeeAttendenceList
             WITH (UPDLOCK, HOLDLOCK);


        -- ==========================================
        -- GENERAR NUEVOS ID E INSERTAR EMPLEADOS
        -- ==========================================

        ;WITH EmpleadosNumerados AS
        (
            SELECT
                ROW_NUMBER() OVER (
                    ORDER BY
                        id_employee,
                        id_paymentPlace,
                        id_workGroup,
                        id_activity
                ) AS Numero,

                id_employee,
                id_paymentPlace,
                id_workGroup,
                id_activity

            FROM #Empleados
        )

        INSERT INTO dbo.Nom_EmployeeAttendenceList
        (
            id_employeeAttendenceList,
            id_period,
            c_sequence_per,
            d_startDate_per,
            d_endDate_per,
            id_employee,
            id_paymentPlace,
            id_workGroup,
            id_activity,
            d_create,
            userCreate
        )
        SELECT
            RIGHT(
                REPLICATE('0', 10) +
                CAST(@ultimoID + E.Numero AS VARCHAR(20)),
                10
            ),

            @id_period_nueva,
            @c_sequence_per_nueva,
            @d_startDate_nueva,
            @d_endDate_nueva,

            E.id_employee,
            E.id_paymentPlace,
            E.id_workGroup,
            E.id_activity,

            GETDATE(),
            @userCreate

        FROM EmpleadosNumerados E;


        -- ==========================================
        -- FINALIZAR TRANSACCION
        -- ==========================================

        COMMIT TRANSACTION;

        SELECT 1 AS Resultado;

    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH
END;
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_GenerateAttendancePeriods
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_GenerateAttendancePeriods]
    @id_period      CHAR(2),
    @d_periodBegins DATETIME,
    @d_periodEnds   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @current_date    DATE;
    DECLARE @week_start      DATETIME;
    DECLARE @week_end        DATETIME;
    DECLARE @sequence_num    INT = 1;
    DECLARE @c_sequence_per  CHAR(2);
    DECLARE @v_name_per      VARCHAR(100);
    DECLARE @periods_created INT = 0;
    DECLARE @days_to_friday  INT;
    DECLARE @dow             INT;
    DECLARE @ownTran         BIT = 0;

    IF @id_period IS NULL
       OR @d_periodBegins IS NULL
       OR @d_periodEnds IS NULL
       OR @d_periodBegins > @d_periodEnds
    BEGIN
        SELECT
            CAST(0 AS INT)     AS periods_created,
            CAST(NULL AS CHAR(2)) AS first_week,
            CAST(NULL AS CHAR(2)) AS last_week;
        RETURN;
    END

    IF @@TRANCOUNT = 0
    BEGIN
        SET @ownTran = 1;
        BEGIN TRANSACTION;
    END

    BEGIN TRY
        IF EXISTS (
            SELECT 1
            FROM dbo.Payroll_AttendancePeriod WITH (UPDLOCK, HOLDLOCK)
            WHERE id_period = @id_period
        )
        BEGIN
            IF @ownTran = 1
                COMMIT TRANSACTION;

            SELECT
                CAST(0 AS INT) AS periods_created,
                MIN(c_sequence_per) AS first_week,
                MAX(c_sequence_per) AS last_week
            FROM dbo.Payroll_AttendancePeriod
            WHERE id_period = @id_period;

            RETURN;
        END

        /*
            Viernes fijo, sin depender de DATEFIRST.
            1900-01-01 fue lunes: 0 = lunes ... 4 = viernes.
        */
        SET @current_date = CAST(@d_periodBegins AS DATE);
        SET @dow = DATEDIFF(DAY, CONVERT(DATE, '19000101', 112), @current_date) % 7;
        SET @days_to_friday = (4 - @dow + 7) % 7;
        SET @week_start = DATEADD(DAY, @days_to_friday, CAST(@current_date AS DATETIME));

        WHILE @week_start <= @d_periodEnds AND @sequence_num <= 53
        BEGIN
            SET @week_end = DATEADD(SECOND, 86399, DATEADD(DAY, 6, @week_start));
            SET @c_sequence_per = RIGHT('0' + CAST(@sequence_num AS VARCHAR(2)), 2);
            SET @v_name_per =
                'Semana ' + @c_sequence_per + ' - '
                + CONVERT(VARCHAR(10), @week_start, 103) + ' a '
                + CONVERT(VARCHAR(10), @week_end, 103);

            INSERT INTO dbo.Payroll_AttendancePeriod (
                id_period,
                c_sequence_per,
                d_startDate_per,
                d_endDate_per,
                v_name_per,
                c_active,
                d_created
            )
            VALUES (
                @id_period,
                @c_sequence_per,
                @week_start,
                @week_end,
                @v_name_per,
                '1',
                GETDATE()
            );

            SET @periods_created += 1;
            SET @week_start = DATEADD(DAY, 7, @week_start);
            SET @sequence_num += 1;
        END

        IF @ownTran = 1
            COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @ownTran = 1 AND @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH

    SELECT
        @periods_created AS periods_created,
        MIN(c_sequence_per) AS first_week,
        MAX(c_sequence_per) AS last_week
    FROM dbo.Payroll_AttendancePeriod
    WHERE id_period = @id_period;
END
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_GetClockInsBySchedule
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_GetClockInsBySchedule]
    @Codigo       VARCHAR(20) = NULL,
    @FechaInicio  DATE,
    @FechaFin     DATE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH EmpleadosFecha AS
    (
        SELECT DISTINCT
            h.id_employee,
            CAST(h.d_date AS DATE) AS Fecha
        FROM dbo.Nom_HikvisionIVMS h
        WHERE
            h.d_date >= @FechaInicio
            AND h.d_date < DATEADD(DAY, 1, @FechaFin)
            AND
            (
                NULLIF(LTRIM(RTRIM(@Codigo)), '') IS NULL
                OR RIGHT('000000' + LTRIM(RTRIM(
                    CAST(h.id_employee AS VARCHAR(20))
                )), 6)
                =
                RIGHT('000000' + LTRIM(RTRIM(@Codigo)), 6)
            )
    )

    SELECT
        RIGHT('000000' + LTRIM(RTRIM(
            CAST(ef.id_employee AS VARCHAR(20))
        )), 6) AS Codigo,

        LTRIM(RTRIM(CONCAT(
            e.v_lastNamePat, ' ',
            e.v_lastNameMat, ' ',
            e.v_name
        ))) AS Empleado,

        ef.Fecha,

        entrada.PrimeraChecada AS [Primera Checada],

        salida.UltimaChecada AS [Última Checada]

    FROM EmpleadosFecha ef

    LEFT JOIN dbo.Nom_Employees e
        ON RIGHT('000000' + LTRIM(RTRIM(
            CAST(e.id_employee AS VARCHAR(20))
        )), 6)
        =
        RIGHT('000000' + LTRIM(RTRIM(
            CAST(ef.id_employee AS VARCHAR(20))
        )), 6)

    -- 1. Buscar la cuadrilla diaria del empleado
    OUTER APPLY
    (
        SELECT TOP 1
            w.c_sequence_per,

            NULLIF(
                LTRIM(RTRIM(d.id_workGroupDia)),
                ''
            ) AS CuadrillaDiaria

        FROM dbo.Nom_EmployeeAttendanceWeekly w

        CROSS APPLY
        (
            VALUES
                (CAST(w.d_startDate_per AS DATE), w.id_workGroup_vie),
                (DATEADD(DAY, 1, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_sab),
                (DATEADD(DAY, 2, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_dom),
                (DATEADD(DAY, 3, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_lun),
                (DATEADD(DAY, 4, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_mar),
                (DATEADD(DAY, 5, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_mie),
                (DATEADD(DAY, 6, CAST(w.d_startDate_per AS DATE)), w.id_workGroup_jue)
        ) d(Fecha, id_workGroupDia)

        WHERE
            RIGHT('000000' + LTRIM(RTRIM(
                CAST(w.id_employee AS VARCHAR(20))
            )), 6)
            =
            RIGHT('000000' + LTRIM(RTRIM(
                CAST(ef.id_employee AS VARCHAR(20))
            )), 6)

            AND d.Fecha = ef.Fecha

        ORDER BY
            w.d_startDate_per DESC,
            w.d_update DESC,
            w.d_create DESC

    ) semanal

    -- 2. Buscar la cuadrilla general cuando
    --    no existe una cuadrilla diaria
    OUTER APPLY
    (
        SELECT TOP 1
            a.id_workGroup AS CuadrillaGeneral

        FROM dbo.Nom_EmployeeAttendenceList a

        WHERE
            RIGHT('000000' + LTRIM(RTRIM(
                CAST(a.id_employee AS VARCHAR(20))
            )), 6)
            =
            RIGHT('000000' + LTRIM(RTRIM(
                CAST(ef.id_employee AS VARCHAR(20))
            )), 6)

            AND ef.Fecha >= CAST(a.d_startDate_per AS DATE)
            AND ef.Fecha <= CAST(a.d_endDate_per AS DATE)

            AND
            (
                semanal.c_sequence_per IS NULL
                OR a.c_sequence_per = semanal.c_sequence_per
            )

        ORDER BY
            a.d_startDate_per DESC,
            a.d_create DESC

    ) asignacion

    -- 3. Determinar la cuadrilla que se utilizará
    OUTER APPLY
    (
        SELECT
            COALESCE(
                semanal.CuadrillaDiaria,
                NULLIF(
                    LTRIM(RTRIM(asignacion.CuadrillaGeneral)),
                    ''
                )
            ) AS id_workTeam
    ) cuadrilla

    -- 4. Buscar el grupo de horario de esa cuadrilla
    LEFT JOIN dbo.Cat_WorkGroupTeam ct
        ON LTRIM(RTRIM(ct.id_workTeam)) =
           cuadrilla.id_workTeam

    LEFT JOIN dbo.Cat_WorkGroup cg
        ON cg.id_workGroup = ct.id_workGroup
        AND cg.active = 1

    -- 5. Obtener primera checada según horario
    OUTER APPLY
    (
        SELECT
            MIN(h2.d_time) AS PrimeraChecada

        FROM dbo.Nom_HikvisionIVMS h2

        WHERE
            h2.id_employee = ef.id_employee

            AND h2.d_date >= ef.Fecha
            AND h2.d_date < DATEADD(DAY, 1, ef.Fecha)

            AND cg.id_workGroup IS NOT NULL

            AND CAST(h2.d_time AS TIME) BETWEEN

                CAST(DATEADD(
                    MINUTE,
                    -cg.entryMinutesBefore,
                    CAST(cg.entryTime AS DATETIME)
                ) AS TIME)

                AND

                CAST(DATEADD(
                    MINUTE,
                    cg.entryMinutesAfter,
                    CAST(cg.entryTime AS DATETIME)
                ) AS TIME)

    ) entrada

    -- 6. Obtener última checada según horario
    OUTER APPLY
    (
        SELECT
            MAX(h3.d_time) AS UltimaChecada

        FROM dbo.Nom_HikvisionIVMS h3

        WHERE
            h3.id_employee = ef.id_employee

            AND h3.d_date >= ef.Fecha
            AND h3.d_date < DATEADD(DAY, 1, ef.Fecha)

            AND cg.id_workGroup IS NOT NULL

            AND CAST(h3.d_time AS TIME) BETWEEN

                CAST(DATEADD(
                    MINUTE,
                    -cg.exitMinutesBefore,
                    CAST(cg.exitTime AS DATETIME)
                ) AS TIME)

                AND

                CAST(DATEADD(
                    MINUTE,
                    cg.exitMinutesAfter,
                    CAST(cg.exitTime AS DATETIME)
                ) AS TIME)

    ) salida

    ORDER BY
        e.v_lastNamePat,
        e.v_lastNameMat,
        e.v_name,
        ef.Fecha;

END;
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_Insert_WorkGroup
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Insert_WorkGroup]
    @workGroupName VARCHAR(50),

    @entryTime TIME,
    @entryMinutesBefore INT,
    @entryMinutesAfter INT,

    @exitTime TIME,
    @exitMinutesBefore INT,
    @exitMinutesAfter INT,

    @active BIT,

    @v_userCreate VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @id_workGroup CHAR(3);

    SELECT @id_workGroup =
    RIGHT(
        '000' + CAST(
            ISNULL(MAX(CAST(id_workGroup AS INT)), 0) + 1
            AS VARCHAR(3)
        ),
        3
    )
    FROM dbo.Cat_WorkGroup;

    INSERT INTO Cat_WorkGroup
    (
        id_workGroup,
        workGroupName,
        entryTime,
        entryMinutesBefore,
        entryMinutesAfter,
        exitTime,
        exitMinutesBefore,
        exitMinutesAfter,
        active,
        v_userCreate,
        d_create
    )
    VALUES
    (
        @id_workGroup,
        @workGroupName,
        @entryTime,
        @entryMinutesBefore,
        @entryMinutesAfter,
        @exitTime,
        @exitMinutesBefore,
        @exitMinutesAfter,
        @active,
        @v_userCreate,
        GETDATE()
    );
END
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_PackLotExecute
GO
CREATE OR ALTER PROC [dbo].[sp_PackLotExecute]
    @action         VARCHAR(10),
    @id             CHAR(4)         = NULL,
    @name           VARCHAR(20)     = NULL,
    @idVariety      CHAR(2)         = NULL,
    @ha             NUMERIC(6,2)    = NULL,
    @year           DATE            = NULL,
    @active         CHAR(1)         = NULL,
    @idFarm         CHAR(2)         = NULL,
    @rowAxis        CHAR(2)         = NULL,
    @user           VARCHAR(12)     = NULL
AS
BEGIN
    SET NOCOUNT ON;

    /* ========================= AÑADIR ========================= */
    IF UPPER(@action) = 'ADD'
    BEGIN
        INSERT INTO Pack_Lot
        (
            id_lot,
            v_nameLot,
            id_variety,
            n_ha,
            d_year,
            c_active,
            id_farm,
            c_rowAxis,
            d_create,
            userCreate
        )
        VALUES
        (
            RIGHT('0000' + RTRIM(@id), 4),
            @name,
            @idVariety,
            @ha,
            @year,
            ISNULL(@active, '1'),
            @idFarm,
            @rowAxis,
            GETDATE(),
            @user
        );

        SELECT * FROM Pack_Lot WHERE id_lot = RIGHT('0000' + RTRIM(@id), 4) AND id_variety = @idVariety;
    END

    /* ========================= MODIFICAR ========================= */
    IF UPPER(@action) = 'MODIFY'
    BEGIN
        UPDATE Pack_Lot
        SET
            v_nameLot   = @name,
            n_ha        = @ha,
            d_year      = @year,
            c_active    = @active,
            id_farm     = @idFarm,
            c_rowAxis   = @rowAxis,
            d_update    = GETDATE(),
            userUpdate  = @user
        WHERE
            id_lot = @id AND id_variety = @idVariety;

        SELECT * FROM Pack_Lot WHERE id_lot = @id AND id_variety = @idVariety;
    END

    /* ========================= CAMBIAR STATUS ========================= */
    IF UPPER(@action) = 'STATUS'
    BEGIN
        UPDATE Pack_Lot /*CAMBIAR STATUS DE LOTE*/
        SET
            c_active   = @active,
            d_update   = GETDATE(),
            userUpdate = @user
        WHERE
            id_lot = @id AND id_variety = @idVariety;

	    UPDATE Grow_PlantsRowLot /*CAMBIAR STATUS DE LOS SURCOS DE EL LOTE*/
		SET	c_active	= @active,
			d_delete	= GETDATE(),
			userDelete	= @user
	WHERE	id_lot		= @id 
		AND id_variety	= @idVariety

        SELECT * FROM Pack_Lot WHERE id_lot = @id AND id_variety = @idVariety;
    END
END
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_ReporteNominadeCampo
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReporteNominadeCampo]
(
    @FechaNomina DATE,
    @IdWorkGroup VARCHAR(3) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Nomina AS
    (
        /* NÓMINA GENERAL */
        SELECT
            Fecha,
            IdEmpleado,
            IdCuadrilla,
            IdAsistencia,
            IdActividad,
            IdVariedad,
            IdLote,
            Dias,
            Ingresos,
            [Salario Diario],
            [Pago Festivo],
            Total
        FROM dbo.fn_EjecutarNominaGeneral
        (
            @FechaNomina,
            @IdWorkGroup
        )

        UNION ALL

        /* NÓMINA DE APLICADORES */
        SELECT
            Fecha,
            IdEmpleado,
            IdCuadrilla,
            IdAsistencia,
            IdActividad,
            IdVariedad,
            IdLote,
            Dias,
            Ingresos,
            [Salario Diario],
            [Pago Festivo],
            Total
        FROM dbo.fn_EjecutarNominaAplicador
        (
            @FechaNomina,
            @IdWorkGroup
        )
    )

    SELECT
        /* FECHA */
        N.Fecha AS [Fecha],

        /* EMPLEADO */
        N.IdEmpleado AS [Código Empleado],

        LTRIM(RTRIM(
            ISNULL(E.v_lastNamePat, '') + ' ' +
            ISNULL(E.v_lastNameMat, '') + ' ' +
            ISNULL(E.v_name, '')
        )) AS [Empleado],

        /* ACTIVIDAD */
        N.IdActividad AS [Código Actividad],

        T.v_descripcion_tab AS [Actividad],

        /* LOTE */
        N.IdLote AS [Código Lote],

        L.v_nameLot AS [Lote],

        /* CUADRILLA */
        N.IdCuadrilla AS [Código Cuadrilla],

        WG.v_nameWorkGroup AS [Cuadrilla],

        /* NÓMINA */
        N.Dias AS [Días Trabajados],

        N.Ingresos AS [Ingresos],

        N.[Salario Diario] AS [Salario Diario],

        N.[Pago Festivo] AS [Pago Festivo],

        N.Total AS [Total]

    FROM Nomina N

    /* EMPLEADO */
    INNER JOIN dbo.Nom_Employees E
        ON E.id_employee = N.IdEmpleado

    /* ACTIVIDAD */
    LEFT JOIN dbo.Nom_Tabulador T
        ON T.c_codigo_tab = N.IdActividad

    /* LOTE */
    LEFT JOIN dbo.Pack_Lot L
        ON L.c_codigo_lot = N.IdLote
       AND L.id_variety = N.IdVariedad

    /* CUADRILLA */
    LEFT JOIN dbo.Nom_WorkGroup WG
        ON WG.id_workGroup = N.IdCuadrilla

    ORDER BY
        N.Fecha,
        N.IdCuadrilla,
        N.IdEmpleado,
        N.IdActividad,
        N.IdVariedad,
        N.IdLote;

END;
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_RevisarNomina
-- Depende de AgroSmart_SanAndres; si no existe usa AgroSmart_SanAndresPruebas.
DECLARE @ext_db_sp_RevisarNomina sysname = NULL;
IF DB_ID(N'AgroSmart_SanAndres') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomrecibo') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomrecibo_hist') IS NOT NULL
    SET @ext_db_sp_RevisarNomina = N'AgroSmart_SanAndres';
ELSE IF DB_ID(N'AgroSmart_SanAndresPruebas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomrecibo') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomrecibo_hist') IS NOT NULL
    SET @ext_db_sp_RevisarNomina = N'AgroSmart_SanAndresPruebas';

IF @ext_db_sp_RevisarNomina IS NOT NULL
BEGIN
    DECLARE @sql_obj_sp_RevisarNomina nvarchar(max) = N'CREATE OR ALTER PROCEDURE [dbo].[sp_RevisarNomina]
(
    @Semana CHAR(4) = '''',
    @LugarPago CHAR(4) = '''',
    @Cuadrilla CHAR(4) = ''''
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Semana = LTRIM(RTRIM(ISNULL(@Semana, '''')));
    SET @LugarPago = LTRIM(RTRIM(ISNULL(@LugarPago, '''')));
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'    SET @Cuadrilla = LTRIM(RTRIM(ISNULL(@Cuadrilla, '''')));

    DECLARE @SemanaActual INT;

    SELECT @SemanaActual =
        ISNULL(MAX(TRY_CONVERT(INT, c_secuencia_per)), 0) + 1
    FROM [__AGROSMART_DB__].[dbo].[nomrecibo_hist];

    ;WITH Recibos AS
    (
        /* NÓMINA HISTÓRICA */
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        SELECT
            r.c_codigo_emp AS FOLIO,
            r.v_nomtrabajador_emp AS NOMBRE,
            r.n_diastrabajados_rec AS DT_ORIGINAL,

            r.n_vierd_rec AS VIE_ORIGINAL,
            r.n_sab_rec AS SAB_ORIGINAL,
            r.n_dom_rec AS DOM_ORIGINAL,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            r.n_lun_rec AS LUN_ORIGINAL,
            r.n_mar_rec AS MAR_ORIGINAL,
            r.n_mierd_rec AS MIE_ORIGINAL,
            r.n_jue_rec AS JUE_ORIGINAL,

            r.n_totaldeduc_rec AS DESCTOS,
            r.n_importeneto_rec AS IMPORTE_NETO,
            r.c_secuencia_per AS SEMANA,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            r.c_codigo_lug AS LP

        FROM [__AGROSMART_DB__].[dbo].[nomrecibo_hist] r

        UNION ALL

        /* NÓMINA ACTUAL */
        SELECT
            r.c_codigo_emp,
            r.v_nomtrabajador_emp,
            r.n_diastrabajados_rec,

            r.n_vierd_rec,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            r.n_sab_rec,
            r.n_dom_rec,
            r.n_lun_rec,
            r.n_mar_rec,
            r.n_mierd_rec,
            r.n_jue_rec,

            r.n_totaldeduc_rec,
            r.n_importeneto_rec,
            CONVERT(VARCHAR(4), @SemanaActual),
            r.c_codigo_lug

';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        FROM [__AGROSMART_DB__].[dbo].[nomrecibo] r

        WHERE TRY_CONVERT(INT, @Semana) = @SemanaActual
    ),

    Datos AS
    (
        SELECT
            r.*,

            aw.id_workGroup_vie,
            aw.id_workGroup_sab,
            aw.id_workGroup_dom,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            aw.id_workGroup_lun,
            aw.id_workGroup_mar,
            aw.id_workGroup_mie,
            aw.id_workGroup_jue

        FROM Recibos r

        OUTER APPLY
        (
            SELECT TOP 1
                aw.id_workGroup_vie,
                aw.id_workGroup_sab,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                aw.id_workGroup_dom,
                aw.id_workGroup_lun,
                aw.id_workGroup_mar,
                aw.id_workGroup_mie,
                aw.id_workGroup_jue

            FROM [SisUvex].[dbo].[Nom_EmployeeAttendanceWeekly] aw

            WHERE aw.id_employee = r.FOLIO
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'              AND TRY_CONVERT(INT, aw.c_sequence_per) =
                  TRY_CONVERT(INT, r.SEMANA)

        ) aw
    )

    SELECT
        r.FOLIO,
        r.NOMBRE,

        /* DÍAS TRABAJADOS */
        CASE
            WHEN @Cuadrilla <> '''' THEN
                (
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                    CASE WHEN r.id_workGroup_vie = @Cuadrilla
                         AND ISNULL(r.VIE_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
                    +
                    CASE WHEN r.id_workGroup_sab = @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                         AND ISNULL(r.SAB_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
                    +
                    CASE WHEN r.id_workGroup_dom = @Cuadrilla
                         AND ISNULL(r.DOM_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                    +
                    CASE WHEN r.id_workGroup_lun = @Cuadrilla
                         AND ISNULL(r.LUN_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
                    +
                    CASE WHEN r.id_workGroup_mar = @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                         AND ISNULL(r.MAR_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
                    +
                    CASE WHEN r.id_workGroup_mie = @Cuadrilla
                         AND ISNULL(r.MIE_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                    +
                    CASE WHEN r.id_workGroup_jue = @Cuadrilla
                         AND ISNULL(r.JUE_ORIGINAL, 0) > 0
                         THEN 1 ELSE 0 END
                )
            ELSE r.DT_ORIGINAL
        END AS DT,

        /* VIERNES */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_vie = @Cuadrilla
            THEN r.VIE_ORIGINAL
            ELSE 0
        END AS VIE,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_vie <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_vie IS NOT NULL
             AND ISNULL(r.VIE_ORIGINAL, 0) > 0
            THEN CONCAT(gv.v_nameWorkGroup, '' - $'',
                FORMAT(r.VIE_ORIGINAL, ''N2'', ''es-MX''))
        END AS VIE_OTRA,

        /* SÁBADO */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_sab = @Cuadrilla
            THEN r.SAB_ORIGINAL
            ELSE 0
        END AS SAB,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_sab <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_sab IS NOT NULL
             AND ISNULL(r.SAB_ORIGINAL, 0) > 0
            THEN CONCAT(gs.v_nameWorkGroup, '' - $'',
                FORMAT(r.SAB_ORIGINAL, ''N2'', ''es-MX''))
        END AS SAB_OTRA,

        /* DOMINGO */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_dom = @Cuadrilla
            THEN r.DOM_ORIGINAL
            ELSE 0
        END AS DOM,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_dom <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_dom IS NOT NULL
             AND ISNULL(r.DOM_ORIGINAL, 0) > 0
            THEN CONCAT(gd.v_nameWorkGroup, '' - $'',
                FORMAT(r.DOM_ORIGINAL, ''N2'', ''es-MX''))
        END AS DOM_OTRA,

        /* LUNES */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_lun = @Cuadrilla
            THEN r.LUN_ORIGINAL
            ELSE 0
        END AS LUN,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_lun <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_lun IS NOT NULL
             AND ISNULL(r.LUN_ORIGINAL, 0) > 0
            THEN CONCAT(gl.v_nameWorkGroup, '' - $'',
                FORMAT(r.LUN_ORIGINAL, ''N2'', ''es-MX''))
        END AS LUN_OTRA,

        /* MARTES */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_mar = @Cuadrilla
            THEN r.MAR_ORIGINAL
            ELSE 0
        END AS MAR,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_mar <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_mar IS NOT NULL
             AND ISNULL(r.MAR_ORIGINAL, 0) > 0
            THEN CONCAT(gma.v_nameWorkGroup, '' - $'',
                FORMAT(r.MAR_ORIGINAL, ''N2'', ''es-MX''))
        END AS MAR_OTRA,

        /* MIÉRCOLES */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_mie = @Cuadrilla
            THEN r.MIE_ORIGINAL
            ELSE 0
        END AS MIE,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_mie <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_mie IS NOT NULL
             AND ISNULL(r.MIE_ORIGINAL, 0) > 0
            THEN CONCAT(gmi.v_nameWorkGroup, '' - $'',
                FORMAT(r.MIE_ORIGINAL, ''N2'', ''es-MX''))
        END AS MIE_OTRA,

        /* JUEVES */
        CASE
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            WHEN @Cuadrilla = ''''
              OR r.id_workGroup_jue = @Cuadrilla
            THEN r.JUE_ORIGINAL
            ELSE 0
        END AS JUE,

        CASE
            WHEN @Cuadrilla <> ''''
             AND r.id_workGroup_jue <> @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'             AND r.id_workGroup_jue IS NOT NULL
             AND ISNULL(r.JUE_ORIGINAL, 0) > 0
            THEN CONCAT(gj.v_nameWorkGroup, '' - $'',
                FORMAT(r.JUE_ORIGINAL, ''N2'', ''es-MX''))
        END AS JUE_OTRA,

        /* TOTALES ORIGINALES */
       r.DESCTOS AS DESCTOS,
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        r.IMPORTE_NETO AS [IMPORTE NETO],
        r.SEMANA AS SEMANA,
        r.LP AS LP

    FROM Datos r

    /* NOMBRES REALES DE NOM_WORKGROUP */

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gv
        ON gv.id_workGroup = r.id_workGroup_vie

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gs
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        ON gs.id_workGroup = r.id_workGroup_sab

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gd
        ON gd.id_workGroup = r.id_workGroup_dom

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gl
        ON gl.id_workGroup = r.id_workGroup_lun

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gma
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        ON gma.id_workGroup = r.id_workGroup_mar

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gmi
        ON gmi.id_workGroup = r.id_workGroup_mie

    LEFT JOIN [SisUvex].[dbo].[Nom_WorkGroup] gj
        ON gj.id_workGroup = r.id_workGroup_jue

    WHERE
        TRY_CONVERT(INT, r.SEMANA) =
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'        TRY_CONVERT(INT, @Semana)

        AND
        (
            (
                @LugarPago <> ''''
                AND @Cuadrilla = ''''
                AND r.LP = @LugarPago
            )

            OR

            (
                @LugarPago = ''''
                AND @Cuadrilla <> ''''
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                AND
                (
                       r.id_workGroup_vie = @Cuadrilla
                    OR r.id_workGroup_sab = @Cuadrilla
                    OR r.id_workGroup_dom = @Cuadrilla
                    OR r.id_workGroup_lun = @Cuadrilla
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'                    OR r.id_workGroup_mar = @Cuadrilla
                    OR r.id_workGroup_mie = @Cuadrilla
                    OR r.id_workGroup_jue = @Cuadrilla
                )
            )

            OR

            (
                @LugarPago = ''''
                AND @Cuadrilla = ''''
';
    SET @sql_obj_sp_RevisarNomina = @sql_obj_sp_RevisarNomina + N'            )
        )

    ORDER BY
        TRY_CONVERT(INT, r.SEMANA) DESC,
        r.LP,
        r.NOMBRE;

END
';
    SET @sql_obj_sp_RevisarNomina = REPLACE(@sql_obj_sp_RevisarNomina, N'__AGROSMART_DB__', @ext_db_sp_RevisarNomina);
    EXEC(@sql_obj_sp_RevisarNomina);
END
ELSE
BEGIN
    PRINT N'AVISO: no se creo/actualizo PROCEDIMIENTO sp_RevisarNomina porque faltan objetos (nomrecibo, nomrecibo_hist) en AgroSmart_SanAndres y AgroSmart_SanAndresPruebas.';
END
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_UpdateAsistenciaManual
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateAsistenciaManual]
    @c_sequence_per CHAR(2),
    @d_startDate_per DATE,
    @d_endDate_per DATE,
    @id_employee CHAR(6),

    @c_vie CHAR(1),
    @id_workGroup_vie CHAR(4),
    @hour_vie CHAR(1),

    @c_sab CHAR(1),
    @id_workGroup_sab CHAR(4),
    @hour_sab CHAR(1),

    @c_dom CHAR(1),
    @id_workGroup_dom CHAR(4),
    @hour_dom CHAR(1),

    @c_lun CHAR(1),
    @id_workGroup_lun CHAR(4),
    @hour_lun CHAR(1),

    @c_mar CHAR(1),
    @id_workGroup_mar CHAR(4),
    @hour_mar CHAR(1),

    @c_mie CHAR(1),
    @id_workGroup_mie CHAR(4),
    @hour_mie CHAR(1),

    @c_jue CHAR(1),
    @id_workGroup_jue CHAR(4),
    @hour_jue CHAR(1),

    @user VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Nom_EmployeeAttendanceWeekly
        WHERE c_sequence_per = @c_sequence_per
          AND d_startDate_per = @d_startDate_per
          AND d_endDate_per = @d_endDate_per
          AND id_employee = @id_employee
    )
    BEGIN

        UPDATE dbo.Nom_EmployeeAttendanceWeekly
        SET
            -- VIERNES
            c_vie = @c_vie,
            id_workGroup_vie = @id_workGroup_vie,
            hour_vie = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_vie)), ''),
                @hour_vie
            ),

            -- SÁBADO
            c_sab = @c_sab,
            id_workGroup_sab = @id_workGroup_sab,
            hour_sab = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_sab)), ''),
                @hour_sab
            ),

            -- DOMINGO
            c_dom = @c_dom,
            id_workGroup_dom = @id_workGroup_dom,
            hour_dom = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_dom)), ''),
                @hour_dom
            ),

            -- LUNES
            c_lun = @c_lun,
            id_workGroup_lun = @id_workGroup_lun,
            hour_lun = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_lun)), ''),
                @hour_lun
            ),

            -- MARTES
            c_mar = @c_mar,
            id_workGroup_mar = @id_workGroup_mar,
            hour_mar = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_mar)), ''),
                @hour_mar
            ),

            -- MIÉRCOLES
            c_mie = @c_mie,
            id_workGroup_mie = @id_workGroup_mie,
            hour_mie = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_mie)), ''),
                @hour_mie
            ),

            -- JUEVES
            c_jue = @c_jue,
            id_workGroup_jue = @id_workGroup_jue,
            hour_jue = COALESCE(
                NULLIF(LTRIM(RTRIM(hour_jue)), ''),
                @hour_jue
            ),

            d_update = GETDATE(),
            userUpdate = @user

        WHERE c_sequence_per = @c_sequence_per
          AND d_startDate_per = @d_startDate_per
          AND d_endDate_per = @d_endDate_per
          AND id_employee = @id_employee;

    END
    ELSE
    BEGIN

        DECLARE @id_attendance CHAR(10);

        SELECT @id_attendance =
            RIGHT(
                '0000000000' +
                CAST(
                    ISNULL(
                        MAX(TRY_CONVERT(BIGINT, id_attendance)),
                        0
                    ) + 1
                    AS VARCHAR(10)
                ),
                10
            )
        FROM dbo.Nom_EmployeeAttendanceWeekly;

        INSERT INTO dbo.Nom_EmployeeAttendanceWeekly
        (
            id_attendance,
            c_sequence_per,
            d_startDate_per,
            d_endDate_per,
            id_employee,

            c_vie,
            id_workGroup_vie,
            hour_vie,

            c_sab,
            id_workGroup_sab,
            hour_sab,

            c_dom,
            id_workGroup_dom,
            hour_dom,

            c_lun,
            id_workGroup_lun,
            hour_lun,

            c_mar,
            id_workGroup_mar,
            hour_mar,

            c_mie,
            id_workGroup_mie,
            hour_mie,

            c_jue,
            id_workGroup_jue,
            hour_jue,

            d_create,
            userCreate
        )
        VALUES
        (
            @id_attendance,
            @c_sequence_per,
            @d_startDate_per,
            @d_endDate_per,
            @id_employee,

            @c_vie,
            @id_workGroup_vie,
            @hour_vie,

            @c_sab,
            @id_workGroup_sab,
            @hour_sab,

            @c_dom,
            @id_workGroup_dom,
            @hour_dom,

            @c_lun,
            @id_workGroup_lun,
            @hour_lun,

            @c_mar,
            @id_workGroup_mar,
            @hour_mar,

            @c_mie,
            @id_workGroup_mie,
            @hour_mie,

            @c_jue,
            @id_workGroup_jue,
            @hour_jue,

            GETDATE(),
            @user
        );

    END
END;
GO

-- [MODIFICADO] PROCEDIMIENTO: sp_UpdateEmployeeActivityFromWeekly
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateEmployeeActivityFromWeekly]
    @id_period CHAR(2),
    @c_sequence_per CHAR(2),
    @d_startDate_per DATE,
    @d_endDate_per DATE,

    @d_startDate_anterior DATE,
    @d_endDate_anterior DATE

AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- ==========================================
        -- ACTUALIZAR ACTIVIDAD DE EMPLEADOS
        -- ==========================================

        UPDATE L
        SET L.id_activity = A.id_activity

        FROM dbo.Nom_EmployeeAttendenceList AS L

        INNER JOIN dbo.Nom_EmployeeAttendanceWeekly AS W
            ON W.id_employee = L.id_employee

           AND W.d_startDate_per >= @d_startDate_anterior
           AND W.d_startDate_per < DATEADD(DAY, 1, @d_startDate_anterior)

           AND W.d_endDate_per >= @d_endDate_anterior
           AND W.d_endDate_per < DATEADD(DAY, 1, @d_endDate_anterior)

        CROSS APPLY
        (
            SELECT TOP 1
                V.id_activity

            FROM
            (
                VALUES
                    (1, W.id_activity_vie, W.c_vie),
                    (2, W.id_activity_sab, W.c_sab),
                    (3, W.id_activity_dom, W.c_dom),
                    (4, W.id_activity_lun, W.c_lun),
                    (5, W.id_activity_mar, W.c_mar),
                    (6, W.id_activity_mie, W.c_mie),
                    (7, W.id_activity_jue, W.c_jue)

            ) AS V(orden, id_activity, asistencia)

            WHERE V.asistencia = 1
              AND V.id_activity IS NOT NULL

            ORDER BY V.orden DESC

        ) AS A

        WHERE L.id_period = @id_period
          AND L.c_sequence_per = @c_sequence_per

          AND L.d_startDate_per >= @d_startDate_per
          AND L.d_startDate_per < DATEADD(DAY, 1, @d_startDate_per)

          AND L.d_endDate_per >= @d_endDate_per
          AND L.d_endDate_per < DATEADD(DAY, 1, @d_endDate_per);


        DECLARE @empleadosActualizados INT = @@ROWCOUNT;

        COMMIT TRANSACTION;

        SELECT @empleadosActualizados AS EmpleadosActualizados;

    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH
END;
GO

-- =============================================================================
-- 10. TRIGGERS (NUEVOS)
-- =============================================================================

-- [NUEVO] TRIGGER: TR_Sync_Deduccion_SisUvex
-- Depende de AgroSmart_SanAndres; si no existe usa AgroSmart_SanAndresPruebas.
DECLARE @ext_db_TR_Sync_Deduccion_SisUvex sysname = NULL;
IF DB_ID(N'AgroSmart_SanAndres') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndres.dbo.nomdeduccion') IS NOT NULL
    SET @ext_db_TR_Sync_Deduccion_SisUvex = N'AgroSmart_SanAndres';
ELSE IF DB_ID(N'AgroSmart_SanAndresPruebas') IS NOT NULL
   AND OBJECT_ID(N'AgroSmart_SanAndresPruebas.dbo.nomdeduccion') IS NOT NULL
    SET @ext_db_TR_Sync_Deduccion_SisUvex = N'AgroSmart_SanAndresPruebas';

IF @ext_db_TR_Sync_Deduccion_SisUvex IS NOT NULL
BEGIN
    DECLARE @sql_obj_TR_Sync_Deduccion_SisUvex nvarchar(max) = N'CREATE OR ALTER TRIGGER dbo.TR_Sync_Deduccion_SisUvex
ON dbo.Nom_Deduccion
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Evitar sincronización circular
    IF SESSION_CONTEXT(N''SyncDeduccion'') IS NOT NULL
        RETURN;

    EXEC sys.sp_set_session_context
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'        @key = N''SyncDeduccion'',
        @value = N''SisUvex'';

    BEGIN TRY

        -- 1. ELIMINAR DE AGROSMART
        DELETE A
        FROM __AGROSMART_DB__.dbo.nomdeduccion A
        INNER JOIN deleted D
            ON A.c_codigo_ded = D.id_deduccion
        LEFT JOIN inserted I
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            ON I.id_deduccion = D.id_deduccion
        WHERE I.id_deduccion IS NULL;


        -- 2. ACTUALIZAR EN AGROSMART
        UPDATE A
        SET
            A.v_descripcion_ded = I.v_descripcion_ded,
            A.c_ordenrecibo_ded = I.c_prioridad,
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            A.n_importefijo_ded = ISNULL(I.n_importefijo_ded, 0),
            A.c_codigo_cta = I.c_codigo_cta,
            A.c_activo_ded = I.c_activo_ded,
            A.c_usumod_ded = I.userUpdate,
            A.d_modifi_ded = GETDATE()
        FROM __AGROSMART_DB__.dbo.nomdeduccion A
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'        INNER JOIN inserted I
            ON A.c_codigo_ded = I.id_deduccion;


        -- 3. INSERTAR EN AGROSMART
        INSERT INTO __AGROSMART_DB__.dbo.nomdeduccion
        (
            c_codigo_ded,
            v_descripcion_ded,
            c_ordenrecibo_ded,
            n_importefijo_ded,
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            n_numsdf_ded,
            n_porcentajeper_ded,
            c_aplica_ded,
            c_criterio_ded,
            c_tipodesc_ded,
            c_codigo_usu,
            d_creacion_ded,
            c_codigo_cta,
            c_activo_ded,
            n_importedia_ded,
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            c_horasnormales_tab,
            c_nadomingo_tab,
            c_dispersar_ded
        )
        SELECT
            I.id_deduccion,
            I.v_descripcion_ded,
            I.c_prioridad,
            ISNULL(I.n_importefijo_ded, 0),
            0.00,
            0.00,
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            ''F'',
            ''T'',
            ''I'',
            I.userCreate,
            GETDATE(),
            I.c_codigo_cta,
            I.c_activo_ded,
            0.00,
            NULL,
            NULL,
            NULL
        FROM inserted I
        WHERE NOT EXISTS
        (
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'            SELECT 1
            FROM __AGROSMART_DB__.dbo.nomdeduccion A
            WHERE A.c_codigo_ded = I.id_deduccion
        );


        -- Liberar bandera
        EXEC sys.sp_set_session_context
            @key = N''SyncDeduccion'',
            @value = NULL;

    END TRY
    BEGIN CATCH

';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = @sql_obj_TR_Sync_Deduccion_SisUvex + N'        EXEC sys.sp_set_session_context
            @key = N''SyncDeduccion'',
            @value = NULL;

        THROW;

    END CATCH
END;
';
    SET @sql_obj_TR_Sync_Deduccion_SisUvex = REPLACE(@sql_obj_TR_Sync_Deduccion_SisUvex, N'__AGROSMART_DB__', @ext_db_TR_Sync_Deduccion_SisUvex);
    EXEC(@sql_obj_TR_Sync_Deduccion_SisUvex);
END
ELSE
BEGIN
    PRINT N'AVISO: no se creo/actualizo TRIGGER TR_Sync_Deduccion_SisUvex porque faltan objetos (nomdeduccion) en AgroSmart_SanAndres y AgroSmart_SanAndresPruebas.';
END
GO

-- [NUEVO] TRIGGER: trg_Ast_FuelingInvoiceRecord_UpdateStation
GO
/*
    Triggers: mantienen Ast_FuelingStation.n_level y n_counter con el dato
    del ULTIMO registro capturado, sin importar de cual tabla venga:

      - Ast_FuelingInvoiceRecord:
            n_level   = COALESCE(n_levelFinal, n_levelStart)
            n_counter = COALESCE(n_counterFinal, n_counterStart)
      - Ast_TankRefill:
            n_level   = n_levelAfter
            n_counter = n_counter (puede ser NULL; si es NULL no pisa el contador)

    "Ultimo" se determina por la FECHA DEL EVENTO (no la de captura):
      - Ast_FuelingInvoiceRecord: d_recordDay + hora (d_recordHourFinal si ya
        hay lectura final, si no d_recordHourStart).
      - Ast_TankRefill: d_record.
    La fecha de captura COALESCE(d_update, d_create) solo desempata eventos
    con la misma fecha/hora. Asi, modificar un registro de un dia anterior
    NO pisa a la estacion si existen registros con fecha posterior.

    Ambos triggers recalculan desde las dos tablas (solo filas c_active = '1'),
    por lo que tambien funcionan al desactivar o borrar registros.
*/

CREATE OR ALTER TRIGGER [dbo].[trg_Ast_FuelingInvoiceRecord_UpdateStation]
ON [dbo].[Ast_FuelingInvoiceRecord]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Estaciones TABLE (id_fuelingStation char(2) PRIMARY KEY);
    INSERT INTO @Estaciones (id_fuelingStation)
    SELECT id_fuelingStation FROM inserted
    UNION
    SELECT id_fuelingStation FROM deleted;

    IF NOT EXISTS (SELECT 1 FROM @Estaciones)
        RETURN;

    ;WITH Lecturas AS (
        SELECT r.id_fuelingStation,
               COALESCE(r.n_levelFinal, r.n_levelStart)                            AS n_level,
               CAST(COALESCE(r.n_counterFinal, r.n_counterStart) AS numeric(10,2)) AS n_counter,
               -- Fecha del evento: dia del registro + hora de la lectura vigente
               CAST(CAST(r.d_recordDay AS date) AS datetime)
                 + CAST(CAST(CASE WHEN r.n_levelFinal IS NOT NULL
                                  THEN COALESCE(r.d_recordHourFinal, r.d_recordHourStart)
                                  ELSE r.d_recordHourStart
                             END AS time) AS datetime)                             AS d_evento,
               COALESCE(r.d_update, r.d_create)                                    AS d_captura
        FROM dbo.Ast_FuelingInvoiceRecord r
        INNER JOIN @Estaciones e ON e.id_fuelingStation = r.id_fuelingStation
        WHERE r.c_active = '1'
        UNION ALL
        SELECT t.id_fuelingStation,
               t.n_levelAfter,
               CAST(t.n_counter AS numeric(10,2)),
               t.d_record,
               COALESCE(t.d_update, t.d_create)
        FROM dbo.Ast_TankRefill t
        INNER JOIN @Estaciones e ON e.id_fuelingStation = t.id_fuelingStation
        WHERE t.c_active = '1'
    ),
    UltimoNivel AS (
        SELECT id_fuelingStation, n_level,
               ROW_NUMBER() OVER (PARTITION BY id_fuelingStation
                                  ORDER BY d_evento DESC, d_captura DESC) AS rn
        FROM Lecturas
    ),
    UltimoContador AS (
        SELECT id_fuelingStation, n_counter,
               ROW_NUMBER() OVER (PARTITION BY id_fuelingStation
                                  ORDER BY d_evento DESC, d_captura DESC) AS rn
        FROM Lecturas
        WHERE n_counter IS NOT NULL
    )
    UPDATE fs
    SET fs.n_level   = un.n_level,
        fs.n_counter = COALESCE(uc.n_counter, fs.n_counter)
    FROM dbo.Ast_FuelingStation fs
    INNER JOIN UltimoNivel un
        ON un.id_fuelingStation = fs.id_fuelingStation AND un.rn = 1
    LEFT JOIN UltimoContador uc
        ON uc.id_fuelingStation = fs.id_fuelingStation AND uc.rn = 1;
END
GO

-- [NUEVO] TRIGGER: trg_Ast_FuelingRecord_VehicleOrigin
GO
-- =============================================================
-- 4. Trigger: infiere el origen cuando el cliente no lo manda.
--
--    * INSERT vía SP (app vieja y nueva): llega solo id_vehicle crudo con los
--      tres orígenes en NULL → se infiere (interno → troque → remolque).
--    * UPDATE de la app/API nueva que escribe el origen explícito: el trigger
--      NO lo pisa (la condición del WHERE no se cumple).
--    * UPDATE de la app vieja que cambia id_vehicle sin tocar el origen:
--      se re-infiere para que no quede desfasado.
--
--    Nota: si algún día un id de Ast_Vehicle coincide con un id de Pack_Truck,
--    la inferencia prefiere el interno. Solo afecta a apps viejas; la app
--    actualizada siempre manda el origen explícito.
-- =============================================================
CREATE OR ALTER TRIGGER [dbo].[trg_Ast_FuelingRecord_VehicleOrigin]
ON [dbo].[Ast_FuelingRecord]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Evitar re-entrada (el propio trigger hace UPDATE sobre la tabla)
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;

    UPDATE fr
    SET fr.[id_vehicleInt]       = res.[id_vehicleInt],
        fr.[id_truck]            = res.[id_truck],
        fr.[id_freightContainer] = res.[id_freightContainer]
    FROM [dbo].[Ast_FuelingRecord] AS fr
    INNER JOIN inserted AS i
        ON i.[id_dieselRecord] = fr.[id_dieselRecord]
    LEFT JOIN deleted AS d
        ON d.[id_dieselRecord] = i.[id_dieselRecord]
    CROSS APPLY (
        SELECT
            v.[id_vehicle] AS [id_vehicleInt],
            CASE WHEN v.[id_vehicle] IS NULL THEN t.[id_truck] END AS [id_truck],
            CASE WHEN v.[id_vehicle] IS NULL AND t.[id_truck] IS NULL
                 THEN fc.[id_freightContainer] END AS [id_freightContainer]
        FROM (SELECT RTRIM(i.[id_vehicle]) AS [raw]) AS r
        LEFT JOIN [dbo].[Ast_Vehicle] AS v
            ON v.[id_vehicle] = TRY_CAST(r.[raw] AS int)
        LEFT JOIN [dbo].[Pack_Truck] AS t
            ON t.[id_truck] = r.[raw]
        LEFT JOIN [dbo].[Pack_FreightContainer] AS fc
            ON fc.[id_freightContainer] = r.[raw]
    ) AS res
    WHERE
        -- Caso 1: no llegó origen explícito (INSERT vía SP, o fila sin resolver)
        (i.[id_vehicleInt] IS NULL AND i.[id_truck] IS NULL AND i.[id_freightContainer] IS NULL)
        OR
        -- Caso 2: app vieja cambió id_vehicle sin tocar el origen → re-inferir
        (d.[id_dieselRecord] IS NOT NULL
         AND ISNULL(RTRIM(d.[id_vehicle]), '') <> ISNULL(RTRIM(i.[id_vehicle]), '')
         AND ISNULL(d.[id_vehicleInt], -1) = ISNULL(i.[id_vehicleInt], -1)
         AND ISNULL(d.[id_truck], '') = ISNULL(i.[id_truck], '')
         AND ISNULL(d.[id_freightContainer], '') = ISNULL(i.[id_freightContainer], ''));
END
GO

-- [NUEVO] TRIGGER: trg_Ast_FuelingStation_ComputeVolume
GO
/* =====================================================================
   5. TRIGGER: Ast_FuelingStation
      Cada vez que cambia n_level (o la geometria del tanque) se
      recalcula n_levelLiters.
      (El trigger existente trg_Ast_TankRefill_UpdateStation y el de
      Ast_FuelingInvoiceRecord actualizan n_level, lo que dispara este
      trigger en cadena; la actualizacion interna solo toca n_levelLiters,
      por lo que no se re-dispara en ciclo.)
   ===================================================================== */
CREATE OR ALTER TRIGGER [dbo].[trg_Ast_FuelingStation_ComputeVolume]
ON [dbo].[Ast_FuelingStation]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT ( UPDATE(n_level)
          OR UPDATE(n_lengthInches) OR UPDATE(n_radiusInches)
          OR UPDATE(n_thicknessInches) OR UPDATE(n_dropCms)
          OR UPDATE(n_minLevelCms) OR UPDATE(n_maxLevelCms) )
        RETURN;

    UPDATE fs
    SET fs.n_levelLiters = dbo.fn_Ast_TankVolumeLiters(fs.id_fuelingStation, fs.n_level)
    FROM dbo.Ast_FuelingStation fs
    INNER JOIN inserted i ON i.id_fuelingStation = fs.id_fuelingStation;
END
GO

-- [NUEVO] TRIGGER: trg_Ast_TankRefill_ComputeVolume
GO
/* =====================================================================
   6. TRIGGER: Ast_TankRefill
      Cada vez que cambian n_levelBefore / n_levelAfter se recalculan
      n_litersBefore / n_litersAfter (n_litersMeasured se deriva solo).
   ===================================================================== */
CREATE OR ALTER TRIGGER [dbo].[trg_Ast_TankRefill_ComputeVolume]
ON [dbo].[Ast_TankRefill]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT (UPDATE(n_levelBefore) OR UPDATE(n_levelAfter) OR UPDATE(id_fuelingStation))
        RETURN;

    UPDATE t
    SET t.n_litersBefore = dbo.fn_Ast_TankVolumeLiters(t.id_fuelingStation, t.n_levelBefore),
        t.n_litersAfter  = dbo.fn_Ast_TankVolumeLiters(t.id_fuelingStation, t.n_levelAfter)
    FROM dbo.Ast_TankRefill t
    INNER JOIN inserted i ON i.id_tankRefill = t.id_tankRefill;
END
GO

-- [NUEVO] TRIGGER: trg_Ast_TankRefill_UpdateStation
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Ast_TankRefill_UpdateStation]
ON [dbo].[Ast_TankRefill]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Estaciones TABLE (id_fuelingStation char(2) PRIMARY KEY);
    INSERT INTO @Estaciones (id_fuelingStation)
    SELECT id_fuelingStation FROM inserted
    UNION
    SELECT id_fuelingStation FROM deleted;

    IF NOT EXISTS (SELECT 1 FROM @Estaciones)
        RETURN;

    ;WITH Lecturas AS (
        SELECT r.id_fuelingStation,
               COALESCE(r.n_levelFinal, r.n_levelStart)                            AS n_level,
               CAST(COALESCE(r.n_counterFinal, r.n_counterStart) AS numeric(10,2)) AS n_counter,
               -- Fecha del evento: dia del registro + hora de la lectura vigente
               CAST(CAST(r.d_recordDay AS date) AS datetime)
                 + CAST(CAST(CASE WHEN r.n_levelFinal IS NOT NULL
                                  THEN COALESCE(r.d_recordHourFinal, r.d_recordHourStart)
                                  ELSE r.d_recordHourStart
                             END AS time) AS datetime)                             AS d_evento,
               COALESCE(r.d_update, r.d_create)                                    AS d_captura
        FROM dbo.Ast_FuelingInvoiceRecord r
        INNER JOIN @Estaciones e ON e.id_fuelingStation = r.id_fuelingStation
        WHERE r.c_active = '1'
        UNION ALL
        SELECT t.id_fuelingStation,
               t.n_levelAfter,
               CAST(t.n_counter AS numeric(10,2)),
               t.d_record,
               COALESCE(t.d_update, t.d_create)
        FROM dbo.Ast_TankRefill t
        INNER JOIN @Estaciones e ON e.id_fuelingStation = t.id_fuelingStation
        WHERE t.c_active = '1'
    ),
    UltimoNivel AS (
        SELECT id_fuelingStation, n_level,
               ROW_NUMBER() OVER (PARTITION BY id_fuelingStation
                                  ORDER BY d_evento DESC, d_captura DESC) AS rn
        FROM Lecturas
    ),
    UltimoContador AS (
        SELECT id_fuelingStation, n_counter,
               ROW_NUMBER() OVER (PARTITION BY id_fuelingStation
                                  ORDER BY d_evento DESC, d_captura DESC) AS rn
        FROM Lecturas
        WHERE n_counter IS NOT NULL
    )
    UPDATE fs
    SET fs.n_level   = un.n_level,
        fs.n_counter = COALESCE(uc.n_counter, fs.n_counter)
    FROM dbo.Ast_FuelingStation fs
    INNER JOIN UltimoNivel un
        ON un.id_fuelingStation = fs.id_fuelingStation AND un.rn = 1
    LEFT JOIN UltimoContador uc
        ON uc.id_fuelingStation = fs.id_fuelingStation AND uc.rn = 1;
END
GO

-- =============================================================================
-- FIN DEL SCRIPT
-- =============================================================================
