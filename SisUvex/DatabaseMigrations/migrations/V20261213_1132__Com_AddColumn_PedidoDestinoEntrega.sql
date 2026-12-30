-- COM-31 / COM-33: destino al entregar pedido (cabecera Com_Pedido, no ítem).
-- Idempotente: columnas y FKs se agregan solo si faltan.
-- tipo_destino: ALMACEN | EMPLEADO (no ambos a la vez).
-- IdWarehouse  -> id_warehouse char(4)  FK Pack_Warehouses(id_warehouses)
-- IdEmployeeRecibe -> id_employee_recibe varchar(6) FK Nom_Employees(id_employee)
-- Snapshot listados -> destino_texto

IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NULL
    RAISERROR(N'dbo.Com_Pedido no existe. Ejecutar tablas Com_* antes de este ALTER.', 16, 1);
GO

IF COL_LENGTH(N'dbo.Com_Pedido', N'tipo_destino') IS NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD tipo_destino VARCHAR(20) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_Pedido', N'id_warehouse') IS NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD id_warehouse CHAR(4) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_Pedido', N'id_employee_recibe') IS NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD id_employee_recibe VARCHAR(6) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_Pedido', N'destino_texto') IS NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD destino_texto NVARCHAR(200) NULL;
END
GO

IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'tipo_destino') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_Pedido_tipo_destino'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_Pedido')
)
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD CONSTRAINT CK_Com_Pedido_tipo_destino
        CHECK (
            tipo_destino IS NULL
            OR tipo_destino IN (N'ALMACEN', N'EMPLEADO')
        );
END
GO

IF OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'tipo_destino') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'id_warehouse') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'id_employee_recibe') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_Pedido_destino_xor'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_Pedido')
)
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD CONSTRAINT CK_Com_Pedido_destino_xor
        CHECK (
            (
                tipo_destino IS NULL
                AND id_warehouse IS NULL
                AND id_employee_recibe IS NULL
            )
            OR (
                tipo_destino = N'ALMACEN'
                AND id_warehouse IS NOT NULL
                AND id_employee_recibe IS NULL
            )
            OR (
                tipo_destino = N'EMPLEADO'
                AND id_employee_recibe IS NOT NULL
                AND id_warehouse IS NULL
            )
        );
END
GO

IF OBJECT_ID(N'dbo.Pack_Warehouses', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'id_warehouse') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_Pedido_Pack_Warehouses')
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD CONSTRAINT FK_Com_Pedido_Pack_Warehouses
            FOREIGN KEY (id_warehouse)
            REFERENCES dbo.Pack_Warehouses (id_warehouses);
END
GO

IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_Pedido', N'id_employee_recibe') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_Pedido_Nom_Employees_Recibe')
BEGIN
    ALTER TABLE dbo.Com_Pedido
        ADD CONSTRAINT FK_Com_Pedido_Nom_Employees_Recibe
            FOREIGN KEY (id_employee_recibe)
            REFERENCES dbo.Nom_Employees (id_employee);
END
GO
