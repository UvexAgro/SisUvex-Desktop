namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	partial class FrmRegistroContinuo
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistroContinuo));
			groupBox1 = new GroupBox();
			nud = new NumericUpDown();
			txbObservaciones = new TextBox();
			label10 = new Label();
			txbImporte = new TextBox();
			txbNombre = new TextBox();
			btnBuscar = new Button();
			txbCodigo = new TextBox();
			label11 = new Label();
			label8 = new Label();
			label20 = new Label();
			label6 = new Label();
			panel5 = new Panel();
			pictureBox9 = new PictureBox();
			label5 = new Label();
			label4 = new Label();
			cboTipoDeduccion = new ComboBox();
			button1 = new Button();
			btnAgregar = new Button();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)nud).BeginInit();
			panel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(cboTipoDeduccion);
			groupBox1.Controls.Add(nud);
			groupBox1.Controls.Add(txbObservaciones);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(txbImporte);
			groupBox1.Controls.Add(txbNombre);
			groupBox1.Controls.Add(btnBuscar);
			groupBox1.Controls.Add(txbCodigo);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(label20);
			groupBox1.Controls.Add(label6);
			groupBox1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			groupBox1.ForeColor = Color.FromArgb(31, 95, 145);
			groupBox1.Location = new Point(2, 126);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(664, 360);
			groupBox1.TabIndex = 28;
			groupBox1.TabStop = false;
			groupBox1.Text = "Datos del Registo";
			// 
			// nud
			// 
			nud.DecimalPlaces = 2;
			nud.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nud.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nud.Location = new Point(165, 150);
			nud.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nud.Name = "nud";
			nud.Size = new Size(100, 25);
			nud.TabIndex = 82;
			// 
			// txbObservaciones
			// 
			txbObservaciones.Location = new Point(165, 207);
			txbObservaciones.Multiline = true;
			txbObservaciones.Name = "txbObservaciones";
			txbObservaciones.Size = new Size(484, 129);
			txbObservaciones.TabIndex = 77;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label10.ForeColor = Color.FromArgb(31, 95, 145);
			label10.Location = new Point(39, 207);
			label10.Name = "label10";
			label10.Size = new Size(104, 17);
			label10.TabIndex = 75;
			label10.Text = "Observaciones :";
			// 
			// txbImporte
			// 
			txbImporte.Location = new Point(165, 34);
			txbImporte.Name = "txbImporte";
			txbImporte.Size = new Size(100, 27);
			txbImporte.TabIndex = 68;
			// 
			// txbNombre
			// 
			txbNombre.Location = new Point(304, 70);
			txbNombre.Name = "txbNombre";
			txbNombre.Size = new Size(344, 27);
			txbNombre.TabIndex = 65;
			// 
			// btnBuscar
			// 
			btnBuscar.BackgroundImageLayout = ImageLayout.Stretch;
			btnBuscar.Font = new Font("Segoe UI", 14F);
			btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
			btnBuscar.Location = new Point(270, 70);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(28, 27);
			btnBuscar.TabIndex = 64;
			btnBuscar.TextAlign = ContentAlignment.MiddleRight;
			btnBuscar.UseVisualStyleBackColor = true;
			// 
			// txbCodigo
			// 
			txbCodigo.Location = new Point(165, 70);
			txbCodigo.Name = "txbCodigo";
			txbCodigo.Size = new Size(100, 27);
			txbCodigo.TabIndex = 63;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.FromArgb(31, 95, 145);
			label11.Location = new Point(6, 44);
			label11.Name = "label11";
			label11.Size = new Size(137, 17);
			label11.TabIndex = 60;
			label11.Text = "Deduccion Continua :";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.ForeColor = Color.FromArgb(31, 95, 145);
			label8.Location = new Point(68, 80);
			label8.Name = "label8";
			label8.Size = new Size(75, 17);
			label8.TabIndex = 62;
			label8.Text = "Empleado :";
			// 
			// label20
			// 
			label20.AutoSize = true;
			label20.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label20.ForeColor = Color.FromArgb(31, 95, 145);
			label20.Location = new Point(16, 117);
			label20.Name = "label20";
			label20.Size = new Size(127, 17);
			label20.TabIndex = 54;
			label20.Text = "Tipo de Deduccion :";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label6.ForeColor = Color.FromArgb(31, 95, 145);
			label6.Location = new Point(12, 158);
			label6.Name = "label6";
			label6.Size = new Size(131, 17);
			label6.TabIndex = 56;
			label6.Text = "Importe del Abono :";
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
			panel5.Location = new Point(2, 2);
			panel5.Name = "panel5";
			panel5.Size = new Size(662, 118);
			panel5.TabIndex = 29;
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
			label5.Location = new Point(130, 66);
			label5.Name = "label5";
			label5.Size = new Size(499, 40);
			label5.TabIndex = 8;
			label5.Text = "Registra los descuentos aplicados al empleado y actualiza el saldo de su \r\ndeducción continua.";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.White;
			label4.Location = new Point(117, 21);
			label4.Name = "label4";
			label4.Size = new Size(458, 45);
			label4.TabIndex = 8;
			label4.Text = "Registrar Descuento Continuo";
			// 
			// cboTipoDeduccion
			// 
			cboTipoDeduccion.FormattingEnabled = true;
			cboTipoDeduccion.Location = new Point(165, 112);
			cboTipoDeduccion.Name = "cboTipoDeduccion";
			cboTipoDeduccion.Size = new Size(235, 27);
			cboTipoDeduccion.TabIndex = 83;
			// 
			// button1
			// 
			button1.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			button1.ForeColor = Color.FromArgb(31, 95, 145);
			button1.Image = (Image)resources.GetObject("button1.Image");
			button1.ImageAlign = ContentAlignment.MiddleLeft;
			button1.Location = new Point(533, 492);
			button1.Name = "button1";
			button1.Padding = new Padding(12, 0, 12, 0);
			button1.Size = new Size(133, 41);
			button1.TabIndex = 32;
			button1.Text = "Cancelar";
			button1.TextAlign = ContentAlignment.MiddleRight;
			button1.UseVisualStyleBackColor = true;
			// 
			// btnAgregar
			// 
			btnAgregar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnAgregar.ForeColor = Color.FromArgb(31, 95, 145);
			btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
			btnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
			btnAgregar.Location = new Point(363, 492);
			btnAgregar.Name = "btnAgregar";
			btnAgregar.Padding = new Padding(12, 0, 12, 0);
			btnAgregar.Size = new Size(133, 41);
			btnAgregar.TabIndex = 31;
			btnAgregar.Text = "Guardar";
			btnAgregar.TextAlign = ContentAlignment.MiddleRight;
			btnAgregar.UseVisualStyleBackColor = true;
			// 
			// FrmRegistroContinuo
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(673, 545);
			Controls.Add(button1);
			Controls.Add(btnAgregar);
			Controls.Add(panel5);
			Controls.Add(groupBox1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmRegistroContinuo";
			Text = "Registro de Descuento Continuo";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)nud).EndInit();
			panel5.ResumeLayout(false);
			panel5.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private NumericUpDown nud;
		private TextBox txbObservaciones;
		private Label label10;
		public TextBox txbImporte;
		private TextBox txbNombre;
		public Button btnBuscar;
		public TextBox txbCodigo;
		private Label label11;
		private Label label8;
		private Label label20;
		private Label label6;
		private Panel panel5;
		private PictureBox pictureBox9;
		private Label label5;
		private Label label4;
		private ComboBox cboTipoDeduccion;
		public Button button1;
		public Button btnAgregar;
	}
}