-- ============================================================================
-- Migracion generada: V20261229_1300__Com_ComparacionInicial.sql
-- Area: Com
-- Descripcion: comparacion inicial
-- Base dev: SisUvexDany
-- Referencia: SisUvexRefDany
-- Generada con sql/schema/migration_diff.py a partir de exports TSV.
-- Secciones aceptadas: 2 de 2
-- Revisar el archivo antes de commitear; probar con Reset-DevDb.ps1.
-- ============================================================================

-- ----------------------------------------------------------------------------
-- COLUMNAS NUEVAS en dbo.Nom_Employees
-- ----------------------------------------------------------------------------
ALTER TABLE [dbo].[Nom_Employees] ADD
    [v_beneficiaryName] varchar(200) NULL,
    [id_department] char(3) NULL;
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
