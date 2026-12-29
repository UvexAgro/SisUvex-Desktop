-- COM-43 / COM-45: cancelación parcial por ítem.
-- Idempotente: columnas / defaults / checks solo si faltan.
--
-- Com_PedidoItem:
--   cantidad_cancelada DECIMAL(18,3) NOT NULL DEFAULT 0
--   pendiente efectivo = cantidad - cantidad_entregada - cantidad_cancelada
--   invariante: cantidad_entregada + cantidad_cancelada <= cantidad
--
-- cantidad_entregada se asegura si falta (COM-24 / COM-38) porque el check depende de ella.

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

/* ---- cantidad_cancelada (COM-45) ---- */
IF COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad_cancelada') IS NULL
   AND OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD cantidad_cancelada DECIMAL(18,3) NOT NULL
            CONSTRAINT DF_Com_PedidoItem_cant_canc DEFAULT (0);
END
GO

IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad_cancelada') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_PedidoItem_cant_canc'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
)
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT CK_Com_PedidoItem_cant_canc
        CHECK (cantidad_cancelada >= 0);
END
GO

IF OBJECT_ID(N'dbo.Com_PedidoItem', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad_entregada') IS NOT NULL
   AND COL_LENGTH(N'dbo.Com_PedidoItem', N'cantidad_cancelada') IS NOT NULL
   AND NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Com_PedidoItem_cant_ent_canc'
      AND parent_object_id = OBJECT_ID(N'dbo.Com_PedidoItem')
)
BEGIN
    ALTER TABLE dbo.Com_PedidoItem
        ADD CONSTRAINT CK_Com_PedidoItem_cant_ent_canc
        CHECK (cantidad_entregada + cantidad_cancelada <= cantidad);
END
GO
