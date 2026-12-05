using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SisUvex.Catalogos.Metods.DataGridViews
{
    /// <summary>
    /// Lee y guarda los acomodos de grid del usuario en <c>Sys_UserGridLayout</c>.
    /// Carga todos los acomodos del usuario en una sola consulta y los mantiene en memoria.
    /// Los errores no se muestran al usuario: si la tabla no existe, el acomodo funciona solo durante la sesión.
    /// </summary>
    internal static class ClsGridLayoutStore
    {
        private const int SqlErrorInvalidObjectName = 208;

        private static readonly JsonSerializerOptions jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private static Dictionary<string, GridLayout>? cache;
        private static string? cacheUserId;
        private static bool tableUnavailable;

        public static GridLayout? Get(string gridKey)
        {
            EnsureLoaded();
            return cache!.TryGetValue(gridKey, out GridLayout? layout) ? Clone(layout) : null;
        }

        public static void Save(string gridKey, GridLayout layout)
        {
            EnsureLoaded();
            cache![gridKey] = Clone(layout)!;

            string? userId = User.GetUserId();
            if (tableUnavailable || string.IsNullOrEmpty(userId))
                return;

            const string query = @"
                UPDATE dbo.Sys_UserGridLayout
                   SET v_layoutJson = @json, d_update = SYSDATETIME()
                 WHERE id_user = @idUser AND v_gridKey = @gridKey;

                IF @@ROWCOUNT = 0
                    INSERT INTO dbo.Sys_UserGridLayout (id_user, v_gridKey, v_layoutJson)
                    VALUES (@idUser, @gridKey, @json);";

            Execute(query, cmd =>
            {
                AddKeyParameters(cmd, userId, gridKey);
                cmd.Parameters.Add("@json", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(layout, jsonOptions);
                cmd.ExecuteNonQuery();
            });
        }

        public static void Delete(string gridKey)
        {
            EnsureLoaded();
            cache!.Remove(gridKey);

            string? userId = User.GetUserId();
            if (tableUnavailable || string.IsNullOrEmpty(userId))
                return;

            Execute("DELETE FROM dbo.Sys_UserGridLayout WHERE id_user = @idUser AND v_gridKey = @gridKey;", cmd =>
            {
                AddKeyParameters(cmd, userId, gridKey);
                cmd.ExecuteNonQuery();
            });
        }

        public static GridLayout? Clone(GridLayout? layout)
        {
            return layout == null ? null : Deserialize(JsonSerializer.Serialize(layout, jsonOptions));
        }

        private static void EnsureLoaded()
        {
            string? userId = User.GetUserId();
            if (cache != null && cacheUserId == userId)
                return;

            cache = new Dictionary<string, GridLayout>(StringComparer.Ordinal);
            cacheUserId = userId;

            if (tableUnavailable || string.IsNullOrEmpty(userId))
                return;

            Execute("SELECT v_gridKey, v_layoutJson FROM dbo.Sys_UserGridLayout WHERE id_user = @idUser;", cmd =>
            {
                cmd.Parameters.Add("@idUser", SqlDbType.VarChar, 20).Value = userId;
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    GridLayout? layout = Deserialize(reader.GetString(1));
                    if (layout != null)
                        cache[reader.GetString(0)] = layout;
                }
            });
        }

        private static GridLayout? Deserialize(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<GridLayout>(json, jsonOptions);
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"Acomodo de grid inválido: {ex.Message}");
                return null;
            }
        }

        private static void AddKeyParameters(SqlCommand cmd, string userId, string gridKey)
        {
            cmd.Parameters.Add("@idUser", SqlDbType.VarChar, 20).Value = userId;
            cmd.Parameters.Add("@gridKey", SqlDbType.VarChar, 150).Value = gridKey;
        }

        private static void Execute(string query, Action<SqlCommand> action)
        {
            SQLControl sql = new SQLControl();
            try
            {
                sql.OpenConectionWrite();
                using SqlCommand cmd = new SqlCommand(query, sql.cnn);
                action(cmd);
            }
            catch (SqlException ex) when (ex.Number == SqlErrorInvalidObjectName)
            {
                tableUnavailable = true;
                Debug.WriteLine("No existe dbo.Sys_UserGridLayout; el acomodo de columnas no se guardará.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Acomodo de grid: {ex.Message}");
            }
            finally
            {
                sql.CloseConectionWrite();
            }
        }
    }
}
