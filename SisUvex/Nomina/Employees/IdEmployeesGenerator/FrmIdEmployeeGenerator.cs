using SisUvex.Configuracion.Parameters;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SisUvex.Nomina.Employees.IdEmployeesGenerator
{
    public partial class FrmIdEmployeeGenerator : Form
    {
        private const string ParamIdLastEmployee = "022";
        private const string ParamTypeLastEmployee = "01";

        private readonly ClsIdEmployeeGenerator _cls = new ClsIdEmployeeGenerator();
        private readonly ClsIdEmployeeGeneratorReport _report = new ClsIdEmployeeGeneratorReport();

        public FrmIdEmployeeGenerator()
        {
            InitializeComponent();
        }

        private void FrmIdEmployeeGenerator_Load(object sender, EventArgs e)
        {
            string lastId = ClsParameters.GetParameterValue(ParamIdLastEmployee, ParamTypeLastEmployee)?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(lastId))
                lastId = _cls.LastIdEmployee();

            txbIdEmployee.Text = _cls.GetNextEmployeeId(lastId);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadAvailableIds();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExecuteReportAction(() => _report.ExportToExcel(GetReportRowsFromGrid(), this));
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ExecuteReportAction(() => _report.ExportToPdf(GetReportRowsFromGrid(), this));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExecuteReportAction(() => _report.PrintReport(GetReportRowsFromGrid(), this));
        }

        private void txbIdEmployee_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar) && !char.IsAsciiLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private List<ClsIdEmployeeGeneratorReport.AvailableIdRow> GetReportRowsFromGrid()
        {
            var rows = new List<ClsIdEmployeeGeneratorReport.AvailableIdRow>(dgvReport.Rows.Count);

            foreach (DataGridViewRow gridRow in dgvReport.Rows)
            {
                if (gridRow.IsNewRow)
                    continue;

                string code = gridRow.Cells["Id"].Value?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(code))
                    continue;

                int number = int.TryParse(gridRow.Cells["Number"].Value?.ToString(), out int parsedNumber)
                    ? parsedNumber
                    : rows.Count + 1;

                rows.Add(new ClsIdEmployeeGeneratorReport.AvailableIdRow(number, code));
            }

            return rows;
        }

        private void ExecuteReportAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Ocurrió un error al procesar el documento:\n\n{ex.Message}",
                    "Generar códigos de empleados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAvailableIds()
        {
            string idEmployeeBegin = txbIdEmployee.Text.Trim();
            int cantIdGenerate = (int)nudCant.Value;

            if (string.IsNullOrEmpty(idEmployeeBegin))
            {
                MessageBox.Show("Ingresa un código de empleado inicial válido.", "Generar códigos de empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbIdEmployee.Focus();
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                List<string> availableIds = _cls.ListGenerateIdAvailable(idEmployeeBegin, cantIdGenerate);

                dgvReport.SuspendLayout();
                try
                {
                    dgvReport.Rows.Clear();

                    if (availableIds.Count > 0)
                    {
                        var rows = new DataGridViewRow[availableIds.Count];
                        for (int i = 0; i < availableIds.Count; i++)
                        {
                            var row = new DataGridViewRow();
                            row.CreateCells(dgvReport, i + 1, availableIds[i]);
                            rows[i] = row;
                        }

                        dgvReport.Rows.AddRange(rows);
                    }
                }
                finally
                {
                    dgvReport.ResumeLayout();
                }

                if (availableIds.Count > 0)
                {
                    string lastShownId = availableIds[availableIds.Count - 1];
                    if (ClsIdEmployeeGenerator.IsInternalEmployeeId(lastShownId))
                    {
                        ClsParameters.UpdateParameterValue(ParamIdLastEmployee, ParamTypeLastEmployee, lastShownId);
                    }
                }

                if (availableIds.Count == 0)
                {
                    MessageBox.Show("No se encontraron códigos de empleado disponibles a partir del código indicado.", "Generar códigos de empleados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (availableIds.Count < cantIdGenerate)
                {
                    MessageBox.Show($"Solo se encontraron {availableIds.Count} de los {cantIdGenerate} códigos solicitados antes de alcanzar el límite máximo de 6 caracteres.", "Generar códigos de empleados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Generar códigos de empleados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbIdEmployee.Focus();
                txbIdEmployee.SelectAll();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
