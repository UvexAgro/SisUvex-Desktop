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
--   IdVariety        - id de la variedad (Payroll_PerformanceRecord.id_variety)
--   VNameVariety     - Nombre corto de la variedad (Pack_Variety.v_shortName; si está vacío usa v_nameComercial)
--   IdSeasonActivity - id de la actividad
--   VNameActivity    - Nombre de la actividad (Payroll_SeasonActivities)
--   SumaPlants       - Suma de n_plants de todos los lotes/contratistas
--   SumaLaborDays    - Suma de n_laborDays de todos los lotes/contratistas
--   Rendimiento      - SumaPlants / SumaLaborDays (plantas por día laboral)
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
