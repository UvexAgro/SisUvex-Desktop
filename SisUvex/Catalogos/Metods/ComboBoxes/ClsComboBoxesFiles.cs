
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Configuracion;

using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace SisUvex.Catalogos.Metods.ComboBoxes
{
    internal class ClsComboBoxFiles
    {
        public static string dataDirectory = ClsRutasDatos.DataDirectory;
        private static string rutaConsultaCbo = Path.Combine(dataDirectory, "querys", "cbo");
        private static Dictionary<string, string> cboFiles = new Dictionary<string, string>();
        private static Dictionary<string, string> lastUpdateDates = new Dictionary<string, string>();

        //CACHE EN MEMORIA PARA NO REPETIR ALTER/CHECKS DE CHANGE TRACKING EN LA MISMA SESION
        private static bool dbChangeTrackingReady = false;
        private static readonly HashSet<string> tablesWithChangeTracking = new(StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> tablesWithoutChangeTracking = new(StringComparer.OrdinalIgnoreCase); //SIN PK O SIN PERMISOS: NO SE REINTENTA
        private static readonly Regex safeSqlName = new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);
        private static readonly Dictionary<string, ClsCatalog> catalogs = new(StringComparer.Ordinal);

        static ClsComboBoxFiles()
        {
            Register(ClsObject.WorkPlan.Catalog);
            Register(ClsObject.Grower.Catalog);
            Register(ClsObject.Gtin.Catalog);
            Register(ClsObject.Category.Catalog);
            Register(ClsObject.Crop.Catalog);
            Register(ClsObject.Color.Catalog);
            Register(ClsObject.Contractor.Catalog);
            Register(ClsObject.Variety.Catalog);
            Register(ClsObject.Lot.Catalog);
            Register(ClsObject.Presentation.Catalog);
            Register(ClsObject.Container.Catalog);
            Register(ClsObject.Distributor.Catalog);
            Register(ClsObject.Pti.Catalog);
            Register(ClsObject.Price.Catalog);
            Register(ClsObject.Size.Catalog);
            Register(ClsObject.WorkGroup.Catalog);
            Register(ClsObject.ProductionLine.Catalog);
            Register(ClsObject.PlacePayment.Catalog);
            Register(ClsObject.DiningHall.Catalog);
            Register(ClsObject.DinerProvider.Catalog);
            Register(ClsObject.Season.Catalog);
            Register(ClsObject.SeasonType.Catalog);
            Register(ClsObject.City.Catalog);
            Register(ClsObject.StateMx.Catalog);
            Register(ClsObject.TransferLocation.Catalog);
            Register(ClsObject.Department.Catalog);
            Register(ClsObject.Consignee.Catalog);
            Register(ClsObject.AgencyTradeUS.Catalog);
            Register(ClsObject.AgencyTradeMX.Catalog);
            Register(ClsObject.TransportLine.Catalog);
            Register(ClsObject.Driver.Catalog);
            Register(ClsObject.Truck.Catalog);
            Register(ClsObject.FreightContainer.Catalog);
            Register(ClsObject.ManifestTemplate.Catalog);
            Register(ClsObject.Unit.Catalog);
            Register(ClsObject.MaterialType.Catalog);
            Register(ClsObject.MaterialProvider.Catalog);
            Register(ClsObject.MaterialWarehouse.Catalog);
            Register(ClsObject.MaterialCatalog.Catalog);
            Register(ClsObject.ForeignDest.Catalog);
            Register(ClsObject.Farm.Catalog);
            Register(ClsObject.VehicleType.Catalog);
            Register(ClsObject.Vehicle.Catalog);
            Register(ClsObject.Market.Catalog);
            Register(ClsObject.TypeBox.Catalog);
            Register(ClsObject.LabelLegend.Catalog);
            Register(ClsObject.Nom_WorkGroup.Catalog);
            Register(ClsObject.Nom_AgriculturalCycle.Catalog);
            Register(ClsObject.Payroll_AttendancePeriod.Catalog);
            Register(ClsObject.AttendanceType.Catalog);
        }

        private static void Register(ClsCatalog catalog)
        {
            foreach (string key in catalog.Queries.Keys)
                catalogs.Add(key, catalog);
        }

        public static DataTable GetCboCatalogDataTable(string catalogName)
        {
            DataTable dataTable = new DataTable();

            if (!cboFiles.ContainsKey(catalogName)) //SI CBOFILES NO CONTIENE EL NOMBRE DEL CATALOGO, LO AGREGA COMO RUTA
                cboFiles[catalogName] = Path.Combine(rutaConsultaCbo, catalogName + ".dat");

            if (lastUpdateDates.Count == 0) //SI NO HAY NADA EN LASTUPDATEDATES, LO CARGA DEL ARCHIVO
                LoadLastUpdateDates();

            if (!lastUpdateDates.ContainsKey(catalogName)) //SI NO CONTIENE EL NOMBRE DEL CATALOGO EN EL DICCIONARIO, LO AGREGA CON LA FECHA MINIMA
                lastUpdateDates[catalogName] = DateTime.MinValue.ToString();

            string lastUpdateDate = lastUpdateDates[catalogName]; //OBTIENE EL WATERMARK LOCAL DEL CATALOGO EN EL DICCIONARIO
            //OBTIENE EL WATERMARK DE CHANGE TRACKING EN BD PARA LAS TABLAS QUE USA ESE CATALOGO
            string databaseLastUpdateDate = GetDataBaseLastUpdateDate(catalogName, out bool forceRefresh);

            if (forceRefresh) //HUBO CAMBIOS EN EL GRUPO DE TABLAS O SE HABILITO CT POR PRIMERA VEZ
            {
                dataTable = GetDataTableForFile(catalogName); //OBTIENE EL DATATABLE SEGUN EL NOMBRE DEL CATALOGO

                string directoryPath = Path.GetDirectoryName(cboFiles[catalogName]); //OBTIENE LA DIRECCION DEL ARCHIVO DE ESE CATALOGO
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);
                using (FileStream fileStream = new FileStream(cboFiles[catalogName], FileMode.Create)) //LE AGREGA EL DATATABLE A ESE ARCHIVO
                {
                    var serializedData = ConvertDataTableToList(dataTable);    //////////////////////////////////////////
                    JsonSerializer.Serialize(fileStream, serializedData);
                }

                lastUpdateDates[catalogName] = databaseLastUpdateDate; // ACTUALIZA EL WATERMARK EN EL DICCIONARIO
                SaveLastUpdateDates(); // ACTUALIZA EL WATERMARK EN EL ARCHIVO DE LAS FECHAS/VERSIONES DE ACTUALIZACIONES
            }
            else
            {
                //SI SOLO SUBIO LA VERSION GLOBAL POR OTRA TABLA, AVANZA EL WATERMARK LOCAL SIN RECONSULTAR
                if (lastUpdateDate != databaseLastUpdateDate)
                {
                    lastUpdateDates[catalogName] = databaseLastUpdateDate;
                    SaveLastUpdateDates();
                }

                if (File.Exists(cboFiles[catalogName])) // SI NO HA HABIDO ACTUALIZACIONES DEL GRUPO, JALA DIRECTO DEL ARCHIVO
                {
                    using (FileStream fileStream = new FileStream(cboFiles[catalogName], FileMode.Open))
                    {
                        var serializedData = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(fileStream);
                        dataTable = ConvertListToDataTable(serializedData);
                    }
                }
                else //SI NO HAY ARCHIVO LOCAL, CONSULTA BD UNA VEZ
                {
                    dataTable = GetDataTableForFile(catalogName);
                    string directoryPath = Path.GetDirectoryName(cboFiles[catalogName]);
                    if (!Directory.Exists(directoryPath))
                        Directory.CreateDirectory(directoryPath);
                    using (FileStream fileStream = new FileStream(cboFiles[catalogName], FileMode.Create))
                    {
                        var serializedData = ConvertDataTableToList(dataTable);
                        JsonSerializer.Serialize(fileStream, serializedData);
                    }
                }
            }
            // PARA MOSTRAR LOS NOMBRES DE LAS COLUMNAS DEL DATATABLE
            //string columnNames = string.Join("\n", dataTable.Columns.Cast<DataColumn>().Select(c => $"-{c.ColumnName}-"));
            //MessageBox.Show(columnNames);
            return dataTable;
        }

        /// <summary>
        /// Fuerza que la próxima llamada a <see cref="GetCboCatalogDataTable"/> para <paramref name="catalogName"/>
        /// vuelva a consultar la base de datos, ignorando el archivo cacheado en disco.
        /// Útil después de un alta/modificación/estatus hecho desde la aplicación, si se quiere
        /// refrescar de inmediato sin esperar a que Change Tracking marque un watermark distinto.
        /// </summary>
        public static void InvalidateCache(string catalogName)
        {
            if (lastUpdateDates.Count == 0)
                LoadLastUpdateDates();

            lastUpdateDates[catalogName] = DateTime.MinValue.ToString();
            SaveLastUpdateDates();
        }

        public static void SaveLastUpdateDates()
        {
            //GUARDAR EL ARCHIVO DE LAS FECHAS DE ACTUALIZACIONES
            string filePath = Path.Combine(rutaConsultaCbo, "lastUpdateDates.dat");
            Directory.CreateDirectory(rutaConsultaCbo); //EN EL PRIMER ARRANQUE LA CARPETA AUN NO EXISTE

            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            {
                JsonSerializer.Serialize(fileStream, lastUpdateDates);
            }
        }

        public static void LoadLastUpdateDates()
        {
            //CARGAR EL ARCHIVO DE LAS FECHAS DE ACTUALIZACIONES
            string filePath = Path.Combine(rutaConsultaCbo, "lastUpdateDates.dat");
            if (File.Exists(filePath))
            {
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
                {
                    lastUpdateDates = JsonSerializer.Deserialize<Dictionary<string, string>>(fileStream);
                }
            }
        }

        private static List<Dictionary<string, object>> ConvertDataTableToList(DataTable table)
        {
            //CONVIERTE EL DATATABLE A UNA LISTA DE DICCIONARIOS INCLUYENDO NULLS
            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in table.Rows)
            {
                var rowDict = new Dictionary<string, object>();
                foreach (DataColumn column in table.Columns)
                {
                    // Reemplazar DBNull.Value por null
                    rowDict[column.ColumnName] = row[column] == DBNull.Value ? null : row[column];
                }
                result.Add(rowDict);
            }
            return result;
        }


        private static DataTable ConvertListToDataTable(List<Dictionary<string, object>> list)
        {
            //CONVIERTE LA LISTA DE DICCIONARIOS A UN DATATABLE INCLUYENDO NULLS
            DataTable table = new DataTable();
            if (list.Count > 0)
            {
                foreach (var column in list[0].Keys)
                {
                    table.Columns.Add(column);
                }

                foreach (var rowDict in list)
                {
                    var row = table.NewRow();
                    foreach (var column in rowDict.Keys)
                    {
                        // Reemplazar null por DBNull.Value
                        row[column] = rowDict[column] ?? DBNull.Value;
                    }
                    table.Rows.Add(row);
                }
            }
            return table;
        }


        private static DataTable GetDataTableForFile(string catalogName)
        {
            if (catalogs.TryGetValue(catalogName, out ClsCatalog? catalog)
                && catalog.Queries.TryGetValue(catalogName, out string? query))
                return ClsQuerysDB.GetDataTable(query);

            return ClsQuerysDB.GetDataTable(string.Empty);
        }

        /// <summary>
        /// OBTIENE EL WATERMARK DE CHANGE TRACKING PARA EL CATALOGO.
        /// SI FALTA CT EN LA BD O EN ALGUNA TABLA DEL GRUPO, LO HABILITA Y FUERZA REFRESCO ESA PRIMERA VEZ.
        /// </summary>
        private static string GetDataBaseLastUpdateDate(string catalogName, out bool forceRefresh)
        {
            forceRefresh = false;

            List<string> tables = GetCatalogTables(catalogName); //TABLAS QUE AFECTAN ESTE CATALOGO (1 O VARIAS)
            if (tables.Count == 0)
                return string.Empty;

            //SI LA BD NO TIENE CHANGE TRACKING, LO ACTIVA UNA SOLA VEZ
            if (!EnsureDatabaseChangeTracking())
                return DateTime.UtcNow.Ticks.ToString(); //SI FALLA EL ENSURE, FUERZA REFRESCO PARA NO QUEDAR CON CACHE VIEJO

            bool newlyEnabled = false;
            foreach (string tableName in tables) //REVISA CADA TABLA DEL GRUPO; SI NO TIENE CT, LO CREA
            {
                if (EnsureTableChangeTracking(tableName))
                    newlyEnabled = true;
            }

            string currentVersion = GetChangeTrackingCurrentVersion(); //VERSION ACTUAL DE CT EN LA BD
            if (string.IsNullOrEmpty(currentVersion))
                currentVersion = "0";

            //SI ALGUNA TABLA DEL GRUPO NO PUEDE TENER CT, NO HAY FORMA DE SABER SI CAMBIO: SIEMPRE REFRESCA
            if (tables.Any(tablesWithoutChangeTracking.Contains))
            {
                forceRefresh = true;
                return currentVersion;
            }

            //SI SE ACABA DE HABILITAR CT EN ALGUNA TABLA, NO HAY HISTORIAL PREVIO: HAY QUE REFRESCAR EL .DAT
            if (newlyEnabled)
            {
                forceRefresh = true;
                return currentVersion;
            }

            //SI EL WATERMARK LOCAL NO ES NUMERICO (CACHE VIEJO DE Pack_TablesUpdates / MinValue), FUERZA REFRESCO
            if (!long.TryParse(lastUpdateDates.GetValueOrDefault(catalogName), out long lastVersion))
            {
                forceRefresh = true;
                return currentVersion;
            }

            if (long.TryParse(currentVersion, out long current) && current > lastVersion)
            {
                //SI LA VERSION SUBIO, REVISA SI ALGUNA TABLA DEL GRUPO TUVO CAMBIOS DESDE LA VERSION LOCAL
                forceRefresh = CatalogTablesHaveChanges(tables, lastVersion);
            }

            return currentVersion;
        }

        /// <summary>
        /// LISTA DE TABLAS CUYOS CAMBIOS INVALIDAN EL CACHE DEL CATALOGO.
        /// SI EL CATALOGO DEPENDE DE JOINS, CacheTables TRAE EL GRUPO; SI NO, SOLO TableName.
        /// </summary>
        private static List<string> GetCatalogTables(string catalogName)
        {
            if (!catalogs.TryGetValue(catalogName, out ClsCatalog? catalog))
                return new List<string>();

            if (catalog.CacheTables.Count > 0)
                return catalog.CacheTables.ToList();

            string tableName = GetTableName(catalogName);
            return string.IsNullOrEmpty(tableName)
                ? new List<string>()
                : new List<string> { tableName };
        }

        private static string GetTableName(string catalogName)
        {
            return catalogs.TryGetValue(catalogName, out ClsCatalog? catalog)
                ? catalog.TableName
                : string.Empty;
        }

        /// <summary>
        /// ACTIVA CHANGE TRACKING A NIVEL DE BASE DE DATOS SI AUN NO ESTA ACTIVO.
        /// </summary>
        private static bool EnsureDatabaseChangeTracking()
        {
            if (dbChangeTrackingReady)
                return true;

            //REVISA SI YA ESTA ACTIVO EN LA BD ACTUAL
            string exists = ClsQuerysDB.GetData("SELECT 1 FROM sys.change_tracking_databases WHERE database_id = DB_ID()");

            if (exists == "1")
            {
                dbChangeTrackingReady = true;
                return true;
            }

            //LO ACTIVA EN LA BD ACTUAL (REQUIERE PERMISOS DE ALTER DATABASE)
            string enableDb = @"DECLARE @db sysname = DB_NAME();
                                DECLARE @sql nvarchar(max) = N'ALTER DATABASE ' + QUOTENAME(@db)
                                    + N' SET CHANGE_TRACKING = ON (CHANGE_RETENTION = 7 DAYS, AUTO_CLEANUP = ON)';
                                EXEC sys.sp_executesql @sql;";

            if (!ClsQuerysDB.ExecuteQuery(enableDb))
                return false;

            dbChangeTrackingReady = true;
            return true;
        }

        /// <summary>
        /// ACTIVA CHANGE TRACKING EN LA TABLA SI AUN NO LO TIENE.
        /// DEVUELVE TRUE SI LO HABILITO EN ESTE MOMENTO (PRIMERA VEZ).
        /// </summary>
        private static bool EnsureTableChangeTracking(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName) || !safeSqlName.IsMatch(tableName))
                return false;

            if (tablesWithChangeTracking.Contains(tableName) || tablesWithoutChangeTracking.Contains(tableName)) //YA SE VERIFICO EN ESTA SESION
                return false;

            //REVISA SI LA TABLA YA TIENE CT
            string exists = ClsQuerysDB.GetData($@" SELECT 1
                                                    FROM sys.change_tracking_tables ct
                                                    INNER JOIN sys.tables t ON t.object_id = ct.object_id
                                                    INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
                                                    WHERE s.name = 'dbo' AND t.name = '{tableName}'");

            if (exists == "1")
            {
                tablesWithChangeTracking.Add(tableName);
                return false; //YA EXISTIA: NO ES PRIMERA VEZ
            }

            //SI LA TABLA NO EXISTE, NO INTENTA ALTER
            string tableExists = ClsQuerysDB.GetData(
                $"SELECT 1 FROM sys.tables t INNER JOIN sys.schemas s ON s.schema_id = t.schema_id WHERE s.name = 'dbo' AND t.name = '{tableName}'");
            if (tableExists != "1")
                return false;

            //CT REQUIERE LLAVE PRIMARIA; SIN ELLA EL ALTER FALLA, ASI QUE NI SE INTENTA
            string hasPrimaryKey = ClsQuerysDB.GetData(
                $"SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.{tableName}') AND is_primary_key = 1");
            if (hasPrimaryKey != "1")
            {
                tablesWithoutChangeTracking.Add(tableName);
                return false;
            }

            //HABILITA CT EN LA TABLA (REQUIERE PK Y PERMISOS DE ALTER TABLE)
            string enableTable =
                $"ALTER TABLE [dbo].[{tableName}] ENABLE CHANGE_TRACKING WITH (TRACK_COLUMNS_UPDATED = OFF);";

            if (!ClsQuerysDB.ExecuteQuery(enableTable))
            {
                tablesWithoutChangeTracking.Add(tableName);
                return false;
            }

            tablesWithChangeTracking.Add(tableName);
            return true; //SE CREO AHORA: LA PRIMERA VEZ HAY QUE REFRESCAR CACHE
        }

        private static string GetChangeTrackingCurrentVersion()
        {
            //VERSION GLOBAL DE CHANGE TRACKING EN LA BD (SUBE CON CUALQUIER CAMBIO EN TABLAS CON CT)
            return ClsQuerysDB.GetData("SELECT CAST(CHANGE_TRACKING_CURRENT_VERSION() AS varchar(30))");
        }

        /// <summary>
        /// REVISA SI ALGUNA DE LAS TABLAS DEL GRUPO TUVO CAMBIOS DESDE @lastVersion.
        /// ASI NO SE INVALIDA EL CACHE POR CAMBIOS DE TABLAS AJENAS AL CATALOGO.
        /// </summary>
        private static bool CatalogTablesHaveChanges(List<string> tables, long lastVersion)
        {
            foreach (string tableName in tables)
            {
                if (string.IsNullOrWhiteSpace(tableName) || !safeSqlName.IsMatch(tableName))
                    continue;

                //SI LA VERSION LOCAL ES MENOR A LA MINIMA VALIDA, CT YA LIMPIO EL HISTORIAL: HAY QUE REFRESCAR
                string minValid = ClsQuerysDB.GetData(
                    $"SELECT CAST(CHANGE_TRACKING_MIN_VALID_VERSION(OBJECT_ID('dbo.{tableName}')) AS varchar(30))");
                if (long.TryParse(minValid, out long minVersion) && lastVersion < minVersion)
                    return true;

                //BUSCA CAMBIOS EN ESA TABLA DESDE LA VERSION LOCAL
                string hasChanges = ClsQuerysDB.GetData($@"SELECT TOP (1) 1 FROM CHANGETABLE(CHANGES [dbo].[{tableName}], {lastVersion}) AS CT");

                if (hasChanges == "1")
                    return true;
            }

            return false;
        }

        public static bool IsInfoNeededToUpdate(string catalogName)
        {
            //CONSULTA SI LA INFORMACION DEL CATALOGO NECESITA SER ACTUALIZADA (CAMBIOS EN SU GRUPO DE TABLAS)
            if (lastUpdateDates.Count == 0)
                LoadLastUpdateDates();

            if (!lastUpdateDates.ContainsKey(catalogName))
                return false;

            GetDataBaseLastUpdateDate(catalogName, out bool forceRefresh);
            return forceRefresh;
        }
    }
}
