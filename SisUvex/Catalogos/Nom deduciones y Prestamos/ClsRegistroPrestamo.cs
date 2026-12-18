using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	internal class ClsRegistroPrestamo
	{
		public FrmRegistroAbono frmRA;
		public void GuardarAbono()
		{
			if (string.IsNullOrWhiteSpace(frmRA.txbId.Text))
			{
				MessageBox.Show("No se ha seleccionado un préstamo.");
				return;
			}

			if (frmRA.nudAbono.Value <= 0)
			{
				MessageBox.Show("Ingresa un importe válido.");
				return;
			}

			if (frmRA.chkCondonado.Checked &&
				string.IsNullOrWhiteSpace(frmRA.txbCondonador.Text))
			{
				MessageBox.Show("Ingresa el nombre del condonador.");
				frmRA.txbCondonador.Focus();
				return;
			}

			SQLControl sql = new SQLControl();

			try
			{
				sql.OpenConectionWrite();

				string query = @"
            INSERT INTO SisUvex.dbo.Nom_deduccion_abonoprestamo
            (
                id_abonoprestamo,
                id_deduccionprestamo,
                n_importeabonoprestamo,
                c_esPrestamoCondonado,
                v_condonador,
                userCreate,
                dCreate,
                userUpdate,
                dUpdate
            )
            VALUES
            (
                @idAbono,
                @idPrestamo,
                @importe,
                @condonado,
                @condonador,
                @usuario,
                GETDATE(),
                @usuario,
                GETDATE()
            );";

				using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
				{
					cmd.Parameters.AddWithValue(
						"@idAbono", GenerarIdAbono(sql));

					cmd.Parameters.AddWithValue(
						"@idPrestamo", frmRA.txbId.Text.Trim());

					cmd.Parameters.AddWithValue(
						"@importe", frmRA.nudAbono.Value);

					cmd.Parameters.AddWithValue(
						"@condonado", frmRA.chkCondonado.Checked ? "1" : "0");

					cmd.Parameters.AddWithValue(
						"@condonador",
						string.IsNullOrWhiteSpace(frmRA.txbCondonador.Text)
							? (object)DBNull.Value
							: frmRA.txbCondonador.Text.Trim());

					// Cambiar por el usuario de sesión de SisUvex
					cmd.Parameters.AddWithValue(
						"@usuario", Environment.UserName);

					cmd.ExecuteNonQuery();
				}

				MessageBox.Show(
					"Registro guardado correctamente.",
					"Abono",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				frmRA.DialogResult = DialogResult.OK;
				frmRA.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al guardar el registro: " + ex.Message);
			}
			finally
			{
				sql.CloseConectionWrite();
			}
		}
		private string GenerarIdAbono(SQLControl sql)
		{
			string query = @"
        SELECT RIGHT(
            '0000000000' +
            CAST(
                ISNULL(MAX(TRY_CONVERT(BIGINT, id_abonoprestamo)), 0) + 1
                AS VARCHAR(10)
            ), 10)
        FROM SisUvex.dbo.Nom_deduccion_abonoprestamo;";

			using (SqlCommand cmd = new SqlCommand(query, sql.cnn))
			{
				return cmd.ExecuteScalar()?.ToString() ?? "0000000001";
			}
		}
	}
}
