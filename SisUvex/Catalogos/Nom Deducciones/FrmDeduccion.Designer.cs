namespace SisUvex.Catalogos.Nom_Deducciones
{
	partial class FrmDeduccion
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDeduccion));
			dgvCatalog = new DataGridView();
			panel5 = new Panel();
			pictureBox9 = new PictureBox();
			label5 = new Label();
			label4 = new Label();
			btnAceptar = new Button();
			btnModificar = new Button();
			btnEliminar = new Button();
			((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
			panel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
			SuspendLayout();
			// 
			// dgvCatalog
			// 
			dgvCatalog.AllowUserToAddRows = false;
			dgvCatalog.AllowUserToDeleteRows = false;
			dgvCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			dgvCatalog.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			dgvCatalog.BackgroundColor = SystemColors.ControlLightLight;
			dgvCatalog.BorderStyle = BorderStyle.Fixed3D;
			dgvCatalog.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle1.BackColor = SystemColors.Control;
			dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
			dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			dgvCatalog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			dgvCatalog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dgvCatalog.EnableHeadersVisualStyles = false;
			dgvCatalog.ImeMode = ImeMode.NoControl;
			dgvCatalog.Location = new Point(5, 172);
			dgvCatalog.Name = "dgvCatalog";
			dgvCatalog.ReadOnly = true;
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = SystemColors.Control;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
			dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
			dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
			dgvCatalog.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
			dgvCatalog.RowHeadersVisible = false;
			dgvCatalog.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
			dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvCatalog.Size = new Size(857, 939);
			dgvCatalog.TabIndex = 14;
			// 
			// panel5
			// 
			panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panel5.BackColor = Color.FromArgb(35, 103, 149);
			panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
			panel5.BackgroundImageLayout = ImageLayout.Stretch;
			panel5.Controls.Add(pictureBox9);
			panel5.Controls.Add(label5);
			panel5.Controls.Add(label4);
			panel5.Location = new Point(1, 2);
			panel5.Name = "panel5";
			panel5.Size = new Size(1414, 118);
			panel5.TabIndex = 15;
			// 
			// pictureBox9
			// 
			pictureBox9.BackColor = Color.Transparent;
			pictureBox9.BackgroundImage = (Image)resources.GetObject("pictureBox9.BackgroundImage");
			pictureBox9.BackgroundImageLayout = ImageLayout.Zoom;
			pictureBox9.Location = new Point(4, 11);
			pictureBox9.Name = "pictureBox9";
			pictureBox9.Size = new Size(97, 90);
			pictureBox9.TabIndex = 9;
			pictureBox9.TabStop = false;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.BackColor = Color.Transparent;
			label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label5.ForeColor = Color.White;
			label5.Location = new Point(117, 66);
			label5.Name = "label5";
			label5.Size = new Size(294, 20);
			label5.TabIndex = 8;
			label5.Text = "Gestión y mantenimiento de deducciones.";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.White;
			label4.Location = new Point(105, 12);
			label4.Name = "label4";
			label4.Size = new Size(343, 45);
			label4.TabIndex = 8;
			label4.Text = "Catalago Deducciones";
			// 
			// btnAceptar
			// 
			btnAceptar.Image = (Image)resources.GetObject("btnAceptar.Image");
			btnAceptar.ImageAlign = ContentAlignment.MiddleLeft;
			btnAceptar.Location = new Point(5, 126);
			btnAceptar.Name = "btnAceptar";
			btnAceptar.Padding = new Padding(5, 0, 10, 0);
			btnAceptar.Size = new Size(109, 40);
			btnAceptar.TabIndex = 109;
			btnAceptar.Text = "Agregar";
			btnAceptar.TextAlign = ContentAlignment.MiddleRight;
			btnAceptar.UseVisualStyleBackColor = true;
			btnAceptar.Click += btnAceptar_Click;
			// 
			// btnModificar
			// 
			btnModificar.Image = (Image)resources.GetObject("btnModificar.Image");
			btnModificar.ImageAlign = ContentAlignment.MiddleLeft;
			btnModificar.Location = new Point(134, 126);
			btnModificar.Name = "btnModificar";
			btnModificar.Padding = new Padding(5, 0, 10, 0);
			btnModificar.Size = new Size(109, 40);
			btnModificar.TabIndex = 110;
			btnModificar.Text = "Modificar";
			btnModificar.TextAlign = ContentAlignment.MiddleRight;
			btnModificar.UseVisualStyleBackColor = true;
			btnModificar.Click += btnModificar_Click;
			// 
			// btnEliminar
			// 
			btnEliminar.Image = (Image)resources.GetObject("btnEliminar.Image");
			btnEliminar.ImageAlign = ContentAlignment.MiddleLeft;
			btnEliminar.Location = new Point(260, 126);
			btnEliminar.Name = "btnEliminar";
			btnEliminar.Padding = new Padding(5, 0, 10, 0);
			btnEliminar.Size = new Size(109, 40);
			btnEliminar.TabIndex = 111;
			btnEliminar.Text = "Eliminar";
			btnEliminar.TextAlign = ContentAlignment.MiddleRight;
			btnEliminar.UseVisualStyleBackColor = true;
			btnEliminar.Click += btnEliminar_Click;
			// 
			// FrmDeduccion
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1418, 1123);
			Controls.Add(btnEliminar);
			Controls.Add(btnModificar);
			Controls.Add(btnAceptar);
			Controls.Add(panel5);
			Controls.Add(dgvCatalog);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmDeduccion";
			Text = "Catalago de Deducciones";
			Load += FrmDeduccion_Load;
			((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
			panel5.ResumeLayout(false);
			panel5.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
			ResumeLayout(false);
		}

		#endregion
		public DataGridView dgvCatalog;
		private Panel panel5;
		private PictureBox pictureBox9;
		private Label label5;
		private Label label4;
		private Button btnCancel;
		private Button button1;
		private Button button2;
		public Button btnAceptar;
		public Button btnModificar;
		public Button btnEliminar;
	}
}