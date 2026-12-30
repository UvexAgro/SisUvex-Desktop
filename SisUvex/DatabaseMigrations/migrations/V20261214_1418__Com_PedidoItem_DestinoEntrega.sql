-- COM-38: destino de entrega a nivel ítem + líneas de entrega parcial.
-- Idempotente: columnas / tabla / FKs / checks solo si faltan.
--
-- Com_PedidoItem (último destino del ítem, para listado UI):
--   tipo_destino, id_warehouse, id_employee_recibe, destino_texto
--   cantidad_entregada (si falta; pendiente = cantidad - cantidad_entregada, sin columna)
--
-- Com_PedidoItemEntrega (una fila por entrega parcial; permite otro destino en re-entrega):
--   cantidad de ESA entrega + mismo juego de destino
--
-- tipo_destino: ALMACEN | EMPLEADO (no ambos a la vez).
-- Cabecera Com_Pedido.*destino* no se toca (compat expand/contract).

IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NULL
    RAISERROR(N'dbo.Com_PedidoItem no existe. Ejecutar tablas Com_* antes de este ALTER.', 16, 1);
GO

/* ---- cantidad_entregada (COM-24) por si la sede no la tiene ---- */
IF COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad_entregada') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD cantidad_entregada DECIMAL(18,3) NOT NULL
            CONSTRAINT DF_Com_PedidoItem_cant_ent DEFAULT (0);
END
GO

/* ---- Destino en ítem (último / vigente para card de ítems) ---- */
IF COL_LENGTH(N'dbo.Com_PedidoItem', N'tipo_destino') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD tipo_destino VARCHAR(20) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_PedidoItem', N'id_warehouse') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD id_warehouse CHAR(4) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_PedidoItem', N'id_employee_recibe') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD id_employee_recibe VARCHAR(6) NULL;
END
GO

IF COL_LENGTH(N'dbo.Com_PedidoItem', N'destino_texto') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD destino_texto NVARCHAR(200) NULL;
END
GO

IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'tipo_destino') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_PedidoItem_tipo_destino'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
)
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT CK_Com_PedidoItem_tipo_destino
        CHECK (
            tipo_destino IS NULL
            OR tipo_destino IN (N'ALMACEN', N'EMPLEADO')
        );
END
GO

IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'tipo_destino') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'id_warehouse') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'id_employee_recibe') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_PedidoItem_destino_xor'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
)
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT CK_Com_PedidoItem_destino_xor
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
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'id_warehouse') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_PedidoItem_Pack_Warehouses')
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT FK_Com_PedidoItem_Pack_Warehouses
            FOREIGN KEY (id_warehouse)
            REFERENCES dbo.Pack_Warehouses (id_warehouses);
END
GO

IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'id_employee_recibe') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_PedidoItem_Nom_Employees_Recibe')
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT FK_Com_PedidoItem_Nom_Employees_Recibe
            FOREIGN KEY (id_employee_recibe)
            REFERENCES dbo.Nom_Employees (id_employee);
END
GO

/* ---- Líneas de entrega por ítem (parciales / multi-destino) ---- */
IF OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_Pedido', N'U') IS NOT NULL
BEGIN
    CREATE TABLE dbo.Com_PedidoItemEntrega
    (
        id_pedido_item_entrega BIGINT IDENTITY(1,1) NOT NULL,
        id_pedido_item         BIGINT         NOT NULL,
        id_pedido              BIGINT         NOT NULL,
        cantidad               DECIMAL(18,3)  NOT NULL,
        tipo_destino           VARCHAR(20)    NOT NULL,
        id_warehouse           CHAR(4)        NULL,
        id_employee_recibe     VARCHAR(6)     NULL,
        destino_texto          NVARCHAR(200)  NULL,
        d_entrega              DATETIME2(7)   NOT NULL
            CONSTRAINT DF_Com_PedidoItemEntrega_d_ent DEFAULT (SYSUTCDATETIME()),
        v_usucrea              NVARCHAR(100)  NULL,
        notas                  NVARCHAR(500)  NULL,
        CONSTRAINT PK_Com_PedidoItemEntrega PRIMARY KEY CLUSTERED (id_pedido_item_entrega ASC),
        CONSTRAINT FK_Com_PedidoItemEntrega_Item
            FOREIGN KEY (id_pedido_item) REFERENCES dbo.Com_PedidoItem (id_pedido_item),
        CONSTRAINT FK_Com_PedidoItemEntrega_Pedido
            FOREIGN KEY (id_pedido) REFERENCES dbo.Com_Pedido (id_pedido),
        CONSTRAINT CK_Com_PedidoItemEntrega_cantidad
            CHECK (cantidad > 0),
        CONSTRAINT CK_Com_PedidoItemEntrega_tipo_destino
            CHECK (tipo_destino IN (N'ALMACEN', N'EMPLEADO')),
        CONSTRAINT CK_Com_PedidoItemEntrega_destino_xor
            CHECK (
                (
                    tipo_destino = N'ALMACEN'
                    AND id_warehouse IS NOT NULL
                    AND id_employee_recibe IS NULL
                )
                OR (
                    tipo_destino = N'EMPLEADO'
                    AND id_employee_recibe IS NOT NULL
                    AND id_warehouse IS NULL
                )
            )
    );

    CREATE NONCLUSTERED INDEX IX_Com_PedidoItemEntrega_item
        ON dbo.Com_PedidoItemEntrega (id_pedido_item, d_entrega DESC);

    CREATE NONCLUSTERED INDEX IX_Com_PedidoItemEntrega_pedido
        ON dbo.Com_PedidoItemEntrega (id_pedido, d_entrega DESC);
END
GO

IF OBJECT_ID(N'dbo.Pack_Warehouses', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItemEntrega', N'id_warehouse') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_PedidoItemEntrega_Pack_Warehouses')
BEGIN
    ALTER TABLE dbo.Com_PedidoItemEntrega
        ADD CONSTRAINT FK_Com_PedidoItemEntrega_Pack_Warehouses
            FOREIGN KEY (id_warehouse)
            REFERENCES dbo.Pack_Warehouses (id_warehouses);
END
GO

IF OBJECT_ID(N'dbo.Nom_Employees', N'U') IS NOT NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItemEntrega', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItemEntrega', N'id_employee_recibe') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Com_PedidoItemEntrega_Nom_Employees_Recibe')
BEGIN
    ALTER TABLE dbo.Com_PedidoItemEntrega
        ADD CONSTRAINT FK_Com_PedidoItemEntrega_Nom_Employees_Recibe
            FOREIGN KEY (id_employee_recibe)
            REFERENCES dbo.Nom_Employees (id_employee);
END
GO
