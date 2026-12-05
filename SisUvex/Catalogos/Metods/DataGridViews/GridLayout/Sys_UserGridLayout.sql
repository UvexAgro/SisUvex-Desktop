-- Acomodo de columnas por usuario (orden, visibilidad, congelado y ancho por plataforma).
-- v_layoutJson es independiente de la plataforma; ver GridLayout.cs para el formato.
IF OBJECT_ID('dbo.Sys_UserGridLayout', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sys_UserGridLayout (
        id_user       VARCHAR(20)   NOT NULL,
        v_gridKey     VARCHAR(150)  NOT NULL,
        v_layoutJson  NVARCHAR(MAX) NOT NULL,
        d_update      DATETIME2(0)  NOT NULL CONSTRAINT DF_Sys_UserGridLayout_d_update DEFAULT SYSDATETIME(),
        CONSTRAINT PK_Sys_UserGridLayout PRIMARY KEY (id_user, v_gridKey),
        CONSTRAINT CK_Sys_UserGridLayout_json CHECK (ISJSON(v_layoutJson) = 1)
    );
END
