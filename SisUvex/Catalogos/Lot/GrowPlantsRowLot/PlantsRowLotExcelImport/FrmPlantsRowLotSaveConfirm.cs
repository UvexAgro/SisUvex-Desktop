using SisUvex.Nomina.Asistencia_AS;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SisUvex.Catalogos.Lot.GrowPlantsRowLot.PlantsRowLotExcelImport
{
    public partial class FrmPlantsRowLotSaveConfirm : Form
    {
        private static readonly Color ColorDiffPositive = Color.FromArgb(22, 101, 52);
        private static readonly Color ColorDiffNegative = Color.FromArgb(185, 28, 28);
        private static readonly Color ColorDiffZero = Color.FromArgb(100, 116, 139);
        private static CultureInfo CultureEs => CultureInfo.GetCultureInfo("es-MX");

        public SaveConfirmAction SelectedAction { get; private set; } = SaveConfirmAction.Cancel;

        public FrmPlantsRowLotSaveConfirm()
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                AntdTheme.Apply();

            InitializeComponent();
        }

        public void Configure(
            string lotDisplay,
            int newCount,
            string newRanges,
            PlantTotalsSummary newTotals,
            int modifyCount,
            string modifyRanges,
            PlantTotalsSummary modifyOldTotals,
            PlantTotalsSummary modifyNewTotals)
        {
            bool hasNew = newCount > 0;
            bool hasModify = modifyCount > 0;

            lblLotName.Text = string.IsNullOrWhiteSpace(lotDisplay) ? "-" : lotDisplay;
            toolTip.SetToolTip(lblLotName, lblLotName.Text);

            if (hasNew)
            {
                string newInfo = $"Surcos: {newCount.ToString("N0", CultureEs)}   |   Rangos: {newRanges}";
                lblNewSurcosInfo.Text = newInfo;
                toolTip.SetToolTip(lblNewSurcosInfo, newInfo);

                dgvNew.Rows.Clear();
                dgvNew.Rows.Add("Objetivo", newTotals.Objetivo.ToString("N0", CultureEs));
                dgvNew.Rows.Add("Reales", newTotals.Reales.ToString("N0", CultureEs));
                dgvNew.Rows.Add("Fallas", newTotals.Fallas.ToString("N0", CultureEs));
                dgvNew.Rows.Add("Formación", newTotals.Formacion.ToString("N0", CultureEs));
            }

            if (hasModify)
            {
                string modInfo = $"Surcos: {modifyCount.ToString("N0", CultureEs)}   |   Rangos: {modifyRanges}";
                lblModifySurcosInfo.Text = modInfo;
                toolTip.SetToolTip(lblModifySurcosInfo, modInfo);

                dgvModify.Rows.Clear();
                AddModifyRow("Objetivo", modifyOldTotals.Objetivo, modifyNewTotals.Objetivo);
                AddModifyRow("Reales", modifyOldTotals.Reales, modifyNewTotals.Reales);
                AddModifyRow("Fallas", modifyOldTotals.Fallas, modifyNewTotals.Fallas);
                AddModifyRow("Formación", modifyOldTotals.Formacion, modifyNewTotals.Formacion);
            }

            pnlNewSection.Visible = hasNew;
            pnlModifySection.Visible = hasModify;

            int gap = LogicalToDeviceUnits(8);
            int bottomMargin = LogicalToDeviceUnits(12);
            int nextTop = pnlNewSection.Top;

            if (hasNew)
            {
                pnlNewSection.Top = nextTop;
                nextTop = pnlNewSection.Bottom + gap;
            }

            if (hasModify)
            {
                pnlModifySection.Top = nextTop;
                nextTop = pnlModifySection.Bottom + gap;
            }

            pnlActions.Top = nextTop;

            if (hasNew && hasModify)
            {
                lblQuestion.Text = "¿Cómo deseas guardar?";
                btnInsertOnly.Visible = true;
                btnConfirm.Text = "Añadir y modificar";
                btnConfirm.Left = pnlActions.Width - btnConfirm.Width;
                btnInsertOnly.Left = btnConfirm.Left - gap - btnInsertOnly.Width;
                btnCancel.Left = btnInsertOnly.Left - gap - btnCancel.Width;
            }
            else if (hasNew)
            {
                lblQuestion.Text = "¿Deseas guardar los surcos nuevos?";
                btnInsertOnly.Visible = false;
                btnConfirm.Text = "Guardar nuevos";
                btnConfirm.Left = pnlActions.Width - btnConfirm.Width;
                btnCancel.Left = btnConfirm.Left - gap - btnCancel.Width;
            }
            else
            {
                lblQuestion.Text = "¿Deseas modificar los surcos existentes?";
                btnInsertOnly.Visible = false;
                btnConfirm.Text = "Modificar existentes";
                btnConfirm.Left = pnlActions.Width - btnConfirm.Width;
                btnCancel.Left = btnConfirm.Left - gap - btnCancel.Width;
            }

            lblQuestion.Width = Math.Max(LogicalToDeviceUnits(120), btnCancel.Left - LogicalToDeviceUnits(10));
            ClientSize = new Size(ClientSize.Width, pnlActions.Bottom + bottomMargin);
        }

        private void AddModifyRow(string description, long oldVal, long newVal)
        {
            long diff = newVal - oldVal;
            string diffText = diff > 0
                ? "+" + diff.ToString("N0", CultureEs)
                : diff.ToString("N0", CultureEs);

            int rowIndex = dgvModify.Rows.Add(
                description,
                oldVal.ToString("N0", CultureEs),
                newVal.ToString("N0", CultureEs),
                diffText);

            Color diffColor = diff > 0
                ? ColorDiffPositive
                : diff < 0
                    ? ColorDiffNegative
                    : ColorDiffZero;

            DataGridViewCell diffCell = dgvModify.Rows[rowIndex].Cells[3];
            diffCell.Style.ForeColor = diffColor;
            diffCell.Style.SelectionForeColor = diffColor;
        }

        private void FrmPlantsRowLotSaveConfirm_Shown(object? sender, EventArgs e)
        {
            dgvNew.ClearSelection();
            dgvModify.ClearSelection();
        }

        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            SelectedAction = SaveConfirmAction.SaveAll;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnInsertOnly_Click(object? sender, EventArgs e)
        {
            SelectedAction = SaveConfirmAction.InsertOnly;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            SelectedAction = SaveConfirmAction.Cancel;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                SelectedAction = SaveConfirmAction.Cancel;
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    public enum SaveConfirmAction
    {
        Cancel,
        InsertOnly,
        SaveAll,
    }

    public readonly record struct PlantTotalsSummary(long Objetivo, long Reales, long Fallas, long Formacion);
}
