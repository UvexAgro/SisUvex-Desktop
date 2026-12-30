using SisUvex.Catalogos.Metods;
using SisUvex.Nomina.Employees.EmployeesCatalog;
using static SisUvex.Nomina.Employees.EmployeeExcelImport.EmployeeValidation;

namespace SisUvex.Nomina.Employees.EmployeeExcelImport
{
    /// <summary>Clave de la validación que se aplica a una columna del Excel.</summary>
    internal enum EmployeeValidation
    {
        Text,
        NotNull,
        MaxLength,
        EmployeeId,
        Date,
        Integer,
        Curp,
        Rfc,
        Nss,
        Gender,
        CatalogId,
        FixedList,
        DuplicateId,
        SaveError
    }

    /// <summary>Columna disponible para la plantilla y para la importación de empleados.</summary>
    internal sealed class EmployeeExcelColumn
    {
        public EmployeeExcelColumn(string header, string dbColumn, int maxLength, params EmployeeValidation[] validations)
        {
            Header = header;
            DbColumn = dbColumn;
            MaxLength = maxLength;

            List<EmployeeValidation> list = validations.Length == 0 ? [Text] : validations.Distinct().ToList();
            if (maxLength > 0 && !list.Contains(EmployeeValidation.MaxLength))
                list.Add(EmployeeValidation.MaxLength); // Al final, para que primero se reporte el formato propio de la columna.
            Validations = list;
        }

        /// <summary>Nombre que ve el usuario en el encabezado de la plantilla.</summary>
        public string Header { get; }

        /// <summary>Nombre de la columna en Nom_Employees. No se escribe en la plantilla.</summary>
        public string DbColumn { get; }

        /// <summary>Largo máximo (varchar/char o dígitos de un numeric). 0 = sin límite.</summary>
        public int MaxLength { get; }

        public IReadOnlyList<EmployeeValidation> Validations { get; }

        /// <summary>Si es obligatoria, su checkbox queda marcado y bloqueado.</summary>
        public bool Required { get; init; }

        /// <summary>Clave del catálogo de combos (ClsObject.X.Cbo) para validar el id y generar su hoja de apoyo.</summary>
        public string? Catalog { get; init; }

        /// <summary>Valores fijos permitidos (código, descripción).</summary>
        public IReadOnlyList<(string Id, string Name)>? FixedValues { get; init; }

        /// <summary>Otros encabezados aceptados al leer el Excel.</summary>
        public string[] Aliases { get; init; } = [];

        public bool HasSupportSheet => Catalog != null || FixedValues != null;

        public bool Has(EmployeeValidation validation) => Validations.Contains(validation);
    }

    /// <summary>Grupo de columnas que se muestra como un checkbox de selección rápida.</summary>
    internal sealed record EmployeeColumnGroup(string Name, string[] Columns);

    internal partial class ClsEmployeeExcelImport
    {
        public const string IdEmployeeColumn = "id_employee";

        /// <summary>
        /// Columnas de la plantilla, en el orden en que se generan.
        /// Formato: (encabezado visible, columna en BD, largo máximo, validaciones).
        /// El largo máximo agrega solo la validación MaxLength; para fechas se usa 0.
        /// v_observations (Documentos) queda fuera hasta definir cómo se manejará.
        /// </summary>
        public static List<EmployeeExcelColumn> GetColumns() =>
        [
            new("Código", IdEmployeeColumn, 6, NotNull, EmployeeId) { Required = true },
            new("A. Paterno", "v_lastNamePat", 30, Text),
            new("A. Materno", "v_lastNameMat", 30, Text),
            new("Nombre", "v_name", 50, Text),
            new("Lugar de pago", "id_paymentPlace", 4, CatalogId) { Catalog = ClsObject.PlacePayment.Cbo, Aliases = ["LP"] },
            new("Temporada", "id_season", 2, CatalogId) { Catalog = ClsObject.Season.Cbo },
            new("Cuadrilla", "id_workGroup", 4, CatalogId) { Catalog = ClsObject.WorkGroup.Cbo },
            new("Proveedor", "id_dinerProvider", 3, CatalogId) { Catalog = ClsObject.DinerProvider.Cbo },
            new("Línea", "id_productionLine", 3, CatalogId) { Catalog = ClsObject.ProductionLine.Cbo },
            new("IMSS", "c_numimss", 11, Nss) { Aliases = ["NSS"] },
            new("CURP", "v_curp", 18, Curp),
            new("RFC", "v_rfcEmp", 13, Rfc),
            new("Nacimiento", "d_dateBirth", 0, Date),
            new("Inicio", "d_startDate", 0, Date),
            new("Reingreso", "d_reentrydDate", 0, Date),
            new("Baja", "d_exitDate", 0, Date),
            new("Motivo de baja", "c_reasonTerm", 50, Text),
            new("Estado", "c_stateCode", 2, CatalogId) { Catalog = ClsObject.StateMx.Cbo },
            new("Género", "c_gender", 1, Gender) { FixedValues = [("M", "Masculino"), ("F", "Femenino")] },
            new("Estado civil", "c_maritalStatus", 1, FixedList) { FixedValues = ReadFixedCombo(EEmployees.LoadMaritalStatusCombo) },
            new("Tipo", "c_status", 1, FixedList) { FixedValues = ReadFixedCombo(EEmployees.LoadEmployeeTypeCombo) },
            new("Comentarios", "v_comments", 250, Text),
            new("Contacto de emergencia", "v_emergencyContact", 50, Text),
            new("Tel. emergencia", "v_emergencyPhone", 15, Text),
            new("C.P.", "n_zipCode", 5, Integer),
            new("Correo", "v_email", 100, Text),
            new("Teléfono", "v_phoneNumber", 15, Text),
        ];

        /// <summary>
        /// Grupos de selección rápida de la ventana de plantilla. Cada grupo genera su propio checkbox.
        /// Las columnas se indican con su nombre en BD o con su encabezado visible.
        /// </summary>
        public static List<EmployeeColumnGroup> GetColumnGroups() =>
        [
            new("Básicas", GetBasicColumns()),
            // Ejemplo para agregar otro grupo:
            // new("Fechas", ["d_dateBirth", "d_startDate", "d_reentrydDate", "d_exitDate"]),
        ];

        public static string[] GetBasicColumns() =>
        [
            "id_employee",
            "v_lastNamePat",
            "v_lastNameMat",
            "v_name",
            "id_paymentPlace",
            "id_season",
            "c_numimss",
            "v_curp",
            "v_rfcEmp",
            "d_dateBirth",
            "d_startDate",
            "c_gender",
            "c_status",
        ];

        /// <summary>
        /// Textos del panel de errores: tipo de error (primer nivel), tipo de validación (segundo nivel)
        /// y la ayuda que se muestra en la celda y en la plantilla.
        /// </summary>
        private static (string ErrorType, string Title, string Hint) DescribeValidation(EmployeeValidation validation) => validation switch
        {
            NotNull => ("Datos obligatorios", "Valor obligatorio vacío", "Dato obligatorio."),
            MaxLength => ("Formato de datos", "Longitud excedida", "Excede la longitud permitida."),
            EmployeeId => ("Formato de datos", "Código de empleado no válido", "Código de 6 caracteres con dígito verificador válido."),
            Date => ("Formato de datos", "Fecha no válida", "Fecha con formato dd/mm/aaaa."),
            Integer => ("Formato de datos", "Número entero no válido", "Solo números enteros."),
            Curp => ("Formato de datos", "CURP no válida", "CURP de 18 caracteres."),
            Rfc => ("Formato de datos", "RFC no válido", "RFC de persona física de 13 caracteres."),
            Nss => ("Formato de datos", "NSS no válido", "Número de seguro social de 11 dígitos."),
            Gender => ("Formato de datos", "Género no válido", "M = Masculino, F = Femenino."),
            FixedList => ("Formato de datos", "Valor fuera de la lista", "Usa uno de los códigos permitidos."),
            CatalogId => ("Catálogos", "ID inexistente", "Código de un registro existente del catálogo."),
            DuplicateId => ("Registros repetidos", "Código de empleado repetido", "El código aparece en más de una fila."),
            SaveError => ("Errores al guardar", "No se pudo guardar", "No se pudo guardar el empleado."),
            _ => ("Formato de datos", "Texto no válido", "Texto.")
        };
    }
}
