using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SisUvex.Catalogos.Metods.Querys;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SisUvex.Catalogos.Metods.Values;

namespace SisUvex.Catalogos.Nom_Deducciones
{
	public class ClsDeducciones
	{
		public string? id_deduccion { get; set; }
		public string? v_descripcion_ded { get; set; }
		public string? c_prioridad { get; set; }
		public decimal? n_importefijo_ded { get; set; }
		public string? c_codigo_cta { get; set; }
		public string? c_activo_ded { get; set; }

		public string? v_userCreate { get; set; }

		public ClsAddDeducciones clsAdd;

		public (bool, string) AddNomDeductions()
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlTransaction transaction = sql.cnn.BeginTransaction())
				{
					try
					{
						// INSERT EN SISUVEX
						string querySisUvex = @"
                    INSERT INTO SisUvex.dbo.Nom_Deduccion
                    (
                        id_deduccion,
                        v_descripcion_ded,
                        c_prioridad,
                        n_importefijo_ded,
                        c_codigo_cta,
                        c_activo_ded,
                        userCreate,
                        d_create
                    )
                    VALUES
                    (
                        @id,
                        @descripcion,
                        @prioridad,
                        @importe,
                        @cuenta,
                        @activo,
                        @usuario,
                        GETDATE()
                    );";

						using (SqlCommand cmd = new SqlCommand(
							querySisUvex, sql.cnn, transaction))
						{
							AgregarParametros(cmd);

							cmd.Parameters.AddWithValue(
								"@usuario", User.GetUserName());

							cmd.ExecuteNonQuery();
						}

						// INSERT EN AGROSMART
						string queryAgroSmart = @"
                    INSERT INTO AgroSmart_SanAndres.dbo.nomdeduccion
                    (
                        c_codigo_ded,
                        v_descripcion_ded,
                        c_ordenrecibo_ded,
                        n_importefijo_ded,
                        n_numsdf_ded,
                        n_porcentajeper_ded,
                        c_aplica_ded,
                        c_criterio_ded,
                        c_tipodesc_ded,
                        c_codigo_usu,
                        d_creacion_ded,
                        c_codigo_cta,
                        c_activo_ded,
                        n_importedia_ded,
                        c_horasnormales_tab,
                        c_nadomingo_tab,
                        c_dispersar_ded
                    )
                    VALUES
                    (
                        @id,
                        @descripcion,
                        @prioridad,
                        @importe,
                        0.00,
                        0.00,
                        'F',
                        'T',
                        'I',
                        @usuario,
                        GETDATE(),
                        @cuenta,
                        @activo,
                        0.00,
                        NULL,
                        NULL,
                        NULL
                    );";

						using (SqlCommand cmd = new SqlCommand(
							queryAgroSmart, sql.cnn, transaction))
						{
							AgregarParametros(cmd);

							cmd.Parameters.AddWithValue(
								"@usuario", User.GetUserName());

							cmd.ExecuteNonQuery();
						}

						transaction.Commit();

						return (true, "");
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				return (false, ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		private void AgregarParametros(SqlCommand cmd)
		{
			cmd.Parameters.AddWithValue("@id", id_deduccion);

			cmd.Parameters.AddWithValue(
				"@descripcion",
				(object)v_descripcion_ded ?? DBNull.Value);

			cmd.Parameters.AddWithValue(
				"@prioridad",
				(object)c_prioridad ?? DBNull.Value);

			cmd.Parameters.AddWithValue(
				"@importe",
				n_importefijo_ded ?? 0.00m);

			cmd.Parameters.AddWithValue(
				"@cuenta",
				(object)c_codigo_cta ?? DBNull.Value);

			cmd.Parameters.AddWithValue(
				"@activo",
				(object)c_activo_ded ?? DBNull.Value);
		}
		public (bool, string) UpdateNomDeductions()
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlTransaction transaction = sql.cnn.BeginTransaction())
				{
					try
					{
						string querySisUvex = @"
                    UPDATE SisUvex.dbo.Nom_Deduccion
                    SET
                        v_descripcion_ded = @descripcion,
                        c_prioridad = @prioridad,
                        n_importefijo_ded = @importe,
                        c_codigo_cta = @cuenta,
                        c_activo_ded = @activo,
                        userUpdate = @usuario,
                        d_update = GETDATE()
                    WHERE id_deduccion = @id;";

						using (SqlCommand cmd = new SqlCommand(
							querySisUvex, sql.cnn, transaction))
						{
							AgregarParametros(cmd);

							cmd.Parameters.AddWithValue(
								"@usuario", User.GetUserName());

							if (cmd.ExecuteNonQuery() == 0)
								throw new Exception("No se encontró la deducción en SisUvex.");
						}

						string queryAgroSmart = @"
                    UPDATE AgroSmart_SanAndres.dbo.nomdeduccion
                    SET
                        v_descripcion_ded = @descripcion,
                        c_ordenrecibo_ded = @prioridad,
                        n_importefijo_ded = @importe,
                        c_codigo_cta = @cuenta,
                        c_activo_ded = @activo,
                        c_usumod_ded = @usuario,
                        d_modifi_ded = GETDATE()
                    WHERE c_codigo_ded = @id;";

						using (SqlCommand cmd = new SqlCommand(
							queryAgroSmart, sql.cnn, transaction))
						{
							AgregarParametros(cmd);

							cmd.Parameters.AddWithValue(
								"@usuario", User.GetUserName());

							if (cmd.ExecuteNonQuery() == 0)
								throw new Exception("No se encontró la deducción en AgroSmart.");
						}

						transaction.Commit();

						return (true, "");
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				return (false, ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		public (bool, string) DeleteNomDeductions()
		{
			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				using (SqlTransaction transaction = sql.cnn.BeginTransaction())
				{
					try
					{
						// ELIMINAR DE SISUVEX
						string querySisUvex = @"
                    DELETE FROM SisUvex.dbo.Nom_Deduccion
                    WHERE id_deduccion = @id;";

						using (SqlCommand cmd = new SqlCommand(
							querySisUvex, sql.cnn, transaction))
						{
							cmd.Parameters.Add("@id", SqlDbType.Char, 2).Value =
								id_deduccion;

							int filas = cmd.ExecuteNonQuery();

							if (filas == 0)
								throw new Exception("No se encontró la deducción en SisUvex.");
						}

						// ELIMINAR DE AGROSMART
						string queryAgroSmart = @"
                    DELETE FROM AgroSmart_SanAndres.dbo.nomdeduccion
                    WHERE c_codigo_ded = @id;";

						using (SqlCommand cmd = new SqlCommand(
							queryAgroSmart, sql.cnn, transaction))
						{
							cmd.Parameters.Add("@id", SqlDbType.Char, 2).Value =
								id_deduccion;

							int filas = cmd.ExecuteNonQuery();

							if (filas == 0)
								throw new Exception("No se encontró la deducción en AgroSmart.");
						}

						transaction.Commit();

						return (true, "");
					}
					catch
					{
						transaction.Rollback();
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				return (false, ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
	}
}
