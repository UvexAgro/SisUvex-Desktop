using SisUvex.Catalogos.Metods.ComboBoxes;
using SisUvex.Catalogos.Metods.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SisUvex.Archivo.WorkPlan
{
    internal partial class FrmWorkPlanAdd : Form
    {
        public ClsWorkPlan cls;
        public bool IsAddModify = true, AddIsUpdate = false;
        public string? idModify;
        public readonly FormMode _mode;
        public string? idClone;
        public FrmWorkPlanAdd(FormMode mode)
        {
            InitializeComponent();

            _mode = mode;
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            cls.btnAcceptAddModify();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmWorkPlanAdd_Load(object sender, EventArgs e)
        {
            cls ??= new();
            cls._frmAdd ??= this;
            cls.BeginFormAdd();
        }

        private void btnIdGTINSelect_Click(object sender, EventArgs e)
        {
            cls.SelectGTIN();
        }

        private void dgvGTIN_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgvGTIN.HitTest(e.X, e.Y).RowIndex < 0)
                return;

            cls.SelectGTIN();
        }
    }
}
