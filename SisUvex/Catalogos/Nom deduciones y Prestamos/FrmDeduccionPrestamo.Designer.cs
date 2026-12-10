namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	partial class FrmDeduccionPrestamo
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDeduccionPrestamo));
			panel5 = new Panel();
			pictureBox9 = new PictureBox();
			label5 = new Label();
			label4 = new Label();
			groupBox1 = new GroupBox();
			cbActivo = new CheckBox();
			txbMotivo = new TextBox();
			label10 = new Label();
			label9 = new Label();
			this.txbCondonado = new TextBox();
			this.txbPeriodico = new TextBox();
			label7 = new Label();
			label1 = new Label();
			label3 = new Label();
			cboAutorizo = new ComboBox();
			txbActual = new TextBox();
			txbInicial = new TextBox();
			label2 = new Label();
			dtpFechaAplicacion = new DateTimePicker();
			txbNombre = new TextBox();
			btnBuscar = new Button();
			txbCodigo = new TextBox();
			label11 = new Label();
			label8 = new Label();
			label20 = new Label();
			cboTipoDeducion = new ComboBox();
			label6 = new Label();
			btnAgregar = new Button();
			button1 = new Button();
			panel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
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
			panel5.Size = new Size(678, 118);
			panel5.TabIndex = 16;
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
			label5.Size = new Size(488, 20);
			label5.TabIndex = 8;
			label5.Text = "Captura los datos del préstamo y define sus condiciones de descuento.";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.White;
			label4.Location = new Point(105, 12);
			label4.Name = "label4";
			label4.Size = new Size(271, 45);
			label4.TabIndex = 8;
			label4.Text = "Agregar Pestamo";
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(cbActivo);
			groupBox1.Controls.Add(txbMotivo);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(label9);
			groupBox1.Controls.Add(this.txbCondonado);
			groupBox1.Controls.Add(this.txbPeriodico);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(cboAutorizo);
			groupBox1.Controls.Add(txbActual);
			groupBox1.Controls.Add(txbInicial);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(dtpFechaAplicacion);
			groupBox1.Controls.Add(txbNombre);
			groupBox1.Controls.Add(btnBuscar);
			groupBox1.Controls.Add(txbCodigo);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(label20);
			groupBox1.Controls.Add(cboTipoDeducion);
			groupBox1.Controls.Add(label6);
			groupBox1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			groupBox1.ForeColor = Color.FromArgb(31, 95, 145);
			groupBox1.Location = new Point(5, 126);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(664, 486);
			groupBox1.TabIndex = 20;
			groupBox1.TabStop = false;
			groupBox1.Text = "Datos del Prestamo";
			// 
			// cbActivo
			// 
			cbActivo.AutoSize = true;
			cbActivo.Location = new Point(154, 232);
			cbActivo.Name = "cbActivo";
			cbActivo.Size = new Size(15, 14);
			cbActivo.TabIndex = 78;
			cbActivo.UseVisualStyleBackColor = true;
			// 
			// txbMotivo
			// 
			txbMotivo.Location = new Point(154, 310);
			txbMotivo.Multiline = true;
			txbMotivo.Name = "txbMotivo";
			txbMotivo.Size = new Size(484, 146);
			txbMotivo.TabIndex = 77;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label10.ForeColor = Color.FromArgb(31, 95, 145);
			label10.Location = new Point(81, 310);
			label10.Name = "label10";
			label10.Size = new Size(58, 17);
			label10.TabIndex = 75;
			label10.Text = "Motivo :";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label9.ForeColor = Color.FromArgb(31, 95, 145);
			label9.Location = new Point(72, 269);
			label9.Name = "label9";
			label9.Size = new Size(67, 17);
			label9.TabIndex = 74;
			label9.Text = "Autorizo :";
			// 
			// txbCondonado
			// 
			this.txbCondonado.Location = new Point(500, 186);
			this.txbCondonado.Name = "txbCondonado";
			this.txbCondonado.Size = new Size(100, 27);
			this.txbCondonado.TabIndex = 73;
			// 
			// txbPeriodico
			// 
			this.txbPeriodico.Location = new Point(500, 148);
			this.txbPeriodico.Name = "txbPeriodico";
			this.txbPeriodico.Size = new Size(100, 27);
			this.txbPeriodico.TabIndex = 72;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.ForeColor = Color.FromArgb(31, 95, 145);
			label7.Location = new Point(355, 196);
			label7.Name = "label7";
			label7.Size = new Size(139, 17);
			label7.TabIndex = 71;
			label7.Text = "Importe Condonado :";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.FromArgb(31, 95, 145);
			label1.Location = new Point(86, 229);
			label1.Name = "label1";
			label1.Size = new Size(53, 17);
			label1.TabIndex = 58;
			label1.Text = "Activo :";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label3.ForeColor = Color.FromArgb(31, 95, 145);
			label3.Location = new Point(370, 158);
			label3.Name = "label3";
			label3.Size = new Size(124, 17);
			label3.TabIndex = 70;
			label3.Text = "Importe Periodico :";
			// 
			// cboAutorizo
			// 
			cboAutorizo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cboAutorizo.FormattingEnabled = true;
			cboAutorizo.Location = new Point(154, 261);
			cboAutorizo.Name = "cboAutorizo";
			cboAutorizo.Size = new Size(135, 25);
			cboAutorizo.TabIndex = 55;
			// 
			// txbActual
			// 
			txbActual.Location = new Point(154, 186);
			txbActual.Name = "txbActual";
			txbActual.Size = new Size(100, 27);
			txbActual.TabIndex = 69;
			// 
			// txbInicial
			// 
			txbInicial.Location = new Point(154, 148);
			txbInicial.Name = "txbInicial";
			txbInicial.Size = new Size(100, 27);
			txbInicial.TabIndex = 68;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.FromArgb(31, 95, 145);
			label2.Location = new Point(49, 196);
			label2.Name = "label2";
			label2.Size = new Size(90, 17);
			label2.TabIndex = 67;
			label2.Text = "Saldo Actual :";
			// 
			// dtpFechaAplicacion
			// 
			dtpFechaAplicacion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			dtpFechaAplicacion.Format = DateTimePickerFormat.Custom;
			dtpFechaAplicacion.Location = new Point(154, 108);
			dtpFechaAplicacion.Name = "dtpFechaAplicacion";
			dtpFechaAplicacion.Size = new Size(189, 25);
			dtpFechaAplicacion.TabIndex = 66;
			// 
			// txbNombre
			// 
			txbNombre.Location = new Point(294, 38);
			txbNombre.Name = "txbNombre";
			txbNombre.Size = new Size(344, 27);
			txbNombre.TabIndex = 65;
			// 
			// btnBuscar
			// 
			btnBuscar.BackgroundImageLayout = ImageLayout.Stretch;
			btnBuscar.Font = new Font("Segoe UI", 14F);
			btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
			btnBuscar.Location = new Point(260, 39);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(28, 27);
			btnBuscar.TabIndex = 64;
			btnBuscar.TextAlign = ContentAlignment.MiddleRight;
			btnBuscar.UseVisualStyleBackColor = true;
			// 
			// txbCodigo
			// 
			txbCodigo.Location = new Point(154, 39);
			txbCodigo.Name = "txbCodigo";
			txbCodigo.Size = new Size(100, 27);
			txbCodigo.TabIndex = 63;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.FromArgb(31, 95, 145);
			label11.Location = new Point(53, 158);
			label11.Name = "label11";
			label11.Size = new Size(86, 17);
			label11.TabIndex = 60;
			label11.Text = "Saldo Inicial :";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.ForeColor = Color.FromArgb(31, 95, 145);
			label8.Location = new Point(64, 49);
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
			label20.Location = new Point(12, 83);
			label20.Name = "label20";
			label20.Size = new Size(127, 17);
			label20.TabIndex = 54;
			label20.Text = "Tipo de Deduccion :";
			// 
			// cboTipoDeducion
			// 
			cboTipoDeducion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cboTipoDeducion.FormattingEnabled = true;
			cboTipoDeducion.Location = new Point(154, 75);
			cboTipoDeducion.Name = "cboTipoDeducion";
			cboTipoDeducion.Size = new Size(189, 25);
			cboTipoDeducion.TabIndex = 59;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label6.ForeColor = Color.FromArgb(31, 95, 145);
			label6.Location = new Point(5, 116);
			label6.Name = "label6";
			label6.Size = new Size(134, 17);
			label6.TabIndex = 56;
			label6.Text = "Fecha de Aplicacion :";
			// 
			// btnAgregar
			// 
			btnAgregar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnAgregar.ForeColor = Color.FromArgb(31, 95, 145);
			btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
			btnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
			btnAgregar.Location = new Point(363, 615);
			btnAgregar.Name = "btnAgregar";
			btnAgregar.Padding = new Padding(12, 0, 12, 0);
			btnAgregar.Size = new Size(133, 41);
			btnAgregar.TabIndex = 21;
			btnAgregar.Text = "Guardar";
			btnAgregar.TextAlign = ContentAlignment.MiddleRight;
			btnAgregar.UseVisualStyleBackColor = true;
			// 
			// button1
			// 
			button1.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			button1.ForeColor = Color.FromArgb(31, 95, 145);
			button1.Image = (Image)resources.GetObject("button1.Image");
			button1.ImageAlign = ContentAlignment.MiddleLeft;
			button1.Location = new Point(533, 615);
			button1.Name = "button1";
			button1.Padding = new Padding(12, 0, 12, 0);
			button1.Size = new Size(133, 41);
			button1.TabIndex = 22;
			button1.Text = "Cancelar";
			button1.TextAlign = ContentAlignment.MiddleRight;
			button1.UseVisualStyleBackColor = true;
			// 
			// FrmDeduccionPrestamo
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(244, 247, 251);
			ClientSize = new Size(681, 666);
			Controls.Add(button1);
			Controls.Add(btnAgregar);
			Controls.Add(groupBox1);
			Controls.Add(panel5);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmDeduccionPrestamo";
			Text = "Prestamo";
			Load += FrmDeduccionPrestamo_Load;
			panel5.ResumeLayout(false);
			panel5.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel5;
		private PictureBox pictureBox9;
		private Label label5;
		private Label label4;
		private GroupBox groupBox1;
		public ComboBox cboAutorizo;
		private Label label20;
		private Label label6;
		public ComboBox cboTipoDeducion;
		private Label label1;
		private Label label11;
		private TextBox txbNombre;
		public Button btnBuscar;
		public TextBox txbCodigo;
		private Label label8;
		public TextBox txbActual;
		public TextBox txbInicial;
		private Label label2;
		private DateTimePicker dtpFechaAplicacion;
		public TextBox textBox2;
		public TextBox textBox1;
		private Label label7;
		private Label label3;
		private Label label10;
		private Label label9;
		private CheckBox cbActivo;
		private TextBox txbMotivo;
		public Button btnAgregar;
		public Button button1;
		public TextBox txbCondonado;
		public TextBox txbPeriodico;
	}
}