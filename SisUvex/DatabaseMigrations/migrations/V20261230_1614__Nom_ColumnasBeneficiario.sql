-- ============================================================================
-- Migracion generada: V20261230_1614__Nom_ColumnasBeneficiario.sql
-- Area: Nom
-- Descripcion: Columnas beneficiario
-- Base dev: SisUvexDany
-- Referencia: SisUvexRefDany
-- Generada con sql/schema/migration_diff.py a partir de exports TSV.
-- Secciones aceptadas: 14 de 14
-- Revisar el archivo antes de commitear; probar con Reset-DevDb.ps1.
-- ============================================================================

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.fn_SalarioMinimo
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[fn_SalarioMinimo]
(
    @Fecha DATE,
    @idProductionLine CHAR(3) = NULL
)
RETURNS TABLE
AS
RETURN
(
    WITH ActividadesEmpacador AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='014'
    ),

    CodigoSorteador AS
    (
        SELECT LTRIM(RTRIM(v_valueParameters)) CodigoActividad
        FROM Conf_Parameters
        WHERE id_typeParameter='02' AND id_parameter='010'
    ),

    ActividadesSueldoBase AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='012'
    ),

    ActividadesSupervisorLinea AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='011'
    ),

    ActividadesSupervisorEmpaque AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='009'
    ),

    ActividadesEscaner AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='016'
    ),

    ActividadesSobreSueldo AS
    (
        SELECT LTRIM(RTRIM(value)) CodigoActividad
        FROM Conf_Parameters
        CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
        WHERE id_typeParameter='02' AND id_parameter='013'
    ),

    Parametros AS
    (
        SELECT 
            SUM(CASE WHEN id_parameter IN ('001','007') 
                THEN CAST(v_valueParameters AS DECIMAL(10,2)) ELSE 0 END) SalarioMinimo,
            MAX(CASE WHEN id_parameter='002' 
                THEN CAST(v_valueParameters AS DECIMAL(10,2)) END) ValorHoraExtra,
            MAX(CASE WHEN id_parameter='017' 
                THEN CAST(v_valueParameters AS DECIMAL(10,2)) END) ValorHoraExtraExcedente
        FROM Conf_Parameters
        WHERE id_typeParameter='01'
    ),

   SemanaPeriodo AS
(
    SELECT TOP 1 *
    FROM dbo.Payroll_AttendancePeriod
    WHERE @Fecha BETWEEN d_startDate_per AND d_endDate_per
      AND c_active = '1'
),

HorasExtraPorDia AS
(
    SELECT 
        wt.id_productionLine,
        CAST(wt.d_workTime AS DATE) Fecha,
        SUM(wt.d_overtime) HorasDia
    FROM Nom_WorkTime wt
    GROUP BY wt.id_productionLine, CAST(wt.d_workTime AS DATE)
),

HorasExtraAcumuladas AS
(
    SELECT 
        h.id_productionLine,
        h.Fecha,
        h.HorasDia,

        SUM(h.HorasDia) OVER(
            PARTITION BY h.id_productionLine
            ORDER BY h.Fecha
        ) Acumulado
    FROM HorasExtraPorDia h
    CROSS JOIN SemanaPeriodo sp
    WHERE h.Fecha BETWEEN sp.d_startDate_per AND sp.d_endDate_per
),

HorasExtraFinal AS
(
    SELECT 
        id_productionLine,
        Fecha,

        CASE 
            WHEN Acumulado <= 9 THEN HorasDia
            WHEN Acumulado - HorasDia >= 9 THEN 0
            ELSE 9 - (Acumulado - HorasDia)
        END HorasNormales,

        CASE 
            WHEN Acumulado <= 9 THEN 0
            WHEN Acumulado - HorasDia >= 9 THEN HorasDia
            ELSE HorasDia - (9 - (Acumulado - HorasDia))
        END HorasExcedentes

    FROM HorasExtraAcumuladas
),

    HorasExtraLinea AS
    (
        SELECT id_productionLine,
               CAST(d_workTime AS DATE) Fecha,
               SUM(d_overtime) HorasExtra
        FROM Nom_WorkTime
        GROUP BY id_productionLine, CAST(d_workTime AS DATE)
    ),

    MaxHorasExtraDia AS
    (
        SELECT CAST(d_workTime AS DATE) Fecha,
               MAX(d_overtime) MaxHoras
        FROM Nom_WorkTime
        GROUP BY CAST(d_workTime AS DATE)
    ),

  IngresoExtra AS
(
    SELECT
        al.id_employee,
        CAST(al.d_attendence AS DATE) AS Fecha,

        SUM(
            ISNULL(mi.n_amount,0) 
            +
            (
                ISNULL(c.n_unit,0) * 
                ISNULL(TRY_CAST(cp.v_valueParameters AS DECIMAL(11,2)),0)
            ) 
        ) AS IngresoExtra

    FROM dbo.Nom_MiscellaneousIncome mi

    INNER JOIN dbo.Nom_AttendenceList al
        ON al.id_attendence = mi.id_attendence

    LEFT JOIN dbo.Nom_concept c
        ON c.id_concept = mi.id_concept

    LEFT JOIN dbo.Conf_Parameters cp
        ON cp.id_typeParameter = '01'
       AND cp.id_parameter = '002'

    GROUP BY 
        al.id_employee, 
        CAST(al.d_attendence AS DATE)
),

    Deducciones AS
    (
        SELECT
            al.id_employee,
            CAST(al.d_attendence AS DATE) AS Fecha,
            LTRIM(RTRIM(al.c_codigo_tab)) AS CodigoActividad,
            SUM(
                COALESCE(
                    mi.n_importefijo_ded,
                    d.n_importefijo_ded,
                    0
                )
            ) AS TotalDeducciones
        FROM dbo.Nom_MiscellaneousIncome mi
        JOIN dbo.Nom_AttendenceList al
            ON al.id_attendence = mi.id_attendence
        LEFT JOIN dbo.Nom_Deduccion d
            ON d.id_deduccion = mi.id_Deductions
        WHERE mi.id_Deductions IS NOT NULL
        GROUP BY 
            al.id_employee,
            CAST(al.d_attendence AS DATE),
            LTRIM(RTRIM(al.c_codigo_tab))
    )

    SELECT 
        al.id_employee As Codigo,
        ISNULL(e.v_lastNamePat,'')+' '+ISNULL(e.v_lastNameMat,'')+' '+ISNULL(e.v_name,'') NombreCompleto,
        al.id_productionLine,
        al.c_codigo_tab,

        vs.DiasTrabajados,

        ISNULL(ie.IngresoExtra,0) AS IngresoExtra,
        ISNULL(dd.TotalDeducciones,0) AS TotalDeducciones,

        --  SALARIO MINIMO
        CASE 
            WHEN EXISTS(SELECT 1 FROM ActividadesEmpacador a WHERE a.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM CodigoSorteador s WHERE s.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
            THEN 
                CASE 
                    WHEN DATEDIFF(DAY,0,@Fecha)%7 = 6
                    THEN 
                        CASE 
                            WHEN vs.Trabajo7Dias = 1 THEN vs.Minimo7Dias
                            WHEN vs.TrabajoDomingo = 1 THEN vs.PagoDomingo
                            ELSE p.SalarioMinimo
                        END
                    ELSE p.SalarioMinimo
                END

            WHEN EXISTS(SELECT 1 FROM ActividadesEscaner es WHERE es.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
            THEN p.SalarioMinimo

            ELSE 0
        END SalarioMinimo,

        --  HORAS EXTRA
        CASE 
            WHEN EXISTS(SELECT 1 FROM ActividadesSupervisorLinea sl WHERE sl.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM ActividadesSupervisorEmpaque se WHERE se.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM ActividadesSueldoBase sb WHERE sb.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
            THEN 0
            ELSE CAST(ROUND(
               (
                    ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                ) +
                (
                    ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                )
            ,2) AS DECIMAL(10,2))
        END PagoHorasExtra,

        --  SUELDO TOTAL FINAL
        (
        CASE 

            -- BASE Y SUPERVISORES
            WHEN EXISTS(SELECT 1 FROM ActividadesSueldoBase sb WHERE sb.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM ActividadesSupervisorLinea sl WHERE sl.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM ActividadesSupervisorEmpaque se WHERE se.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
            THEN 
                CASE 
                    WHEN DATEDIFF(DAY,0,@Fecha)%7 = 6 AND vs.Trabajo7Dias = 1
                    THEN ISNULL(t.n_SeventhDayPay, ISNULL(t.d_basesalary,0))
                    ELSE ISNULL(t.d_basesalary,0)
                END

         -- SOBRESUELDO
        WHEN EXISTS(SELECT 1 FROM ActividadesSobreSueldo ss 
            WHERE ss.CodigoActividad = LTRIM(RTRIM(al.c_codigo_tab)))
        THEN 
        (
            CASE 
                WHEN DATEDIFF(DAY,0,@Fecha)%7 = 6
                THEN 
                    CASE 
                        WHEN vs.Trabajo7Dias = 1 THEN vs.Minimo7Dias
                        WHEN vs.TrabajoDomingo = 1 THEN vs.PagoDomingo
                        ELSE p.SalarioMinimo
                    END
                ELSE p.SalarioMinimo
            END
        )

        -- ESCANER 
WHEN EXISTS(SELECT 1 FROM ActividadesEscaner es WHERE es.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))

THEN 
(
    CAST(ROUND(

        CASE 

            WHEN DATEDIFF(DAY,0,@Fecha)%7 = 6 

            THEN
                CASE 
                    WHEN vs.Trabajo7Dias = 1 

                    THEN 
                        CASE 
                            WHEN ISNULL(t.n_SeventhDayPay,0) > 
                                 (
                                   vs.Minimo7Dias + 
                                    (
                                        ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                        +
                                        ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                                    )
                                                                     )
                            THEN ISNULL(t.n_SeventhDayPay,0)
                            ELSE 
                                vs.Minimo7Dias + 
                                    (
                                        ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                        +
                                        ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                                    )
                        END

                    ELSE 
                        CASE 
                            WHEN ISNULL(t.d_basesalary,0) > 
                                    (
                                        vs.PagoDomingo + 
                                        (
                                            ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                            +
                                            ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                                        )
                                    )
                            THEN ISNULL(t.d_basesalary,0)
                            ELSE 
                               vs.PagoDomingo + 
                                    (
                                        ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                        +
                                        ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                                    )
                          END
                END

            ELSE 
                CASE 
                    WHEN ISNULL(t.d_basesalary,0) > 
                         (
                           p.SalarioMinimo + 
                            (
                                ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                +
                                ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                            )
                                                     )
                    THEN ISNULL(t.d_basesalary,0)
                    ELSE 
                            p.SalarioMinimo + 
                            (
                                ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                                +
                                ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                            )
                END

        END

    ,2) AS DECIMAL(10,2))

 
    + ISNULL(ie.IngresoExtra,0)
    - ISNULL(dd.TotalDeducciones,0)
)
            -- EMPACADOR / SORTEADOR
            WHEN EXISTS(SELECT 1 FROM ActividadesEmpacador a WHERE a.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
              OR EXISTS(SELECT 1 FROM CodigoSorteador s WHERE s.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab)))
            THEN 
                (
                    CASE 
                        WHEN DATEDIFF(DAY,0,@Fecha)%7 = 6
                        THEN 
                            CASE 
                                WHEN vs.Trabajo7Dias = 1 THEN vs.Minimo7Dias
                                WHEN vs.TrabajoDomingo = 1 THEN vs.PagoDomingo
                                ELSE p.SalarioMinimo
                            END
                        ELSE p.SalarioMinimo
                    END
                )
               + (
                    ISNULL(hef.HorasNormales,0) * p.ValorHoraExtra
                    +
                    ISNULL(hef.HorasExcedentes,0) * p.ValorHoraExtraExcedente
                )

            ELSE 0
        END
        + ISNULL(ie.IngresoExtra,0)
        - ISNULL(dd.TotalDeducciones,0)
        ) AS SueldoTotal

    FROM Nom_AttendenceList al
    CROSS APPLY dbo.fn_validacion_semana_nomina(@Fecha, al.id_employee) vs
    LEFT JOIN Nom_Employees e ON e.id_employee=al.id_employee
    LEFT JOIN Nom_Tabulador t ON LTRIM(RTRIM(t.c_codigo_tab))=LTRIM(RTRIM(al.c_codigo_tab))
    CROSS JOIN Parametros p
    LEFT JOIN HorasExtraLinea wt ON wt.id_productionLine=al.id_productionLine AND wt.Fecha=@Fecha
    LEFT JOIN MaxHorasExtraDia mh ON mh.Fecha=@Fecha
    LEFT JOIN IngresoExtra ie ON ie.id_employee=al.id_employee AND ie.Fecha=@Fecha
    LEFT JOIN Deducciones dd ON dd.id_employee=al.id_employee AND dd.Fecha=@Fecha AND dd.CodigoActividad=LTRIM(RTRIM(al.c_codigo_tab))
    LEFT JOIN HorasExtraFinal hef  ON hef.id_productionLine = al.id_productionLine AND hef.Fecha = @Fecha

    WHERE CAST(al.d_attendence AS DATE)=@Fecha
      AND (@idProductionLine IS NULL OR al.id_productionLine=@idProductionLine)
)
GO

GO

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.f_getsem_sisuvex
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[f_getsem_sisuvex](
    @id_season CHAR(2),
    @ad_fecha DATETIME
)
RETURNS VARCHAR(2)
AS
BEGIN
    DECLARE @ls_sem VARCHAR(2)
    DECLARE @ld_initem DATETIME
    
    -- Buscar el período que contiene la fecha
    SELECT TOP 1 
        @ls_sem = c_sequence_per,
        @ld_initem = d_startDate_per
    FROM dbo.Payroll_AttendancePeriod (NOLOCK)
    WHERE @ad_fecha BETWEEN d_startDate_per AND d_endDate_per
        AND (@id_season IS NULL OR id_period = @id_season OR id_period IS NULL)
        AND c_active = '1'
    ORDER BY d_startDate_per DESC
    
    -- Si no se encuentra período, retornar NULL o calcular basado en fecha
    IF @ls_sem IS NULL
    BEGIN
        -- Fallback: calcular semana basada en fecha de inicio de temporada
        -- Similar a la lógica de f_getsem_fectem
        SELECT TOP 1 @ld_initem = d_startDate_per
        FROM dbo.Payroll_AttendancePeriod (NOLOCK)
        WHERE (@id_season IS NULL OR id_period = @id_season OR id_period IS NULL)
            AND c_active = '1'
        ORDER BY d_startDate_per ASC
        
        IF @ld_initem IS NOT NULL
        BEGIN
            DECLARE @ln_sem INT
            SET @ln_sem = ((DATEDIFF(day, @ld_initem, @ad_fecha) / 7) + 1)
            
            -- Asegurar que sea de 2 dígitos
            IF @ln_sem < 10
                SET @ls_sem = '0' + CAST(@ln_sem AS VARCHAR(1))
            ELSE IF @ln_sem <= 99
                SET @ls_sem = CAST(@ln_sem AS VARCHAR(2))
            ELSE
                SET @ls_sem = CAST((@ln_sem % 100) AS VARCHAR(2))
        END
        ELSE
        BEGIN
            SET @ls_sem = NULL
        END
    END
    
    RETURN @ls_sem
END
GO

GO

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.AAAAfn_salary_tabPRUEBA
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[AAAAfn_salary_tabPRUEBA]
(
    @Fecha DATE,
    @CodigoActividad VARCHAR(20),
    @idProductionLine CHAR(3) = NULL,
    @idEmployee VARCHAR(6) = NULL,
    @PackedType CHAR(1) = '2'
) 
RETURNS @Result TABLE 
(
    Fecha DATE,
    IdEmpleado VARCHAR(6),
    NombreCompleto VARCHAR(200),
    CodigoActividad VARCHAR(20),
    LineaProduccion CHAR(3),
    TotalCajas INT,
    SueldoTotal DECIMAL(11,2)
) 
AS
BEGIN

/* ========================= VARIABLES GENERALES ========================= */

DECLARE 
    @SueldoBase DECIMAL(11,2) = 0,
    @Comision DECIMAL(11,4) = 0,
    @Resultado DECIMAL(11,2) = 0,
    @ComisionCalculada DECIMAL(11,2) = 0,
    @SueldoSeptimoDia DECIMAL(11,2) = 0,
    @NombreCompleto VARCHAR(200) = NULL,
    @TotalCajas INT = 0,
    @PagoDomingo DECIMAL(11,2) = 0,
    @Minimo7Dias DECIMAL(11,2) = 0,
    @SueldoBaseDomingo DECIMAL(11,2) = 0,
    @TrabajoDomingo BIT = 0,
    @Trabajo7Dias BIT = 0,
    @ValorHoraExtra DECIMAL(11,2),
    @MinimoDomingo DECIMAL(11,2) = 0,
    @PagoGarantizadoDomingo DECIMAL(11,2) = 0,
    @FinSemana DATE,
    @Tarifa DECIMAL(10,2),
    @HorasExtra DECIMAL(8,2) = 0,
    @CalcMinimo DECIMAL (10,2),
    @CodigoSorteador VARCHAR(20),
    @PagoFestivo DECIMAL(11,2) = 0;


    SELECT @CodigoSorteador = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '010';


/* =============================== Domingos =============================== */


    SELECT
    @PagoDomingo = PagoDomingo,
    @Minimo7Dias = Minimo7Dias,
    @TrabajoDomingo = TrabajoDomingo,
    @Trabajo7Dias = Trabajo7Dias
FROM dbo.fn_validacion_semana_nomina(@Fecha,@idEmployee);

/* =============================== TOTAL CAJAS EMPACADOR =============================== */

    SELECT
    @TotalCajas = COUNT(*)
    FROM vw_PackedUniqueBoxUnionBackUp
    WHERE id_employee = @idEmployee
    AND id_productionLine = @idProductionLine
    AND CAST(d_scan AS DATE) = @Fecha
    AND id_pallet IS NOT NULL;

    /* ========================= FESTIVO ========================= */

    SET @PagoFestivo = dbo.fn_CalculoFestivo(
    @Fecha,
    @TotalCajas,
    @SueldoSeptimoDia
    );


/* ========================= EMPLEADO ========================= */

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @NombreCompleto = LTRIM(RTRIM(CONCAT(
            e.v_name,' ',
            e.v_lastNamePat,' ',
            e.v_lastNameMat)))
    FROM dbo.Nom_Employees e
    WHERE e.id_employee = @idEmployee;
END;


/* ========================= TABULADOR ========================= */

SELECT
    @SueldoBase = ISNULL(t.d_basesalary,0),
    @Comision = ISNULL(t.d_commission,0),
    @SueldoSeptimoDia = ISNULL(t.n_SeventhDayPay,0)
FROM Nom_AttendenceList al
JOIN Nom_Tabulador t
    ON CAST(t.c_codigo_tab AS VARCHAR(20)) =
       CAST(al.c_codigo_tab AS VARCHAR(20))
WHERE al.id_employee = @idEmployee
AND CAST(al.d_attendence AS DATE) = @Fecha;


/* ========================= CÓDIGO ACTIVIDAD ESCANER ========================= */
    DECLARE @CodigoActividadEscaner VARCHAR(20);
    
    SELECT @CodigoActividadEscaner = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' 
    AND id_parameter = '016';
 

/* ========================= ACTIVIDADES ========================= */

  DECLARE @ActividadesMejorBanda TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSueldoBase TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorLinea TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorEmpaque TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesEmpacador TABLE (CodigoActividad VARCHAR(20));

    INSERT INTO @ActividadesMejorBanda
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='013';

    INSERT INTO @ActividadesSueldoBase
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='012';

    INSERT INTO @ActividadesSupervisorLinea
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='011';

    INSERT INTO @ActividadesSupervisorEmpaque
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='009';

    INSERT INTO @ActividadesEmpacador
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='014';

/* ========================= PRECIOS Y MÍNIMOS ========================= */

DECLARE
        @PrecioTN DECIMAL(11,2),
        @PrecioTE DECIMAL(11,2),
        @MinNormal DECIMAL(11,2),
        @MinExtra  DECIMAL(11,2)

    SELECT @PrecioTN = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter ='005';

    SELECT @PrecioTE = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '006';

    SELECT @MinNormal = SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT @MinExtra = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';

/* ========================= Empacador ========================= */

IF EXISTS (
SELECT 1
FROM @ActividadesEmpacador
WHERE CodigoActividad = @CodigoActividad
)
BEGIN

DECLARE 
    @ImporteNormal DECIMAL(11,2) = 0,
    @ImporteExtra DECIMAL(11,2) = 0,
    @TopeNormal DECIMAL(11,2) = 0,
    @ValorExtra DECIMAL(11,2) = 0,
    @ExtraGarantizado DECIMAL(11,2) = 0;


/* =============================== TOPE NORMAL = 001 + 007 =============================== */

SELECT
    @TopeNormal = SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
FROM dbo.Conf_Parameters
WHERE id_typeParameter = '01'
AND id_parameter IN ('001','007');


/* =============================== CALCULO IMPORTE NORMAL Y EXTRA =============================== */
SELECT
        @ImporteNormal =
            SUM(CASE
                WHEN CAST(pub.d_scan + CAST(pub.c_scan AS DATETIME) AS DATETIME)
                     < wtm.d_dateHourEndNormal
                THEN CASE
                        WHEN @PackedType = '1'
                            THEN pri.n_priceFieldNormal
                        ELSE pri.n_priceFacilityNormal
                     END
                ELSE 0 END),
        @ImporteExtra =
            SUM(CASE
                WHEN CAST(pub.d_scan + CAST(pub.c_scan AS DATETIME) AS DATETIME)
                     >= wtm.d_dateHourEndNormal
                THEN CASE
                        WHEN @PackedType = '1'
                            THEN pri.n_priceFieldOver
                        ELSE pri.n_priceFacilityOver
                     END
                ELSE 0 END)
    FROM dbo.vw_PackedUniqueBoxUnionBackUp pub
        JOIN dbo.Pack_WorkPlan wpl ON wpl.id_workPlan = pub.id_workPlan
        JOIN dbo.Pack_GTIN gtn ON gtn.id_GTIN = wpl.id_GTIN
        LEFT JOIN dbo.Pack_PricePerSize pps ON pps.id_GTIN = wpl.id_GTIN AND pps.id_size = wpl.id_size
        JOIN dbo.Pack_Price pri ON pri.id_price = COALESCE(pps.id_price, gtn.id_price)
        JOIN dbo.Nom_WorkTime wtm ON wtm.id_ProductionLine = pub.id_productionLine
    WHERE pub.id_pallet IS NOT NULL
      AND pub.id_productionLine = @idProductionLine
      AND wtm.d_workTime = @Fecha
      AND pub.id_employee = @idEmployee
      AND CAST(pub.d_scan + CAST(pub.c_scan AS DATETIME) AS DATETIME)
          BETWEEN wtm.d_dateHourBeginNormal
              AND wtm.d_dateHourEndExtra;


/* =============================== MINIMO GARANTIZADO NORMAL =============================== */

 SET @ImporteNormal =
        CASE
            WHEN @TopeNormal > @ImporteNormal
                THEN @TopeNormal
            ELSE @ImporteNormal
        END;



/* =============================== EXTRA GARANTIZADO =============================== */

SELECT
        @ValorExtra = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';

    SELECT
        @ExtraGarantizado =
            ISNULL(wtm.d_overtime, 0) * ISNULL(@ValorExtra, 0)
    FROM dbo.Nom_WorkTime wtm
    WHERE wtm.id_ProductionLine = @idProductionLine
      AND wtm.d_workTime = @Fecha;

    SET @ImporteExtra =
        CASE
            WHEN @ExtraGarantizado > @ImporteExtra
                THEN @ExtraGarantizado
            ELSE @ImporteExtra
        END;

/* ===============================
       RESULTADO FINAL
       =============================== */
 IF DATEPART(WEEKDAY,@Fecha) = 1
BEGIN

    IF @Trabajo7Dias = 1
    BEGIN
        IF @ImporteNormal < @Minimo7Dias
            SET @Resultado = @Minimo7Dias + @ImporteExtra
        ELSE
            SET @Resultado = @ImporteNormal + @ImporteExtra
    END

    ELSE IF @TrabajoDomingo = 1
    BEGIN
        IF @ImporteNormal < @PagoDomingo
            SET @Resultado = @PagoDomingo + @ImporteExtra
        ELSE
            SET @Resultado = @ImporteNormal + @ImporteExtra
    END

END
ELSE
BEGIN
    SET @Resultado = @ImporteNormal + @ImporteExtra
END
 end
 /* ========================= SORTEADOR ========================= */

ELSE IF @CodigoActividad = @CodigoSorteador
BEGIN

    SET @Resultado =
    dbo.fn_salary_sorteador(
        @Fecha,
        @idProductionLine,
        @Minimo7Dias,
        @PagoDomingo,
        @Trabajo7Dias,
        @TrabajoDomingo
    );

END

/* =========================
       SOBRE SUELDO 
   ========================= */ 
   ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesMejorBanda
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN
    DECLARE
        @MejorSueldoSorteador DECIMAL(11,2) = 0,
        @Incentivo           DECIMAL(11,2) = 0;

    DECLARE @SueldosSorteador TABLE
    (
        id_productionLine CHAR(3),
        Sueldo            DECIMAL(11,2)
    );

  INSERT INTO @SueldosSorteador
SELECT
    al.id_productionLine,

    dbo.fn_salary_sorteador(
        @Fecha,
        al.id_productionLine,
        @Minimo7Dias,
        @PagoDomingo,
        @Trabajo7Dias,
        @TrabajoDomingo
    ) AS Sueldo

FROM dbo.Nom_AttendenceList al
WHERE al.d_attendence = @Fecha
AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoSorteador

GROUP BY al.id_productionLine;

    /* línea que mejor pagó por empleado */
    SELECT
        @MejorSueldoSorteador = MAX(Sueldo)
    FROM @SueldosSorteador;

    /* incentivo */
    SELECT
        @Incentivo = ISNULL(n_aboutSalary,0)
    FROM dbo.Nom_Tabulador
    WHERE CAST(c_codigo_tab AS VARCHAR(20)) = @CodigoActividad;

    SET @Resultado =
        ISNULL(@MejorSueldoSorteador,0)
      + ISNULL(@Incentivo,0);

IF DATEPART(WEEKDAY,@Fecha) = 1

    IF @Trabajo7Dias = 1
    BEGIN
        IF @Resultado < @Minimo7Dias
            SET @Resultado = @Minimo7Dias
    END

    ELSE IF @TrabajoDomingo = 1
    BEGIN
        IF @Resultado < @PagoDomingo
            SET @Resultado = @PagoDomingo
    END

END

/* ===================================================== */
/* SUPERVISOR EMPAQUE */
/* ===================================================== */

 ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSupervisorEmpaque 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @TotalLibras DECIMAL(11,2) = 0;

    SELECT
        @TotalLibras = ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha;


    SET @ComisionCalculada = @TotalLibras * ISNULL(@Comision,0);


    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado =
            @SueldoSeptimoDia + @ComisionCalculada;
    END
    ELSE
    BEGIN
        SET @Resultado =
            @SueldoBase + @ComisionCalculada;
    END

END


/* ===================================================== */
/* SUPERVISOR LÍNEA */
/* ===================================================== */
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesSupervisorLinea
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @LibrasLinea DECIMAL(11,2) = 0;

    SELECT
        @LibrasLinea =
            ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha
      AND id_productionLine = @idProductionLine;


    SET @ComisionCalculada = @LibrasLinea * ISNULL(@Comision,0);


    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado =
            @SueldoSeptimoDia + @ComisionCalculada;
    END
    ELSE
    BEGIN
        SET @Resultado =
            @SueldoBase + @ComisionCalculada;
    END

END



/* ===================================================== */
/* SOLO SUELDO BASE */
/* ===================================================== */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSueldoBase 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    /* Si es domingo y trabajó 7 días */
    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado = @SueldoSeptimoDia
    END
    ELSE
    BEGIN
        SET @Resultado = @SueldoBase
    END

END
ELSE IF @CodigoActividad = @CodigoActividadEscaner
BEGIN

    DECLARE 
        @MinimoNormal DECIMAL(11,2) = 0,
        @TotalCalculado DECIMAL(11,2) = 0;

    SELECT 
        @MinimoNormal = ISNULL(SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2))),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT 
        @ValorHoraExtra = ISNULL(TRY_CAST(v_valueParameters AS DECIMAL(11,2)),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';

    SELECT 
        @HorasExtra = ISNULL(MAX(d_overtime),0)
    FROM dbo.Nom_WorkTime
    WHERE CAST(d_workTime AS DATE) = @Fecha;

    SET @TotalCalculado = 
        ISNULL(@MinimoNormal,0) + 
        (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

    IF @TotalCalculado > @SueldoBase
        SET @Resultado = @TotalCalculado;
    ELSE
        SET @Resultado = @SueldoBase;


    /* DOMINGO SI TRABAJO 7 DIAS */
    IF DATEPART(WEEKDAY,@Fecha) = 1
    AND @Trabajo7Dias = 1
    BEGIN

        SELECT
            @Minimo7Dias =
            SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
        FROM dbo.Conf_Parameters
        WHERE id_typeParameter = '01'
        AND id_parameter IN ('001','006','003');

        SET @CalcMinimo =
            ISNULL(@Minimo7Dias,0) +
            (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

        IF ISNULL(@SueldoSeptimoDia,0) > @CalcMinimo
            SET @Resultado = @SueldoSeptimoDia
        ELSE
            SET @Resultado = @CalcMinimo

    END

END

/* ========================= INGRESOS VARIOS ========================= */

 DECLARE @IngresoExtra DECIMAL(11,2)=0;

    IF @idEmployee IS NOT NULL
    BEGIN
        SELECT
            @IngresoExtra =
                SUM(
                    COALESCE(mi.n_amount,c.n_amount,0)
                    + ISNULL(c.n_unit,0)
                      * ISNULL(TRY_CAST(cp.v_valueParameters AS DECIMAL(11,2)),0)
                )
        FROM dbo.Nom_MiscellaneousIncome mi
        JOIN dbo.Nom_AttendenceList al
            ON al.id_attendence=mi.id_attendence
        JOIN dbo.Nom_concept c
            ON c.id_concept=mi.id_concept
        LEFT JOIN dbo.Conf_Parameters cp
            ON cp.id_typeParameter='01'
           AND cp.id_parameter='002'
       WHERE al.d_attendence=@Fecha
          AND al.id_employee=@idEmployee
    END;

    SET @Resultado = ISNULL(@Resultado,0) + ISNULL(@IngresoExtra,0);
    
    
/* ========================= DEDUCCIONES ========================= */

DECLARE @TotalDeducciones DECIMAL(11,2)=0;

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @TotalDeducciones =
            SUM(
                COALESCE(
                    mi.n_importefijo_ded,      
                    d.n_importefijo_ded,       
                    0
                )
            )
    FROM dbo.Nom_MiscellaneousIncome mi
    JOIN dbo.Nom_AttendenceList al
        ON al.id_attendence = mi.id_attendence
    LEFT JOIN dbo.Nom_Deduccion d
        ON d.id_deduccion = mi.id_Deductions
    WHERE al.d_attendence = @Fecha
      AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoActividad
      AND al.id_employee = @idEmployee
      AND mi.id_Deductions IS NOT NULL;
END;

SET @Resultado = ISNULL(@Resultado,0) - ISNULL(@TotalDeducciones,0);




/* ========================= RESULTADO ========================= */

INSERT INTO @Result
VALUES
(
@Fecha,
@idEmployee,
@NombreCompleto,
@CodigoActividad,
@idProductionLine,
@TotalCajas,
@Resultado
);

        RETURN
        End
GO

GO

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.fn_salary_Festivo
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[fn_salary_Festivo]

(
    @Fecha DATE,
    @CodigoActividad VARCHAR(20),
    @idProductionLine CHAR(3) = NULL,
    @idEmployee VARCHAR(6) = NULL,
    @PackedType CHAR(1) = '2',
    @TipoFestivo VARCHAR(30) 
) 
RETURNS @Result TABLE 
(
    Fecha DATE,
    IdEmpleado VARCHAR(6),
    NombreCompleto VARCHAR(200),
    CodigoActividad VARCHAR(20),
    LineaProduccion CHAR(3),
    TotalCajas INT,
    SueldoTotal DECIMAL(11,2),
    DiasTrabajados INT 
) 
AS
BEGIN

/* ========================= VARIABLES GENERALES ========================= */

DECLARE 
    @SueldoBase DECIMAL(11,2) = 0,
    @Comision DECIMAL(11,4) = 0,
    @Resultado DECIMAL(11,2) = 0,
    @ComisionCalculada DECIMAL(11,2) = 0,
    @SueldoSeptimoDia DECIMAL(11,2) = 0,
    @NombreCompleto VARCHAR(200) = NULL,
    @TotalCajas INT = 0,
    @PagoDomingo DECIMAL(11,2) = 0, 
    @ValorHoraExtra DECIMAL(11,2),
    @FinSemana DATE,
    @Tarifa DECIMAL(10,2),
    @HorasExtra DECIMAL(8,2) = 0,
    @CalcMinimo DECIMAL (10,2),
    @CodigoSorteador VARCHAR(20),
    @DiasTrabajados INT = 0,
    @SueldoFestivoBase DECIMAL(11,2) = 0,
    @SueldoDescansoFestivo DECIMAL(11,2) = 0,
    @SueldoFestivo DECIMAL(11,2) = 0,
    @LibrasLinea DECIMAL(11,2) = 0,
    @MinimoNormal DECIMAL(11,2) = 0,
    @TotalCalculado DECIMAL(11,2) = 0;

   


    SELECT @CodigoSorteador = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '010';

/* =============================== TOTAL CAJAS EMPACADOR =============================== */

    SELECT
    @TotalCajas = COUNT(*)
    FROM vw_PackedUniqueBoxUnionBackUp
    WHERE id_employee = @idEmployee
    AND id_productionLine = @idProductionLine
    AND CAST(d_create AS DATE) = @Fecha
    AND id_pallet IS NOT NULL;


/* ========================= EMPLEADO ========================= */

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @NombreCompleto = LTRIM(RTRIM(CONCAT(
            e.v_name,' ',
            e.v_lastNamePat,' ',
            e.v_lastNameMat)))
    FROM dbo.Nom_Employees e
    WHERE e.id_employee = @idEmployee;
END;


/* ========================= TABULADOR ========================= */

SELECT
    @SueldoBase = ISNULL(t.d_basesalary,0),
    @Comision = ISNULL(t.d_commission,0),
    @SueldoSeptimoDia = ISNULL(t.n_SeventhDayPay,0),
    @SueldoFestivoBase = ISNULL(t.n_HolidayBasePay,0),
    @SueldoDescansoFestivo = ISNULL(t.n_WorkedRestHolidayPay,0)
FROM Nom_AttendenceList al
JOIN Nom_Tabulador t
    ON CAST(t.c_codigo_tab AS VARCHAR(20)) =
       CAST(al.c_codigo_tab AS VARCHAR(20))
WHERE al.id_employee = @idEmployee
AND CAST(al.d_attendence AS DATE) = @Fecha;

/* ========================= CÓDIGO ACTIVIDAD ESCANER ========================= */
    DECLARE @CodigoActividadEscaner VARCHAR(20);
    
    SELECT @CodigoActividadEscaner = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' 
    AND id_parameter = '016';
 

/* ========================= ACTIVIDADES ========================= */

    DECLARE @ActividadesMejorBanda TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSueldoBase TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorLinea TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorEmpaque TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesEmpacador TABLE (CodigoActividad VARCHAR(20));

    INSERT INTO @ActividadesMejorBanda
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='013';

    INSERT INTO @ActividadesSueldoBase
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='012';

    INSERT INTO @ActividadesSupervisorLinea
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='011';

    INSERT INTO @ActividadesSupervisorEmpaque
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='009';

    INSERT INTO @ActividadesEmpacador
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='014';

/* ========================= PRECIOS Y MÍNIMOS ========================= */

DECLARE
        @PrecioTN DECIMAL(11,2),
        @PrecioTE DECIMAL(11,2),
        @MinNormal DECIMAL(11,2),
        @MinExtra  DECIMAL(11,2)

    SELECT @PrecioTN = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter ='005';

    SELECT @PrecioTE = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '006';

    SELECT @MinNormal = SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT @MinExtra = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';
/* ========================= Empacador ========================= */

IF EXISTS (
    SELECT 1
    FROM @ActividadesEmpacador
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    SET @Resultado = dbo.fn_salary_empacador_Festivo(
    @Fecha,
    @CodigoActividad, 
    @idEmployee,
    @idProductionLine,
    @PackedType,
    @TipoFestivo

);

END

/* ========================= SORTEADOR ========================= */

ELSE IF @CodigoActividad = @CodigoSorteador
BEGIN

    SET @Resultado = dbo.fn_salary_sorteador_Festivo(
        @Fecha,
        @idProductionLine,
        @TipoFestivo
       
    );
     
END

/* =========================
       SOBRE SUELDO 
   ========================= */ 
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesMejorBanda
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN
    DECLARE
        @MejorSueldoSorteador DECIMAL(11,2) = 0,
        @Incentivo           DECIMAL(11,2) = 0;

    --  sueldo máximo directo (más eficiente)
    SELECT
        @MejorSueldoSorteador = MAX(
            dbo.fn_salary_sorteador_Festivo(
                @Fecha,
                al.id_productionLine,
                @TipoFestivo
            )
        )
    FROM dbo.Nom_AttendenceList al
    WHERE al.d_attendence = @Fecha
    AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoSorteador;

    -- incentivo
    SELECT
        @Incentivo = ISNULL(n_aboutSalary,0)
    FROM dbo.Nom_Tabulador
    WHERE CAST(c_codigo_tab AS VARCHAR(20)) = @CodigoActividad;

    -- resultado final
    SET @Resultado =
        ISNULL(@MejorSueldoSorteador,0)
      + ISNULL(@Incentivo,0);

END

/* ===================================================== */
/* SUPERVISOR EMPAQUE */
/* ===================================================== */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSupervisorEmpaque 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @TotalLibras DECIMAL(11,2) = 0;

    SELECT
        @TotalLibras = ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha;

    SET @ComisionCalculada = @TotalLibras * ISNULL(@Comision,0);

  -- =========================
    -- LÓGICA FESTIVO CORRECTA
    -- =========================

    IF @TipoFestivo = 'DESCANSO_TRABAJADO'
    BEGIN
        -- trabajó en descanso
        SET @Resultado =
            ISNULL(@SueldoDescansoFestivo,0) + ISNULL(@ComisionCalculada,0);
    END
    ELSE IF @TipoFestivo = 'TRABAJADO'
    BEGIN
        -- trabajó normal en festivo
        SET @Resultado =
            ISNULL(@SueldoFestivoBase,0) + ISNULL(@ComisionCalculada,0);
    END
   ELSE IF @TipoFestivo = 'NO_TRABAJADO'
BEGIN
    SET @Resultado = ISNULL(@SueldoBase,0);
END
ELSE
BEGIN
    -- por si llega un valor inválido
    SET @Resultado = ISNULL(@SueldoBase,0);
    END
end

/* ===================================================== */
/* SUPERVISOR LÍNEA */
/* ===================================================== */
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesSupervisorLinea
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    SELECT
        @LibrasLinea =
            ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha
      AND id_productionLine = @idProductionLine;

    SET @ComisionCalculada = @LibrasLinea * ISNULL(@Comision,0);

    SET @Resultado =
        ISNULL(@SueldoBase,0) + ISNULL(@ComisionCalculada,0);
 -- =========================
    -- LÓGICA FESTIVO (NUEVA)
    -- =========================

    IF @TipoFestivo = 'DESCANSO_TRABAJADO'
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoDescansoFestivo,0);
    END
    ELSE IF @TipoFestivo = 'TRABAJADO'
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoFestivoBase,0);
    END
    ELSE
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoBase,0);
    END

    -- =========================
    -- COMPARACIÓN FINAL
    -- =========================

    IF @SueldoFestivo > @Resultado
    BEGIN
        SET @Resultado = @SueldoFestivo;
    END

END
/* ===================================================== */
/* SOLO SUELDO BASE */
/* ===================================================== */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSueldoBase 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    IF @TipoFestivo = 'DESCANSO_TRABAJADO'
    BEGIN
        SET @Resultado = ISNULL(@SueldoDescansoFestivo,0);
    END
    ELSE IF @TipoFestivo = 'TRABAJADO'
    BEGIN
        SET @Resultado = ISNULL(@SueldoFestivoBase,0);
    END
    ELSE
    BEGIN
        SET @Resultado = ISNULL(@SueldoBase,0);
    END

END
/* ===================================================== */
/* ESCANER */
/* ===================================================== */

ELSE IF @CodigoActividad = @CodigoActividadEscaner
BEGIN

    SELECT 
        @MinimoNormal = ISNULL(SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2))),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT 
        @ValorHoraExtra = ISNULL(TRY_CAST(v_valueParameters AS DECIMAL(11,2)),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';

    SELECT 
        @HorasExtra = ISNULL(MAX(d_overtime),0)
    FROM dbo.Nom_WorkTime
    WHERE CAST(d_workTime AS DATE) = @Fecha;

    -- =========================
    -- CÁLCULO NORMAL
    -- =========================

    SET @TotalCalculado = 
        ISNULL(@MinimoNormal,0) + 
        (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

    IF @TotalCalculado > @SueldoBase
        SET @Resultado = @TotalCalculado;
    ELSE
        SET @Resultado = ISNULL(@SueldoBase,0);

    -- =========================
    -- LÓGICA FESTIVO (NUEVA)
    -- =========================

    IF @TipoFestivo = 'DESCANSO_TRABAJADO'
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoDescansoFestivo,0);
    END
    ELSE IF @TipoFestivo = 'TRABAJADO'
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoFestivoBase,0);
    END
    ELSE
    BEGIN
        SET @SueldoFestivo = ISNULL(@SueldoBase,0);
    END

    -- =========================
    -- COMPARACIÓN FINAL
    -- =========================

    IF @SueldoFestivo > @Resultado
    BEGIN
        SET @Resultado = @SueldoFestivo;
    END

END

/* ========================= INGRESOS VARIOS ========================= */

 DECLARE @IngresoExtra DECIMAL(11,2)=0;

    IF @idEmployee IS NOT NULL
    BEGIN
        SELECT
            @IngresoExtra =
                SUM(
                    COALESCE(mi.n_amount,c.n_amount,0)
                    + ISNULL(c.n_unit,0)
                      * ISNULL(TRY_CAST(cp.v_valueParameters AS DECIMAL(11,2)),0)
                )
        FROM dbo.Nom_MiscellaneousIncome mi
        JOIN dbo.Nom_AttendenceList al
            ON al.id_attendence=mi.id_attendence
        JOIN dbo.Nom_concept c
            ON c.id_concept=mi.id_concept
        LEFT JOIN dbo.Conf_Parameters cp
            ON cp.id_typeParameter='01'
           AND cp.id_parameter='002'
       WHERE al.d_attendence=@Fecha
          AND al.id_employee=@idEmployee
    END;

    SET @Resultado = ISNULL(@Resultado,0) + ISNULL(@IngresoExtra,0);
    
    
/* ========================= DEDUCCIONES ========================= */

DECLARE @TotalDeducciones DECIMAL(11,2)=0;

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @TotalDeducciones =
            SUM(
                COALESCE(
                    mi.n_importefijo_ded,      
                    d.n_importefijo_ded,       
                    0
                )
            )
    FROM dbo.Nom_MiscellaneousIncome mi
    JOIN dbo.Nom_AttendenceList al
        ON al.id_attendence = mi.id_attendence
    LEFT JOIN dbo.Nom_Deduccion d
        ON d.id_deduccion = mi.id_Deductions
    WHERE al.d_attendence = @Fecha
      AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoActividad
      AND al.id_employee = @idEmployee
      AND mi.id_Deductions IS NOT NULL;
END;

SET @Resultado = ISNULL(@Resultado,0) - ISNULL(@TotalDeducciones,0);




/* ========================= RESULTADO ========================= */

INSERT INTO @Result
VALUES
(
@Fecha,
@idEmployee,
@NombreCompleto,
@CodigoActividad,
@idProductionLine,
@TotalCajas,
@Resultado,
@DiasTrabajados
);

        RETURN
        End
GO

GO

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.fn_salary_tab
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[fn_salary_tab]

(
    @Fecha DATE,
    @CodigoActividad VARCHAR(20),
    @idProductionLine CHAR(3) = NULL,
    @idEmployee VARCHAR(6) = NULL,
    @PackedType CHAR(1) = '2'
) 
RETURNS @Result TABLE 
(
    Fecha DATE,
    IdEmpleado VARCHAR(6),
    NombreCompleto VARCHAR(200),
    CodigoActividad VARCHAR(20),
    LineaProduccion CHAR(3),
    TotalCajas INT,
    SueldoTotal DECIMAL(11,2),
    DiasTrabajados INT 
) 
AS
BEGIN

/* ========================= VARIABLES GENERALES ========================= */

DECLARE 
    @SueldoBase DECIMAL(11,2) = 0,
    @Comision DECIMAL(11,4) = 0,
    @Resultado DECIMAL(11,2) = 0,
    @ComisionCalculada DECIMAL(11,2) = 0,
    @SueldoSeptimoDia DECIMAL(11,2) = 0,
    @NombreCompleto VARCHAR(200) = NULL,
    @TotalCajas INT = 0,
    @PagoDomingo DECIMAL(11,2) = 0,
    @Minimo7Dias DECIMAL(11,2) = 0,
    @SueldoBaseDomingo DECIMAL(11,2) = 0,
    @TrabajoDomingo BIT = 0,
    @Trabajo7Dias BIT = 0,
    @ValorHoraExtra DECIMAL(11,2),
    @MinimoDomingo DECIMAL(11,2) = 0,
    @PagoGarantizadoDomingo DECIMAL(11,2) = 0,
    @FinSemana DATE,
    @Tarifa DECIMAL(10,2),
    @HorasExtra DECIMAL(8,2) = 0,
    @CalcMinimo DECIMAL (10,2),
    @CodigoSorteador VARCHAR(20),
    @DiasTrabajados INT = 0;

   


    SELECT @CodigoSorteador = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '010';


/* =============================== Domingos =============================== */


    SELECT
    @PagoDomingo = PagoDomingo,
    @Minimo7Dias = Minimo7Dias,
    @TrabajoDomingo = TrabajoDomingo,
    @Trabajo7Dias = Trabajo7Dias,
    @DiasTrabajados = DiasTrabajados
FROM dbo.fn_validacion_semana_nomina(@Fecha,@idEmployee);

/* =============================== TOTAL CAJAS EMPACADOR =============================== */

    SELECT
    @TotalCajas = COUNT(*)
    FROM vw_PackedUniqueBoxUnionBackUp
    WHERE id_employee = @idEmployee
    AND id_productionLine = @idProductionLine
    AND CAST(d_create AS DATE) = @Fecha
    AND id_pallet IS NOT NULL;


/* ========================= EMPLEADO ========================= */

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @NombreCompleto = LTRIM(RTRIM(CONCAT(
            e.v_name,' ',
            e.v_lastNamePat,' ',
            e.v_lastNameMat)))
    FROM dbo.Nom_Employees e
    WHERE e.id_employee = @idEmployee;
END;


/* ========================= TABULADOR ========================= */

SELECT
    @SueldoBase = ISNULL(t.d_basesalary,0),
    @Comision = ISNULL(t.d_commission,0),
    @SueldoSeptimoDia = ISNULL(t.n_SeventhDayPay,0)
FROM Nom_AttendenceList al
JOIN Nom_Tabulador t
    ON CAST(t.c_codigo_tab AS VARCHAR(20)) =
       CAST(al.c_codigo_tab AS VARCHAR(20))
WHERE al.id_employee = @idEmployee
AND CAST(al.d_attendence AS DATE) = @Fecha;


/* ========================= CÓDIGO ACTIVIDAD ESCANER ========================= */
    DECLARE @CodigoActividadEscaner VARCHAR(20);
    
    SELECT @CodigoActividadEscaner = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' 
    AND id_parameter = '016';
 

/* ========================= ACTIVIDADES ========================= */

    DECLARE @ActividadesMejorBanda TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSueldoBase TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorLinea TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorEmpaque TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesEmpacador TABLE (CodigoActividad VARCHAR(20));

    INSERT INTO @ActividadesMejorBanda
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='013';

    INSERT INTO @ActividadesSueldoBase
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='012';

    INSERT INTO @ActividadesSupervisorLinea
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='011';

    INSERT INTO @ActividadesSupervisorEmpaque
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='009';

    INSERT INTO @ActividadesEmpacador
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='014';

/* ========================= PRECIOS Y MÍNIMOS ========================= */

DECLARE
        @PrecioTN DECIMAL(11,2),
        @PrecioTE DECIMAL(11,2),
        @MinNormal DECIMAL(11,2),
        @MinExtra  DECIMAL(11,2)

    SELECT @PrecioTN = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter ='005';

    SELECT @PrecioTE = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '006';

    SELECT @MinNormal = SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT @MinExtra = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';
/* ========================= Empacador ========================= */

IF EXISTS (
    SELECT 1
    FROM @ActividadesEmpacador
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    SET @Resultado = dbo.fn_salary_empacador(
    @Fecha,
    @CodigoActividad, 
    @idEmployee,
    @idProductionLine,
    @PackedType,
    @Minimo7Dias,
    @PagoDomingo,
    @Trabajo7Dias,
    @TrabajoDomingo
);

END

/* ========================= SORTEADOR ========================= */

ELSE IF @CodigoActividad = @CodigoSorteador
BEGIN

    SET @Resultado = dbo.fn_salary_sorteador(
        @Fecha,
        @idProductionLine,
        @Minimo7Dias,
        @PagoDomingo,
        @Trabajo7Dias,
        @TrabajoDomingo
    );

END

/* =========================
       SOBRE SUELDO 
   ========================= */ 
   ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesMejorBanda
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN
    DECLARE
        @MejorSueldoSorteador DECIMAL(11,2) = 0,
        @Incentivo           DECIMAL(11,2) = 0;

    DECLARE @SueldosSorteador TABLE
    (
        id_productionLine CHAR(3),
        Sueldo            DECIMAL(11,2)
    );

  INSERT INTO @SueldosSorteador
SELECT
    al.id_productionLine,

    dbo.fn_salary_sorteador(
        @Fecha,
        al.id_productionLine,
        @Minimo7Dias,
        @PagoDomingo,
        @Trabajo7Dias,
        @TrabajoDomingo
    ) AS Sueldo

FROM dbo.Nom_AttendenceList al
WHERE al.d_attendence = @Fecha
AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoSorteador

GROUP BY al.id_productionLine;

    /* línea que mejor pagó por empleado */
    SELECT
        @MejorSueldoSorteador = MAX(Sueldo)
    FROM @SueldosSorteador;

    /* incentivo */
    SELECT
        @Incentivo = ISNULL(n_aboutSalary,0)
    FROM dbo.Nom_Tabulador
    WHERE CAST(c_codigo_tab AS VARCHAR(20)) = @CodigoActividad;

    SET @Resultado =
        ISNULL(@MejorSueldoSorteador,0)
      + ISNULL(@Incentivo,0);

IF DATEPART(WEEKDAY,@Fecha) = 1

    IF @Trabajo7Dias = 1
    BEGIN
        IF @Resultado < @Minimo7Dias
            SET @Resultado = @Minimo7Dias
    END

    ELSE IF @TrabajoDomingo = 1
    BEGIN
        IF @Resultado < @PagoDomingo
            SET @Resultado = @PagoDomingo
    END

END

/* ===================================================== */
/* SUPERVISOR EMPAQUE */
/* ===================================================== */

 ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSupervisorEmpaque 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @TotalLibras DECIMAL(11,2) = 0;

    SELECT
        @TotalLibras = ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha;


    SET @ComisionCalculada = @TotalLibras * ISNULL(@Comision,0);


    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado =
            @SueldoSeptimoDia + @ComisionCalculada;
    END
    ELSE
    BEGIN
        SET @Resultado =
            @SueldoBase + @ComisionCalculada;
    END

END


/* ===================================================== */
/* SUPERVISOR LÍNEA */
/* ===================================================== */
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesSupervisorLinea
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @LibrasLinea DECIMAL(11,2) = 0;

    SELECT
        @LibrasLinea =
            ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha
      AND id_productionLine = @idProductionLine;


    SET @ComisionCalculada = @LibrasLinea * ISNULL(@Comision,0);


    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado =
            @SueldoSeptimoDia + @ComisionCalculada;
    END
    ELSE
    BEGIN
        SET @Resultado =
            @SueldoBase + @ComisionCalculada;
    END

END

/* ===================================================== */
/* SOLO SUELDO BASE */
/* ===================================================== */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSueldoBase 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    /* Si es domingo y trabajó 7 días */
    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado = @SueldoSeptimoDia
    END
    ELSE
    BEGIN
        SET @Resultado = @SueldoBase
    END

END
ELSE IF @CodigoActividad = @CodigoActividadEscaner
BEGIN

    DECLARE 
        @MinimoNormal DECIMAL(11,2) = 0,
        @TotalCalculado DECIMAL(11,2) = 0;

    SELECT 
        @MinimoNormal = ISNULL(SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2))),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT 
        @ValorHoraExtra = ISNULL(TRY_CAST(v_valueParameters AS DECIMAL(11,2)),0)
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';

    SELECT 
        @HorasExtra = ISNULL(MAX(d_overtime),0)
    FROM dbo.Nom_WorkTime
    WHERE CAST(d_workTime AS DATE) = @Fecha;

    SET @TotalCalculado = 
        ISNULL(@MinimoNormal,0) + 
        (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

    IF @TotalCalculado > @SueldoBase
        SET @Resultado = @TotalCalculado;
    ELSE
        SET @Resultado = @SueldoBase;


    /* DOMINGO SI TRABAJO 7 DIAS */
    IF DATEPART(WEEKDAY,@Fecha) = 1
    AND @Trabajo7Dias = 1
    BEGIN

        SELECT
            @Minimo7Dias =
            SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
        FROM dbo.Conf_Parameters
        WHERE id_typeParameter = '01'
        AND id_parameter IN ('001','006','003');

        SET @CalcMinimo =
            ISNULL(@Minimo7Dias,0) +
            (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

        IF ISNULL(@SueldoSeptimoDia,0) > @CalcMinimo
            SET @Resultado = @SueldoSeptimoDia
        ELSE
            SET @Resultado = @CalcMinimo

    END

END



/* ========================= INGRESOS VARIOS ========================= */

 DECLARE @IngresoExtra DECIMAL(11,2)=0;

    IF @idEmployee IS NOT NULL
    BEGIN
        SELECT
            @IngresoExtra =
                SUM(
                    COALESCE(mi.n_amount,c.n_amount,0)
                    + ISNULL(c.n_unit,0)
                      * ISNULL(TRY_CAST(cp.v_valueParameters AS DECIMAL(11,2)),0)
                )
        FROM dbo.Nom_MiscellaneousIncome mi
        JOIN dbo.Nom_AttendenceList al
            ON al.id_attendence=mi.id_attendence
        JOIN dbo.Nom_concept c
            ON c.id_concept=mi.id_concept
        LEFT JOIN dbo.Conf_Parameters cp
            ON cp.id_typeParameter='01'
           AND cp.id_parameter='002'
       WHERE al.d_attendence=@Fecha
          AND al.id_employee=@idEmployee
    END;

    SET @Resultado = ISNULL(@Resultado,0) + ISNULL(@IngresoExtra,0);
    
    
/* ========================= DEDUCCIONES ========================= */

DECLARE @TotalDeducciones DECIMAL(11,2)=0;

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @TotalDeducciones =
            SUM(
                COALESCE(
                    mi.n_importefijo_ded,      
                    d.n_importefijo_ded,       
                    0
                )
            )
    FROM dbo.Nom_MiscellaneousIncome mi
    JOIN dbo.Nom_AttendenceList al
        ON al.id_attendence = mi.id_attendence
    LEFT JOIN dbo.Nom_Deduccion d
        ON d.id_deduccion = mi.id_Deductions
    WHERE al.d_attendence = @Fecha
      AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoActividad
      AND al.id_employee = @idEmployee
      AND mi.id_Deductions IS NOT NULL;
END;

SET @Resultado = ISNULL(@Resultado,0) - ISNULL(@TotalDeducciones,0);




/* ========================= RESULTADO ========================= */

INSERT INTO @Result
VALUES
(
@Fecha,
@idEmployee,
@NombreCompleto,
@CodigoActividad,
@idProductionLine,
@TotalCajas,
@Resultado,
@DiasTrabajados
);

        RETURN
        End
GO

GO

-- ----------------------------------------------------------------------------
-- FUNCION MODIFICADA dbo.fn_salary_tabPRUEBA
-- ----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION [dbo].[fn_salary_tabPRUEBA]
(
    @Fecha DATE,
    @CodigoActividad VARCHAR(20),
    @idProductionLine CHAR(3) = NULL,
    @idEmployee VARCHAR(6) = NULL,
    @PackedType CHAR(1) = '2'
) 
RETURNS @Result TABLE 
(
    Fecha DATE,
    IdEmpleado VARCHAR(6),
    NombreCompleto VARCHAR(200),
    CodigoActividad VARCHAR(20),
    LineaProduccion CHAR(3),
    TotalCajas INT,
    SueldoTotal DECIMAL(11,2),
    DiasTrabajados INT 
) 
AS
BEGIN

/* ========================= VARIABLES GENERALES ========================= */

DECLARE 
    @SueldoBase DECIMAL(11,2) = 0,
    @Comision DECIMAL(11,4) = 0,
    @Resultado DECIMAL(11,2) = 0,
    @ComisionCalculada DECIMAL(11,2) = 0,
    @SueldoSeptimoDia DECIMAL(11,2) = 0,
    @NombreCompleto VARCHAR(200) = NULL,
    @TotalCajas INT = 0,
    @PagoDomingo DECIMAL(11,2) = 0,
    @Minimo7Dias DECIMAL(11,2) = 0,
    @SueldoBaseDomingo DECIMAL(11,2) = 0,
    @TrabajoDomingo BIT = 0,
    @Trabajo7Dias BIT = 0,
    @ValorHoraExtra DECIMAL(11,2),
    @MinimoDomingo DECIMAL(11,2) = 0,
    @PagoGarantizadoDomingo DECIMAL(11,2) = 0,
    @FinSemana DATE,
    @Tarifa DECIMAL(10,2),
    @HorasExtra DECIMAL(8,2) = 0,
    @CalcMinimo DECIMAL (10,2),
    @CodigoSorteador VARCHAR(20),
    @DiasTrabajados INT = 0,
    @EsFestivo BIT = 0,
    @TrabajoFestivo BIT = 0,
    @PagoFestivo DECIMAL(11,2) = 0,
    @MinimoFestivo DECIMAL(11,2) = 0,
    @SueldoFestivoBase DECIMAL(11,2) = 0,
    @SueldoDescansoFestivo DECIMAL(11,2) = 0,
    @Asistio BIT = 0;
   

   SET @EsFestivo = 
    CASE 
        WHEN EXISTS (
            SELECT 1
            FROM Cat_Festivos
            WHERE CAST(D_fecha AS DATE) = @Fecha
        )
        THEN 1
        ELSE 0
    END;

  SET @Asistio =
    CASE 
        WHEN EXISTS (
            SELECT 1
            FROM Nom_AttendenceList
            WHERE id_employee = @idEmployee
              AND CAST(d_attendence AS DATE) = @Fecha
        )
        THEN 1
        ELSE 0
    END;


    SELECT @CodigoSorteador = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '010';


/* =============================== Domingos =============================== */


    SELECT
    @PagoDomingo = PagoDomingo,
    @Minimo7Dias = Minimo7Dias,
    @TrabajoDomingo = TrabajoDomingo,
    @Trabajo7Dias = Trabajo7Dias,
    @DiasTrabajados = DiasTrabajados
FROM dbo.fn_validacion_semana_nomina(@Fecha,@idEmployee);


/* =============================== TOTAL CAJAS EMPACADOR =============================== */

    SELECT
    @TotalCajas = COUNT(*)
    FROM vw_PackedUniqueBoxUnionBackUp
    WHERE id_employee = @idEmployee
    AND id_productionLine = @idProductionLine
    AND CAST(d_create AS DATE) = @Fecha
    AND id_pallet IS NOT NULL;


/* ========================= EMPLEADO ========================= */

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @NombreCompleto = LTRIM(RTRIM(CONCAT(
            e.v_name,' ',
            e.v_lastNamePat,' ',
            e.v_lastNameMat)))
    FROM dbo.Nom_Employees e
    WHERE e.id_employee = @idEmployee;
END;


/* ========================= TABULADOR ========================= */

SELECT
    @SueldoBase = ISNULL(t.d_basesalary,0),
    @Comision = ISNULL(t.d_commission,0),
    @SueldoSeptimoDia = ISNULL(t.n_SeventhDayPay,0),
    @SueldoFestivoBase = ISNULL(t.n_HolidayBasePay,0),
    @SueldoDescansoFestivo = ISNULL(t.n_WorkedRestHolidayPay,0)
FROM Nom_AttendenceList al
JOIN Nom_Tabulador t
    ON CAST(t.c_codigo_tab AS VARCHAR(20)) =
       CAST(al.c_codigo_tab AS VARCHAR(20))
WHERE al.id_employee = @idEmployee
AND CAST(al.d_attendence AS DATE) = @Fecha;


/* ========================= CÓDIGO ACTIVIDAD ESCANER ========================= */
    DECLARE @CodigoActividadEscaner VARCHAR(20);
    
    SELECT @CodigoActividadEscaner = LTRIM(RTRIM(v_valueParameters))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' 
    AND id_parameter = '016';
 

/* ========================= ACTIVIDADES ========================= */

    DECLARE @ActividadesMejorBanda TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSueldoBase TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorLinea TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesSupervisorEmpaque TABLE (CodigoActividad VARCHAR(20));
    DECLARE @ActividadesEmpacador TABLE (CodigoActividad VARCHAR(20));

    INSERT INTO @ActividadesMejorBanda
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='013';

    INSERT INTO @ActividadesSueldoBase
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='012';

    INSERT INTO @ActividadesSupervisorLinea
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='011';

    INSERT INTO @ActividadesSupervisorEmpaque
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='009';

    INSERT INTO @ActividadesEmpacador
    SELECT value FROM dbo.Conf_Parameters
    CROSS APPLY STRING_SPLIT(v_valueParameters, ',')
    WHERE id_typeParameter='02' AND id_parameter='014';

/* ========================= PRECIOS Y MÍNIMOS ========================= */

DECLARE
        @PrecioTN DECIMAL(11,2),
        @PrecioTE DECIMAL(11,2),
        @MinNormal DECIMAL(11,2),
        @MinExtra  DECIMAL(11,2)

    SELECT @PrecioTN = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter ='005';

    SELECT @PrecioTE = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '02' AND id_parameter = '006';

    SELECT @MinNormal = SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter IN ('001','007');

    SELECT @MinExtra = TRY_CAST(v_valueParameters AS DECIMAL(11,2))
    FROM dbo.Conf_Parameters
    WHERE id_typeParameter = '01'
      AND id_parameter = '002';
/* ========================= Empacador ========================= */

IF EXISTS (
    SELECT 1
    FROM @ActividadesEmpacador
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    SET @Resultado = dbo.fn_salary_empacadorPRUEBA(
    @Fecha,
    @CodigoActividad, 
    @idEmployee,
    @idProductionLine,
    @PackedType,
    @Minimo7Dias,
    @PagoDomingo,
    @Trabajo7Dias,
    @TrabajoDomingo
);

END

/* ========================= SORTEADOR ========================= */

ELSE IF @CodigoActividad = @CodigoSorteador
BEGIN

    SET @Resultado = dbo.fn_salary_sorteadorPRUEBA(
        @Fecha,
        @idProductionLine,
        @Minimo7Dias,
        @PagoDomingo,
        @Trabajo7Dias,
        @TrabajoDomingo
    );

END

/* ========================= SOBRE SUELDO ========================= */
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesMejorBanda
    WHERE LTRIM(RTRIM(CodigoActividad)) = LTRIM(RTRIM(@CodigoActividad))
)
BEGIN
    DECLARE
        @MejorSueldoSorteador DECIMAL(11,2) = 0,
        @Incentivo           DECIMAL(11,2) = 0;

    DECLARE @SueldosSorteador TABLE
    (
        id_productionLine CHAR(3),
        Sueldo            DECIMAL(11,2)
    );

    /*  SUELDO POR CADA LÍNEA REAL */
    INSERT INTO @SueldosSorteador
    SELECT
        al.id_productionLine,
        MAX(
            dbo.fn_salary_sorteadorPRUEBA(
                @Fecha,
                al.id_productionLine,  
                @Minimo7Dias,
                @PagoDomingo,
                @Trabajo7Dias,
                @TrabajoDomingo
            )
        )
    FROM dbo.Nom_AttendenceList al
    WHERE al.d_attendence = @Fecha
      AND LTRIM(RTRIM(al.c_codigo_tab)) = LTRIM(RTRIM(@CodigoSorteador))
      AND al.id_productionLine IS NOT NULL  
    GROUP BY al.id_productionLine;

    /*  MEJOR LÍNEA */
    SELECT
        @MejorSueldoSorteador = MAX(Sueldo)
    FROM @SueldosSorteador;

    /*  INCENTIVO */
    SELECT
        @Incentivo = ISNULL(n_aboutSalary,0)
    FROM dbo.Nom_Tabulador
    WHERE LTRIM(RTRIM(c_codigo_tab)) = LTRIM(RTRIM(@CodigoActividad));

    /*  RESULTADO FINAL */
    SET @Resultado =
        ISNULL(@MejorSueldoSorteador,0)
      + ISNULL(@Incentivo,0);

END


/* ========================= SUPERVISOR DE EMPAQUE  ========================= */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSupervisorEmpaque 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE @TotalLibras DECIMAL(11,2) = 0;

    SELECT
        @TotalLibras = ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha;


    SET @ComisionCalculada = @TotalLibras * ISNULL(@Comision,0);


    /* =========================
       CALCULO FINAL
    ========================= */

    IF @EsFestivo = 1
    BEGIN
        -- FESTIVO

        IF DATEPART(WEEKDAY,@Fecha) = 1
        BEGIN
            -- FESTIVO EN DOMINGO
            SET @Resultado =
                @SueldoDescansoFestivo + @ComisionCalculada;
        END
        ELSE IF @Asistio = 1
        BEGIN
            -- FESTIVO TRABAJADO
            SET @Resultado =
                @SueldoFestivoBase + @ComisionCalculada;
        END
        ELSE
        BEGIN
            -- FESTIVO NO TRABAJADO
            SET @Resultado =
                @SueldoBase;
        END

    END
    ELSE
    BEGIN
        -- DIA NORMAL

        IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
        BEGIN
            SET @Resultado =
                @SueldoSeptimoDia + @ComisionCalculada;
        END
        ELSE
        BEGIN
            SET @Resultado =
                @SueldoBase + @ComisionCalculada;
        END
    END

END


/* ===================================================== */
/* SUPERVISOR LÍNEA */
/* ===================================================== */
ELSE IF EXISTS (
    SELECT 1
    FROM @ActividadesSupervisorLinea
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    DECLARE 
        @LibrasLinea DECIMAL(11,2) = 0,
        @SueldoFestivo DECIMAL(11,2) = 0;

    SELECT
        @LibrasLinea =
            ISNULL(SUM(n_poundsnormaltime + n_poundsOvertime),0)
    FROM dbo.Nom_ProductionTotal
    WHERE CAST(d_WorkDay AS DATE) = @Fecha
      AND id_productionLine = @idProductionLine;


    SET @ComisionCalculada = @LibrasLinea * ISNULL(@Comision,0);


    /* ===== TU LOGICA NORMAL (SE QUEDA IGUAL) ===== */
    IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
    BEGIN
        SET @Resultado =
            @SueldoSeptimoDia + @ComisionCalculada;
    END
    ELSE
    BEGIN
        SET @Resultado =
            @SueldoBase + @ComisionCalculada;
    END


    /* ===== SOLO FESTIVO SIN COMISION ===== */
    IF @EsFestivo = 1
    BEGIN
        IF DATEPART(WEEKDAY,@Fecha) = 1
        BEGIN
            SET @SueldoFestivo = @SueldoDescansoFestivo;
        END
        ELSE IF @Asistio = 1
        BEGIN
            SET @SueldoFestivo = @SueldoFestivoBase;
        END
        ELSE
        BEGIN
            SET @SueldoFestivo = @SueldoBase;
        END

        /* ===== COMPARAR ===== */
        IF @SueldoFestivo > @Resultado
        BEGIN
            SET @Resultado = @SueldoFestivo;
        END
    END

END
/* ========================= SUELDO BASE ========================= */

ELSE IF EXISTS (
    SELECT 1 
    FROM @ActividadesSueldoBase 
    WHERE CodigoActividad = @CodigoActividad
)
BEGIN

    IF @EsFestivo = 1
    BEGIN
        IF DATEPART(WEEKDAY,@Fecha) = 1
        BEGIN
            -- FESTIVO EN DOMINGO
            SET @Resultado = @SueldoDescansoFestivo;
        END
        ELSE IF @Asistio = 1
        BEGIN
            -- FESTIVO TRABAJADO
            SET @Resultado = @SueldoFestivoBase;
        END
        ELSE
        BEGIN
            -- FESTIVO NO TRABAJADO
            SET @Resultado = @SueldoBase;
        END
    END
    ELSE
    BEGIN
        -- DIA NORMAL

        IF DATEPART(WEEKDAY,@Fecha) = 1 AND @Trabajo7Dias = 1
        BEGIN
            SET @Resultado = @SueldoSeptimoDia;
        END
        ELSE
        BEGIN
            SET @Resultado = @SueldoBase;
        END
    END
    
END
/* ========================= Actividad  de escaner ========================= */

ELSE IF @CodigoActividad = @CodigoActividadEscaner
BEGIN

    DECLARE 
        @MinimoNormal DECIMAL(11,2) = 0,
        @TotalCalculado DECIMAL(11,2) = 0;

    SELECT 
        @HorasExtra = ISNULL(MAX(d_overtime),0)
    FROM dbo.Nom_WorkTime
    WHERE CAST(d_workTime AS DATE) = @Fecha;

    SET @TotalCalculado = 
        ISNULL(@MinimoNormal,0) + 
        (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

    IF @TotalCalculado > @SueldoBase
        SET @Resultado = @TotalCalculado;
    ELSE
        SET @Resultado = @SueldoBase;


    /* DOMINGO SI TRABAJO 7 DIAS */
    IF DATEPART(WEEKDAY,@Fecha) = 1
    AND @Trabajo7Dias = 1
    BEGIN

        SELECT
            @Minimo7Dias =
            SUM(TRY_CAST(v_valueParameters AS DECIMAL(11,2)))
        FROM dbo.Conf_Parameters
        WHERE id_typeParameter = '01'
        AND id_parameter IN ('001','006','003');

        SET @CalcMinimo =
            ISNULL(@Minimo7Dias,0) +
            (ISNULL(@HorasExtra,0) * ISNULL(@ValorHoraExtra,0));

        IF ISNULL(@SueldoSeptimoDia,0) > @CalcMinimo
            SET @Resultado = @SueldoSeptimoDia
        ELSE
            SET @Resultado = @CalcMinimo

    END


    /* ===== FESTIVO  ===== */
    IF @EsFestivo = 1
    BEGIN
        IF DATEPART(WEEKDAY,@Fecha) = 1
        BEGIN
            SET @Resultado = @SueldoDescansoFestivo;
        END
        ELSE IF @Asistio = 1
        BEGIN
            SET @Resultado = @SueldoFestivoBase;
        END
        ELSE
        BEGIN
            SET @Resultado = @SueldoBase;
        END
    END

END


/* ========================= INGRESOS VARIOS ========================= */

 DECLARE @IngresoExtra DECIMAL(11,2)=0;

    IF @idEmployee IS NOT NULL
    BEGIN
        SELECT
            @IngresoExtra =
                SUM(
                    COALESCE(mi.n_amount,c.n_amount,0)
                    + ISNULL(c.n_unit,0)
                      * ISNULL(TRY_CAST(cp.v_valueParameters AS DECIMAL(11,2)),0)
                )
        FROM dbo.Nom_MiscellaneousIncome mi
        JOIN dbo.Nom_AttendenceList al
            ON al.id_attendence=mi.id_attendence
        JOIN dbo.Nom_concept c
            ON c.id_concept=mi.id_concept
        LEFT JOIN dbo.Conf_Parameters cp
            ON cp.id_typeParameter='01'
           AND cp.id_parameter='002'
       WHERE al.d_attendence=@Fecha
          AND al.id_employee=@idEmployee
    END;

    SET @Resultado = ISNULL(@Resultado,0) + ISNULL(@IngresoExtra,0);
    
    
/* ========================= DEDUCCIONES ========================= */

DECLARE @TotalDeducciones DECIMAL(11,2)=0;

IF @idEmployee IS NOT NULL
BEGIN
    SELECT
        @TotalDeducciones =
            SUM(
                COALESCE(
                    mi.n_importefijo_ded,      
                    d.n_importefijo_ded,       
                    0
                )
            )
    FROM dbo.Nom_MiscellaneousIncome mi
    JOIN dbo.Nom_AttendenceList al
        ON al.id_attendence = mi.id_attendence
    LEFT JOIN dbo.Nom_Deduccion d
        ON d.id_deduccion = mi.id_Deductions
    WHERE al.d_attendence = @Fecha
      AND CAST(al.c_codigo_tab AS VARCHAR(20)) = @CodigoActividad
      AND al.id_employee = @idEmployee
      AND mi.id_Deductions IS NOT NULL;
END;

SET @Resultado = ISNULL(@Resultado,0) - ISNULL(@TotalDeducciones,0);




/* ========================= RESULTADO ========================= */

INSERT INTO @Result
VALUES
(
@Fecha,
@idEmployee,
@NombreCompleto,
@CodigoActividad,
@idProductionLine,
@TotalCajas,
@Resultado,
@DiasTrabajados
);

        RETURN
        End
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_GetAttendanceByWeek
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_GetAttendanceByWeek]
    @id_workGroup   CHAR(4),
    @c_sequence_per CHAR(2),
    @id_season      CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.id_employee,
        e.vName,
        e.vLastNamePat,
        e.vLastNameMat,
        e.nPairNumber,
        a.d_attendance_date,
        a.c_day_of_week,
        a.c_present,
        p.d_startDate_per,
        p.d_endDate_per
    FROM       dbo.Payroll_Attendance        a (NOLOCK)
    INNER JOIN dbo.Payroll_AttendancePeriod  p (NOLOCK)
            ON a.c_semana_cp     = p.c_sequence_per
    LEFT  JOIN dbo.nomEmployees              e (NOLOCK)
            ON a.id_employee     = e.idEmployee
    WHERE  a.id_workGroup    = @id_workGroup
       AND a.c_semana_cp     = @c_sequence_per
       AND (@id_season IS NULL OR p.id_period = @id_season OR p.id_period IS NULL)
    ORDER BY
        ISNULL(e.nPairNumber, '99'),
        e.vName,
        a.d_attendance_date;
END
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_GetAvailableWeeks
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_GetAvailableWeeks]
    @id_season CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c_sequence_per,
        d_startDate_per,
        d_endDate_per,
        v_name_per,
        id_period AS id_season
    FROM dbo.Payroll_AttendancePeriod (NOLOCK)
    WHERE (@id_season IS NULL OR id_period = @id_season)
        AND c_active = '1'
    ORDER BY d_startDate_per DESC -- Más recientes primero
END
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_GetCurrentWeek
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_GetCurrentWeek]
    @id_season CHAR(2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @current_date DATETIME = GETDATE()
    DECLARE @week_number VARCHAR(2)
    
    SET @week_number = dbo.f_getsem_sisuvex(@id_season, @current_date)
    
    SELECT 
        @week_number AS c_sequence_per,
        d_startDate_per,
        d_endDate_per,
        v_name_per
    FROM dbo.Payroll_AttendancePeriod (NOLOCK)
    WHERE c_sequence_per = @week_number
        AND (@id_season IS NULL OR id_period = @id_season OR id_period IS NULL)
        AND c_active = '1'
END
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_GetInfoCierreSemana
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_GetInfoCierreSemana
(
    @Fecha DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.id_period AS id_season,
        p.c_sequence_per,
        p.d_startDate_per,
        p.d_endDate_per
    FROM Payroll_AttendancePeriod p
    WHERE @Fecha BETWEEN p.d_startDate_per AND p.d_endDate_per;
END
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_ModifyEmployeeWeeklyList
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_ModifyEmployeeWeeklyList]
    @c_sequence_per CHAR(2),
    @d_startDate_per DATETIME,
    @d_endDate_per DATETIME,
    @id_employee CHAR(6),
    @id_workGroup CHAR(3)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.id_employee,

        CONCAT(
            E.v_lastNamePat, ' ',
            E.v_lastNameMat, ' ',
            E.v_name
        ) AS Empleado,

        D.id_paymentPlace,

        CONVERT(VARCHAR(20), D.id_paymentPlace) +
        ' - ' +
        ISNULL(P.v_namePlace, '') AS LugarPago,

        D.id_activity

    FROM dbo.Nom_EmployeeAttendenceList D

    INNER JOIN dbo.Nom_Employees E
        ON E.id_employee = D.id_employee

    LEFT JOIN dbo.Nom_PlacePayment P
        ON P.id_placePayment = D.id_paymentPlace

    WHERE D.c_sequence_per = @c_sequence_per
      AND D.d_startDate_per = @d_startDate_per
      AND D.d_endDate_per = @d_endDate_per
      AND D.id_employee = @id_employee
      AND D.id_workGroup = @id_workGroup;
END
GO

GO

-- ----------------------------------------------------------------------------
-- PROCEDIMIENTO MODIFICADA dbo.sp_NomEmployeesExecute
-- ----------------------------------------------------------------------------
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
    @idDepartment         CHAR(3)       = NULL,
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
    @beneficiaryName      VARCHAR(200)  = NULL,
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
    SET @idDepartment = NULLIF(LTRIM(RTRIM(@idDepartment)), '');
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
    SET @beneficiaryName = NULLIF(LTRIM(RTRIM(@beneficiaryName)), '');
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
            id_department,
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
            v_beneficiaryName,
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
            @idDepartment,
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
            @beneficiaryName,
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
            id_department       = @idDepartment,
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
            v_beneficiaryName   = @beneficiaryName,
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

GO

-- ----------------------------------------------------------------------------
-- VISTA MODIFICADA dbo.vw_NomEmployee_DailySalaryByWeek
-- ----------------------------------------------------------------------------
CREATE OR ALTER VIEW [dbo].[vw_NomEmployee_DailySalaryByWeek]
AS
SELECT
    RTRIM(e.[id_employee])                                    AS [IdEmployee],
    LTRIM(RTRIM(
        ISNULL(e.[v_lastNamePat], N'') + N' '
        + ISNULL(e.[v_lastNameMat], N'') + N' '
        + ISNULL(e.[v_name], N'')
    ))                                                        AS [NombreEmpleado],
    CAST(h.[d_fecha_cpn] AS DATE)                             AS [Fecha],
    h.[n_importe_hoj]                                         AS [ImporteDiario],
    h.[n_destajo_hoj]                                         AS [Destajo],
    h.[n_hrsnorm_hoj]                                         AS [HrsNormales],
    h.[n_hrsext_hoj]                                          AS [HrsExtra],
    RTRIM(h.[c_numhoja_cpn])                                  AS [NumHoja],
    RTRIM(h.[c_semana_cpn])                                   AS [SemanaNomhoja],
    RTRIM(p.[id_period])                                      AS [IdPeriod],
    RTRIM(p.[c_sequence_per])                                 AS [CSequencePeriod],
    CAST(p.[d_startDate_per] AS DATE)                         AS [InicioPeriodo],
    CAST(p.[d_endDate_per] AS DATE)                           AS [FinPeriodo],
    p.[v_name_per]                                            AS [NombrePeriodo],
    RTRIM(p.[id_period])                                      AS [IdSeasonPeriodo],
    RTRIM(e.[id_season])                                      AS [IdSeasonEmpleado],
    RTRIM(e.[id_paymentPlace])                                AS [LugarPago],
    RTRIM(h.[c_activo_hoj])                                   AS [Activo],
    RTRIM(c.[c_codigo_lot])                                   AS [IdLot],
    lot.[v_nameLot]                                           AS [NombreLote],
    RTRIM(c.[c_codigo_tab])                                   AS [CodigoTabulador],
    t.[v_descripcion_tab]                                     AS [DescripcionTabulador]
FROM [AgroSmart_SanAndres].[dbo].[nomhojas] AS h
INNER JOIN [dbo].[Nom_Employees] AS e
    ON RTRIM(h.[c_codigo_emp]) = RTRIM(e.[id_employee])
LEFT JOIN [AgroSmart_SanAndres].[dbo].[nomcpnomina] AS c
    ON RTRIM(c.[c_numhoja_cpn]) = RTRIM(h.[c_numhoja_cpn])
   AND RTRIM(c.[c_semana_cpn]) = RTRIM(h.[c_semana_cpn])
   AND RTRIM(c.[c_fecha_cpn]) = RTRIM(h.[c_fecha_cpn])
LEFT JOIN [dbo].[Nom_Tabulador] AS t
    ON RTRIM(t.[c_codigo_tab]) = RTRIM(c.[c_codigo_tab])
LEFT JOIN (
    SELECT
        RTRIM(pl.[id_lot]) AS [id_lot],
        MAX(pl.[v_nameLot]) AS [v_nameLot]
    FROM [dbo].[Pack_Lot] AS pl
    GROUP BY RTRIM(pl.[id_lot])
) AS lot
    ON lot.[id_lot] = RTRIM(c.[c_codigo_lot])
OUTER APPLY (
    SELECT TOP (1)
        pap.[id_period],
        pap.[c_sequence_per],
        pap.[d_startDate_per],
        pap.[d_endDate_per],
        pap.[v_name_per]
    FROM [dbo].[Payroll_AttendancePeriod] AS pap
    WHERE CAST(h.[d_fecha_cpn] AS DATE) >= CAST(pap.[d_startDate_per] AS DATE)
      AND CAST(h.[d_fecha_cpn] AS DATE) <= CAST(pap.[d_endDate_per] AS DATE)
      AND pap.[c_active] = N'1'
      AND (
            pap.[id_period] IS NULL
         OR e.[id_season] IS NULL
         OR RTRIM(pap.[id_period]) = RTRIM(e.[id_season])
      )
    ORDER BY
        pap.[d_startDate_per] DESC,
        pap.[id_period],
        pap.[c_sequence_per]
) AS p;
GO

GO

-- ----------------------------------------------------------------------------
-- VISTA MODIFICADA dbo.vw_PackWareHousesCat
-- ----------------------------------------------------------------------------
CREATE OR ALTER VIEW [dbo].[vw_PackWareHousesCat]
AS
	SELECT
		wrh.c_active			AS [Activo],
		id_warehouses		AS [Código],
		v_namewarehouses	AS [Nombre],
		CONCAT_WS(' ',emp.v_name, emp.v_lastNamePat, emp.v_lastNameMat) AS [Responsable]
	FROM Pack_Warehouses	AS wrh
	LEFT JOIN Nom_Employees AS emp ON emp.id_employee = wrh.id_employee
GO
