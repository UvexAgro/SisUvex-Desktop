/* ============================================================================
   Export-Schema.sql
   ----------------------------------------------------------------------------
   Devuelve UN solo result set en formato TSV con el esquema de la base de datos
   actual (la base a la que apunta la conexión). No modifica nada.

   Categorías exportadas:
     TABLA            una fila por columna (tipo, null, identidad, PK, FK, default)
     LLAVE_PRIMARIA   una fila por columna de cada PK (nombre de constraint)
     LLAVE_FORANEA    una fila por columna de cada FK (tabla/columna referenciada)
     INDICE           una fila por columna llave de cada índice no-PK
     VISTA            definición completa
     FUNCION (...)    definición completa (se conserva el tipo en la categoría)
     PROCEDIMIENTO    definición completa
     TRIGGER          definición completa y objeto padre (tabla/vista)
     SECUENCIA        metadatos + definición resumida
     SINONIMO         objeto base
     TIPO             tipos de usuario (alias de tipo)

   Uso recomendado (desde la raíz del repositorio):
     .\sql\schema\Export-Schema.ps1 -Server localhost\SQLEXPRESS -Database SisUvex

   Uso manual con sqlcmd (ejemplo):
     sqlcmd -S localhost\SQLEXPRESS -d SisUvex -E -f 65001 -s "`t" -W -y 0 ^
            -i sql\schema\Export-Schema.sql -o schema.txt

   Notas:
     - Se excluyen objetos de sistema y de is_ms_shipped = 1.
     - `definicion_objeto` puede venir NULL (objetos cifrados / sin permiso VIEW
       DEFINITION). Para obtener todas las definiciones el login debe tener
       permiso VIEW DEFINITION sobre la base.
     - Las definiciones pueden contener saltos de línea; el registro se
       regenera con: python sql\schema\update_schema_registry.py <archivo>
   ============================================================================ */

SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

IF OBJECT_ID('tempdb..#schema_export') IS NOT NULL
    DROP TABLE #schema_export;

CREATE TABLE #schema_export
(
    categoria               nvarchar(100)  NULL,
    esquema                 nvarchar(128)  NULL,
    objeto                  nvarchar(128)  NULL,
    objeto_padre            nvarchar(300)  NULL,
    orden_col               int            NULL,
    columna                 nvarchar(128)  NULL,
    tipo_dato               nvarchar(128)  NULL,
    longitud_precision      nvarchar(50)   NULL,
    nullable                nvarchar(20)   NULL,
    identidad               nvarchar(20)   NULL,
    es_pk                   nvarchar(10)   NULL,
    es_fk                   nvarchar(10)   NULL,
    fk_tabla_referenciada   nvarchar(300)  NULL,
    fk_columna_referenciada nvarchar(128)  NULL,
    nombre_constraint       nvarchar(128)  NULL,
    definicion_objeto       nvarchar(max)  NULL
);

/* ---------------------------------------------------------------------------
   1) TABLA: una fila por columna
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'TABLA',
    s.name,
    t.name,
    NULL,
    c.column_id,
    c.name,
    ty.name,
    CASE
        WHEN ty.name IN (N'nvarchar', N'nchar') AND c.max_length = -1
            THEN N'MAX'
        WHEN ty.name IN (N'nvarchar', N'nchar') AND c.max_length > 0
            THEN CONVERT(nvarchar(50), c.max_length / 2)
        WHEN ty.name IN (N'varchar', N'char', N'varbinary', N'binary') AND c.max_length = -1
            THEN N'MAX'
        WHEN ty.name IN (N'varchar', N'char', N'varbinary', N'binary')
            THEN CONVERT(nvarchar(50), c.max_length)
        WHEN ty.name IN (N'decimal', N'numeric')
            THEN CONVERT(nvarchar(50), c.precision) + N',' + CONVERT(nvarchar(50), c.scale)
        WHEN ty.name IN (N'datetime2', N'time', N'datetimeoffset')
            THEN CONVERT(nvarchar(50), c.scale)
        WHEN ty.name IN (N'float', N'real')
            THEN CONVERT(nvarchar(50), c.precision)
        ELSE NULL
    END AS longitud_precision,
    CASE WHEN c.is_nullable = 1 THEN N'SI' ELSE N'NO' END,
    CASE WHEN c.is_identity = 1 THEN N'SI' ELSE N'NO' END,
    CASE WHEN pk.nombre_constraint IS NOT NULL THEN N'PK' ELSE N'' END,
    CASE WHEN fk.nombre_constraint IS NOT NULL THEN N'FK' ELSE N'' END,
    fk.ref_tabla,
    fk.ref_columna,
    COALESCE(fk.nombre_constraint, pk.nombre_constraint),
    CASE
        WHEN c.is_computed = 1
            THEN N'COMPUTED: ' + cc.definition
        WHEN dc.definition IS NOT NULL
            THEN N'DEFAULT: ' + dc.definition
        ELSE NULL
    END
FROM sys.tables AS t
JOIN sys.schemas AS s
    ON s.schema_id = t.schema_id
JOIN sys.columns AS c
    ON c.object_id = t.object_id
JOIN sys.types AS ty
    ON ty.user_type_id = c.user_type_id
OUTER APPLY
(
    SELECT TOP (1) i.name AS nombre_constraint
    FROM sys.index_columns AS ic
    JOIN sys.indexes AS i
        ON i.object_id = ic.object_id
       AND i.index_id = ic.index_id
    WHERE ic.object_id = c.object_id
      AND ic.column_id = c.column_id
      AND ic.is_included_column = 0
      AND i.is_primary_key = 1
) AS pk
OUTER APPLY
(
    SELECT TOP (1)
        fk.name AS nombre_constraint,
        rs.name + N'.' + rt.name AS ref_tabla,
        rc.name AS ref_columna
    FROM sys.foreign_key_columns AS fkc
    JOIN sys.foreign_keys AS fk
        ON fk.object_id = fkc.constraint_object_id
    JOIN sys.tables AS rt
        ON rt.object_id = fkc.referenced_object_id
    JOIN sys.schemas AS rs
        ON rs.schema_id = rt.schema_id
    JOIN sys.columns AS rc
        ON rc.object_id = fkc.referenced_object_id
       AND rc.column_id = fkc.referenced_column_id
    WHERE fkc.parent_object_id = c.object_id
      AND fkc.parent_column_id = c.column_id
    ORDER BY fk.name, fkc.constraint_column_id
) AS fk
OUTER APPLY
(
    SELECT TOP (1) cc.definition
    FROM sys.computed_columns AS cc
    WHERE cc.object_id = c.object_id
      AND cc.column_id = c.column_id
) AS cc
OUTER APPLY
(
    SELECT TOP (1) dc.definition
    FROM sys.default_constraints AS dc
    WHERE dc.parent_object_id = c.object_id
      AND dc.parent_column_id = c.column_id
) AS dc
WHERE t.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   2) LLAVE_PRIMARIA: una fila por columna de la PK
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'LLAVE_PRIMARIA',
    s.name,
    t.name,
    NULL,
    ic.key_ordinal,
    c.name,
    NULL, NULL, NULL, NULL,
    N'PK',
    N'',
    NULL, NULL,
    i.name,
    NULL
FROM sys.tables AS t
JOIN sys.schemas AS s
    ON s.schema_id = t.schema_id
JOIN sys.indexes AS i
    ON i.object_id = t.object_id
   AND i.is_primary_key = 1
JOIN sys.index_columns AS ic
    ON ic.object_id = i.object_id
   AND ic.index_id = i.index_id
   AND ic.is_included_column = 0
JOIN sys.columns AS c
    ON c.object_id = ic.object_id
   AND c.column_id = ic.column_id
WHERE t.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   3) LLAVE_FORANEA: una fila por columna de cada FK
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'LLAVE_FORANEA',
    s.name,
    t.name,
    rs.name + N'.' + rt.name,
    fkc.constraint_column_id,
    c.name,
    NULL, NULL, NULL, NULL,
    N'',
    N'FK',
    rs.name + N'.' + rt.name,
    rc.name,
    fk.name,
    NULL
FROM sys.foreign_keys AS fk
JOIN sys.tables AS t
    ON t.object_id = fk.parent_object_id
JOIN sys.schemas AS s
    ON s.schema_id = t.schema_id
JOIN sys.tables AS rt
    ON rt.object_id = fk.referenced_object_id
JOIN sys.schemas AS rs
    ON rs.schema_id = rt.schema_id
JOIN sys.foreign_key_columns AS fkc
    ON fkc.constraint_object_id = fk.object_id
JOIN sys.columns AS c
    ON c.object_id = fkc.parent_object_id
   AND c.column_id = fkc.parent_column_id
JOIN sys.columns AS rc
    ON rc.object_id = fkc.referenced_object_id
   AND rc.column_id = fkc.referenced_column_id
WHERE fk.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   4) INDICE: una fila por columna llave de índices no-PK
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'INDICE',
    s.name,
    o.name,
    NULL,
    ic.key_ordinal,
    c.name,
    i.type_desc,
    NULL,
    CASE WHEN i.is_unique = 1 THEN N'UNICO' ELSE N'NO UNICO' END,
    NULL,
    N'',
    N'',
    NULL,
    NULL,
    i.name,
    i.filter_definition
FROM sys.indexes AS i
JOIN sys.objects AS o
    ON o.object_id = i.object_id
JOIN sys.schemas AS s
    ON s.schema_id = o.schema_id
JOIN sys.index_columns AS ic
    ON ic.object_id = i.object_id
   AND ic.index_id = i.index_id
   AND ic.is_included_column = 0
JOIN sys.columns AS c
    ON c.object_id = ic.object_id
   AND c.column_id = ic.column_id
WHERE i.is_primary_key = 0
  AND i.type > 0                -- excluye heaps
  AND i.is_hypothetical = 0
  AND o.is_ms_shipped = 0
  AND o.type IN (N'U', N'V')    -- tablas y vistas indexadas
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   5) VISTA
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'VISTA',
    s.name,
    v.name,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    m.definition
FROM sys.views AS v
JOIN sys.schemas AS s
    ON s.schema_id = v.schema_id
CROSS APPLY (SELECT OBJECT_DEFINITION(v.object_id) AS definition) AS m
WHERE v.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   6) FUNCION (se conserva el tipo en la categoría, igual que el volcado viejo)
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'FUNCION (' + o.type_desc + N')',
    s.name,
    o.name,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    m.definition
FROM sys.objects AS o
JOIN sys.schemas AS s
    ON s.schema_id = o.schema_id
CROSS APPLY (SELECT OBJECT_DEFINITION(o.object_id) AS definition) AS m
WHERE o.type IN (N'FN', N'IF', N'TF', N'FS', N'FT')
  AND o.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   7) PROCEDIMIENTO
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'PROCEDIMIENTO',
    s.name,
    p.name,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    m.definition
FROM sys.procedures AS p
JOIN sys.schemas AS s
    ON s.schema_id = p.schema_id
CROSS APPLY (SELECT OBJECT_DEFINITION(p.object_id) AS definition) AS m
WHERE p.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   8) TRIGGER (DML y DDL de base de datos)
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'TRIGGER',
    COALESCE(s.name, N'(database)'),
    tr.name,
    CASE
        WHEN tr.parent_class = 1
            THEN COALESCE(OBJECT_SCHEMA_NAME(tr.parent_id), N'dbo') + N'.' + OBJECT_NAME(tr.parent_id)
        ELSE NULL
    END,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    OBJECT_DEFINITION(tr.object_id)
FROM sys.triggers AS tr
LEFT JOIN sys.objects AS o
    ON o.object_id = tr.object_id
LEFT JOIN sys.schemas AS s
    ON s.schema_id = o.schema_id
WHERE tr.is_ms_shipped = 0;

/* ---------------------------------------------------------------------------
   9) SECUENCIA
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'SECUENCIA',
    s.name,
    sq.name,
    NULL, NULL, NULL,
    TYPE_NAME(sq.user_type_id),
    CONVERT(nvarchar(50), sq.precision) + N',' + CONVERT(nvarchar(50), sq.scale),
    NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    N'START WITH ' + CONVERT(nvarchar(128), sq.start_value)
        + N' INCREMENT BY ' + CONVERT(nvarchar(128), sq.increment)
        + N' MINVALUE ' + CONVERT(nvarchar(128), sq.minimum_value)
        + N' MAXVALUE ' + CONVERT(nvarchar(128), sq.maximum_value)
        + CASE WHEN sq.is_cycling = 1 THEN N' CYCLE' ELSE N' NO CYCLE' END
FROM sys.sequences AS sq
JOIN sys.schemas AS s
    ON s.schema_id = sq.schema_id
WHERE sq.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   10) SINONIMO
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'SINONIMO',
    s.name,
    sy.name,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
    sy.base_object_name
FROM sys.synonyms AS sy
JOIN sys.schemas AS s
    ON s.schema_id = sy.schema_id
WHERE sy.is_ms_shipped = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   11) TIPO (alias de tipo de usuario; excluye tipos de tabla y CLR)
   --------------------------------------------------------------------------- */
INSERT INTO #schema_export
(
    categoria, esquema, objeto, objeto_padre, orden_col, columna, tipo_dato,
    longitud_precision, nullable, identidad, es_pk, es_fk,
    fk_tabla_referenciada, fk_columna_referenciada, nombre_constraint,
    definicion_objeto
)
SELECT
    N'TIPO',
    s.name,
    ty.name,
    NULL, NULL, NULL,
    bt.base_type,
    CASE
        WHEN bt.base_type IN (N'nvarchar', N'nchar') AND ty.max_length = -1
            THEN N'MAX'
        WHEN bt.base_type IN (N'nvarchar', N'nchar') AND ty.max_length > 0
            THEN CONVERT(nvarchar(50), ty.max_length / 2)
        WHEN bt.base_type IN (N'varchar', N'char', N'varbinary', N'binary') AND ty.max_length = -1
            THEN N'MAX'
        WHEN bt.base_type IN (N'varchar', N'char', N'varbinary', N'binary')
            THEN CONVERT(nvarchar(50), ty.max_length)
        WHEN bt.base_type IN (N'decimal', N'numeric')
            THEN CONVERT(nvarchar(50), ty.precision) + N',' + CONVERT(nvarchar(50), ty.scale)
        WHEN bt.base_type IN (N'datetime2', N'time', N'datetimeoffset')
            THEN CONVERT(nvarchar(50), ty.scale)
        ELSE NULL
    END,
    CASE WHEN ty.is_nullable = 1 THEN N'SI' ELSE N'NO' END,
    NULL, NULL, NULL, NULL, NULL, NULL, NULL
FROM sys.types AS ty
JOIN sys.schemas AS s
    ON s.schema_id = ty.schema_id
CROSS APPLY (SELECT TYPE_NAME(ty.system_type_id) AS base_type) AS bt
WHERE ty.is_user_defined = 1
  AND ty.is_table_type = 0
  AND ty.is_assembly_type = 0
  AND s.name NOT IN (N'sys', N'INFORMATION_SCHEMA');

/* ---------------------------------------------------------------------------
   Resultado final ordenado
   --------------------------------------------------------------------------- */
SELECT
    categoria,
    esquema,
    objeto,
    objeto_padre,
    orden_col,
    columna,
    tipo_dato,
    longitud_precision,
    nullable,
    identidad,
    es_pk,
    es_fk,
    fk_tabla_referenciada,
    fk_columna_referenciada,
    nombre_constraint,
    definicion_objeto
FROM #schema_export
ORDER BY
    CASE
        WHEN categoria = N'TABLA' THEN 10
        WHEN categoria = N'LLAVE_PRIMARIA' THEN 20
        WHEN categoria = N'LLAVE_FORANEA' THEN 30
        WHEN categoria = N'INDICE' THEN 40
        WHEN categoria = N'VISTA' THEN 50
        WHEN categoria LIKE N'FUNCION%' THEN 60
        WHEN categoria = N'PROCEDIMIENTO' THEN 70
        WHEN categoria = N'TRIGGER' THEN 80
        WHEN categoria = N'SECUENCIA' THEN 90
        WHEN categoria = N'SINONIMO' THEN 100
        WHEN categoria = N'TIPO' THEN 110
        ELSE 999
    END,
    esquema,
    objeto,
    orden_col,
    columna,
    nombre_constraint;
