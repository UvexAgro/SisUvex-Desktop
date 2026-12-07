
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Querys;
using SisUvex.Nomina.Ingresos_Diversos;

namespace SisUvex.Nomina.Ingresos_Diversos
{
	internal class ClsDeducciones
	{
		public FrmDeducciones frmDeu;

		private string SqlTexto(string valor)
		{
			return (valor ?? "").Replace("'", "''");
		}

		private string SqlDecimal(decimal valor)
		{
			return valor.ToString(CultureInfo.InvariantCulture);
		}

		private string ObtenerFiltroAsistencia(
			string idAttendence,
			string idWorkGroupEmployeeDaily)
		{
			if (!string.IsNullOrWhiteSpace(idWorkGroupEmployeeDaily))
			{
				return $"id_workGroupEmployeeDaily = '{SqlTexto(idWorkGroupEmployeeDaily)}'";
			}

			if (!string.IsNullOrWhiteSpace(idAttendence))
			{
				return $"id_attendence = '{SqlTexto(idAttendence)}'";
			}

			throw new Exception("No se encontró el identificador de asistencia.");
		}

		private bool ObtenerMonto(out decimal descuento)
		{
			descuento = 0;

			string monto = !string.IsNullOrWhiteSpace(frmDeu.txbMmodificarD.Text)
				? frmDeu.txbMmodificarD.Text.Trim()
				: frmDeu.txbMontoDeduccion.Text.Trim();

			if (!decimal.TryParse(
				monto,
				NumberStyles.Number,
				CultureInfo.CurrentCulture,
				out descuento))
			{
				MessageBox.Show("El monto del descuento no es válido.");
				return false;
			}

			if (descuento < 0)
			{
				MessageBox.Show("El descuento no puede ser negativo.");
				return false;
			}

			return true;
		}

		private string ObtenerIdDeduccionSeleccionada()
		{
			object valor = frmDeu.cboDeducciones.SelectedValue;

			if (valor == null || valor == DBNull.Value || valor is DataRowView)
			{
				throw new Exception("Seleccione una deducción válida.");
			}

			return valor.ToString();
		}

		// ==========================================
		// CARGAR COMBOBOX
		// ==========================================

		public void CboDeducciones(ComboBox cbo)
		{
			DataTable dtDeu = ClsQuerysDB.GetDataTable(@"
                SELECT
                    id_deduccion AS [id],
                    v_descripcion_ded AS [name],
                    ISNULL(n_importefijo_ded, 0) AS Descuento
                FROM [SisUvex].[dbo].[Nom_Deduccion]
                WHERE c_activo_ded = '1'
                ORDER BY v_descripcion_ded
            ");

			ClsComboBoxes.LoadComboBoxDataSource(cbo, dtDeu);
		}

		// ==========================================
		// VALIDAR SI YA EXISTE LA DEDUCCIÓN
		// ==========================================

		private bool ExisteDeduccionEnAsistencia(
			string idAttendence,
			string idWorkGroupEmployeeDaily,
			string idDeduction)
		{
			string filtro = ObtenerFiltroAsistencia(
				idAttendence,
				idWorkGroupEmployeeDaily);

			string query = $@"
                SELECT COUNT(*)
                FROM [SisUvex].[dbo].[Nom_MiscellaneousIncome]
                WHERE {filtro}
                  AND id_Deductions = '{SqlTexto(idDeduction)}'";

			object resultado = ClsQuerysDB.GetData(query);

			return Convert.ToInt32(resultado) > 0;
		}

		// ==========================================
		// INSERTAR DEDUCCIÓN
		// ==========================================

		public void InsertarDeducciones()
		{
			try
			{
				string idDeduction = ObtenerIdDeduccionSeleccionada();

				string idAttendence = null;
				string idWorkGroupEmployeeDaily = null;

				if (frmDeu.EsCampo)
				{
					idWorkGroupEmployeeDaily =
						frmDeu.IdWorkGroupEmployeeDaily;
				}
				else
				{
					idAttendence = frmDeu.IdAttendence;
				}

				if (string.IsNullOrWhiteSpace(idAttendence) &&
					string.IsNullOrWhiteSpace(idWorkGroupEmployeeDaily))
				{
					MessageBox.Show("No se encontró la asistencia.");
					return;
				}

				if (ExisteDeduccionEnAsistencia(
					idAttendence,
					idWorkGroupEmployeeDaily,
					idDeduction))
				{
					MessageBox.Show(
						"Este descuento ya fue agregado a esta asistencia.");
					return;
				}

				if (!ObtenerMonto(out decimal descuento))
					return;

				string idAttendenceSQL =
					string.IsNullOrWhiteSpace(idAttendence)
					? "NULL"
					: $"'{SqlTexto(idAttendence)}'";

				string idWorkGroupSQL =
					string.IsNullOrWhiteSpace(idWorkGroupEmployeeDaily)
					? "NULL"
					: $"'{SqlTexto(idWorkGroupEmployeeDaily)}'";

				// IMPORTANTE:
				// Se conserva DateTime.Today como en tu código original.
				// Si necesitas la fecha seleccionada de la nómina,
				// habrá que recibirla desde el formulario.

				string fecha = DateTime.Today.ToString("yyyyMMdd");

				string query = $@"
                    INSERT INTO [SisUvex].[dbo].[Nom_MiscellaneousIncome]
                    (
                        id_attendence,
                        id_workGroupEmployeeDaily,
                        id_concept,
                        n_amount,
                        id_Deductions,
                        n_importefijo_ded,
                        v_userCreate,
                        d_dateCreate,
                        d_date
                    )
                    VALUES
                    (
                        {idAttendenceSQL},
                        {idWorkGroupSQL},
                        NULL,
                        {SqlDecimal(descuento)},
                        '{SqlTexto(idDeduction)}',
                        (
                            SELECT n_importefijo_ded
                            FROM [SisUvex].[dbo].[Nom_Deduccion]
                            WHERE id_deduccion = '{SqlTexto(idDeduction)}'
                        ),
                        'SYSTEM',
                        GETDATE(),
                        CONVERT(date, '{fecha}', 112)
                    )";

				ClsQuerysDB.ExecuteQuery(query);

				MessageBox.Show("Deducción agregada correctamente.");
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al insertar la deducción:\n" + ex.Message);
			}
		}

		// ==========================================
		// ACTUALIZAR DEDUCCIÓN
		// ==========================================

		public void ActualizarDeducciones()
		{
			try
			{
				string idDeductionsNuevo =
					ObtenerIdDeduccionSeleccionada();

				string idDeductionsAnterior = frmDeu.IdDeductions;

				if (string.IsNullOrWhiteSpace(idDeductionsAnterior))
				{
					MessageBox.Show("No se encontró la deducción original.");
					return;
				}

				if (!ObtenerMonto(out decimal descuento))
					return;

				string idAttendence = null;
				string idWorkGroupEmployeeDaily = null;

				if (frmDeu.EsCampo)
				{
					idWorkGroupEmployeeDaily =
						frmDeu.IdWorkGroupEmployeeDaily;
				}
				else
				{
					idAttendence = frmDeu.IdAttendence;
				}

				string filtro = ObtenerFiltroAsistencia(
					idAttendence,
					idWorkGroupEmployeeDaily);

				string query = $@"
                    UPDATE [SisUvex].[dbo].[Nom_MiscellaneousIncome]
                    SET
                        id_Deductions = '{SqlTexto(idDeductionsNuevo)}',
                        n_amount = {SqlDecimal(descuento)},
                        n_importefijo_ded =
                        (
                            SELECT n_importefijo_ded
                            FROM [SisUvex].[dbo].[Nom_Deduccion]
                            WHERE id_deduccion = '{SqlTexto(idDeductionsNuevo)}'
                        ),
                        v_userModify = 'SYSTEM',
                        d_dateModify = GETDATE()
                    WHERE {filtro}
                      AND id_Deductions = '{SqlTexto(idDeductionsAnterior)}'";

				ClsQuerysDB.ExecuteQuery(query);

				MessageBox.Show("Deducción actualizada correctamente.");
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al actualizar la deducción:\n" + ex.Message);
			}
		}

		// ==========================================
		// ELIMINAR DEDUCCIÓN DESDE GRID
		// ==========================================

		public void EliminarDeduccionDesdeGrid(
			DataGridView dgv,
			ClsIngresosDiversos clsIngresos)
		{
			try
			{
				if (dgv.CurrentRow == null)
				{
					MessageBox.Show("Seleccione un registro.");
					return;
				}

				// La consulta del DataGridView debe incluir
				// id_Deductions con este nombre.

				if (!dgv.Columns.Contains("id_Deductions"))
				{
					MessageBox.Show(
						"No se encontró la columna id_Deductions en el listado.");
					return;
				}

				object valorDeduccion =
					dgv.CurrentRow.Cells["id_Deductions"].Value;

				if (valorDeduccion == null ||
					valorDeduccion == DBNull.Value ||
					string.IsNullOrWhiteSpace(valorDeduccion.ToString()))
				{
					MessageBox.Show(
						"Esta asistencia no tiene descuento para eliminar.");
					return;
				}

				string idDeductions = valorDeduccion.ToString();

				string idAttendence = null;
				string idWorkGroupEmployeeDaily = null;

				if (dgv.Columns.Contains("id_workGroupEmployeeDaily"))
				{
					object valor = dgv.CurrentRow.Cells[
						"id_workGroupEmployeeDaily"].Value;

					if (valor != null && valor != DBNull.Value)
						idWorkGroupEmployeeDaily = valor.ToString();
				}

				if (dgv.Columns.Contains("id_attendence"))
				{
					object valor = dgv.CurrentRow.Cells[
						"id_attendence"].Value;

					if (valor != null && valor != DBNull.Value)
						idAttendence = valor.ToString();
				}

				string filtro = ObtenerFiltroAsistencia(
					idAttendence,
					idWorkGroupEmployeeDaily);

				if (MessageBox.Show(
					"¿Desea eliminar el descuento seleccionado?",
					"Confirmar",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question) == DialogResult.No)
				{
					return;
				}

				string query = $@"
                    DELETE FROM [SisUvex].[dbo].[Nom_MiscellaneousIncome]
                    WHERE {filtro}
                      AND id_Deductions = '{SqlTexto(idDeductions)}'";

				ClsQuerysDB.ExecuteQuery(query);

				MessageBox.Show("Deducción eliminada correctamente.");

				if (!string.IsNullOrWhiteSpace(idWorkGroupEmployeeDaily))
				{
					clsIngresos.ObtenerEmpleadosCampoDia();
				}
				else
				{
					clsIngresos.ObtenerAsistenciaEmpaqueDia();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Error al eliminar la deducción:\n" + ex.Message);
			}
		}
	}
}
