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
			lblSubtitulo = new Label();
			lblTitulo = new Label();
			groupBox1 = new GroupBox();
			txbId = new TextBox();
			label4 = new Label();
			nudCondonado = new NumericUpDown();
			nudPeriodico = new NumericUpDown();
			nudActual = new NumericUpDown();
			nudInicial = new NumericUpDown();
			txbAutorizo = new TextBox();
			chkActivo = new CheckBox();
			txbMotivo = new TextBox();
			label10 = new Label();
			label9 = new Label();
			label7 = new Label();
			label1 = new Label();
			label3 = new Label();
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
			btnCancelar = new Button();
			panel5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)nudCondonado).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudPeriodico).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudActual).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudInicial).BeginInit();
			SuspendLayout();
			// 
			// panel5
			// 
			panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panel5.BackColor = Color.FromArgb(35, 103, 149);
			panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
			panel5.BackgroundImageLayout = ImageLayout.Stretch;
			panel5.Controls.Add(pictureBox9);
			panel5.Controls.Add(lblSubtitulo);
			panel5.Controls.Add(lblTitulo);
			panel5.Location = new Point(1, 2);
			panel5.Name = "panel5";
			panel5.Size = new Size(670, 118);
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
			// lblSubtitulo
			// 
			lblSubtitulo.AutoSize = true;
			lblSubtitulo.BackColor = Color.Transparent;
			lblSubtitulo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblSubtitulo.ForeColor = Color.White;
			lblSubtitulo.Location = new Point(117, 66);
			lblSubtitulo.Name = "lblSubtitulo";
			lblSubtitulo.Size = new Size(488, 20);
			lblSubtitulo.TabIndex = 8;
			lblSubtitulo.Text = "Captura los datos del préstamo y define sus condiciones de descuento.";
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.BackColor = Color.Transparent;
			lblTitulo.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = Color.White;
			lblTitulo.Location = new Point(105, 12);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(271, 45);
			lblTitulo.TabIndex = 8;
			lblTitulo.Text = "Agregar Pestamo";
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(txbId);
			groupBox1.Controls.Add(label4);
			groupBox1.Controls.Add(nudCondonado);
			groupBox1.Controls.Add(nudPeriodico);
			groupBox1.Controls.Add(nudActual);
			groupBox1.Controls.Add(nudInicial);
			groupBox1.Controls.Add(txbAutorizo);
			groupBox1.Controls.Add(chkActivo);
			groupBox1.Controls.Add(txbMotivo);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(label9);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(label3);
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
			groupBox1.Location = new Point(7, 126);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(664, 519);
			groupBox1.TabIndex = 20;
			groupBox1.TabStop = false;
			groupBox1.Text = "Datos del Prestamo";
			// 
			// txbId
			// 
			txbId.Location = new Point(154, 40);
			txbId.MaxLength = 6;
			txbId.Name = "txbId";
			txbId.Size = new Size(134, 27);
			txbId.TabIndex = 88;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.FromArgb(31, 95, 145);
			label4.Location = new Point(112, 50);
			label4.Name = "label4";
			label4.Size = new Size(27, 17);
			label4.TabIndex = 87;
			label4.Text = "Id :";
			// 
			// nudCondonado
			// 
			nudCondonado.DecimalPlaces = 2;
			nudCondonado.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nudCondonado.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nudCondonado.Location = new Point(500, 224);
			nudCondonado.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nudCondonado.Name = "nudCondonado";
			nudCondonado.Size = new Size(100, 25);
			nudCondonado.TabIndex = 86;
			// 
			// nudPeriodico
			// 
			nudPeriodico.DecimalPlaces = 2;
			nudPeriodico.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nudPeriodico.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nudPeriodico.Location = new Point(500, 185);
			nudPeriodico.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nudPeriodico.Name = "nudPeriodico";
			nudPeriodico.Size = new Size(100, 25);
			nudPeriodico.TabIndex = 85;
			// 
			// nudActual
			// 
			nudActual.DecimalPlaces = 2;
			nudActual.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nudActual.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nudActual.Location = new Point(154, 224);
			nudActual.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nudActual.Name = "nudActual";
			nudActual.Size = new Size(100, 25);
			nudActual.TabIndex = 84;
			// 
			// nudInicial
			// 
			nudInicial.DecimalPlaces = 2;
			nudInicial.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nudInicial.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nudInicial.Location = new Point(154, 185);
			nudInicial.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nudInicial.Name = "nudInicial";
			nudInicial.Size = new Size(100, 25);
			nudInicial.TabIndex = 83;
			// 
			// txbAutorizo
			// 
			txbAutorizo.Location = new Point(154, 294);
			txbAutorizo.Name = "txbAutorizo";
			txbAutorizo.Size = new Size(484, 27);
			txbAutorizo.TabIndex = 79;
			// 
			// chkActivo
			// 
			chkActivo.AutoSize = true;
			chkActivo.Location = new Point(154, 267);
			chkActivo.Name = "chkActivo";
			chkActivo.Size = new Size(15, 14);
			chkActivo.TabIndex = 78;
			chkActivo.UseVisualStyleBackColor = true;
			// 
			// txbMotivo
			// 
			txbMotivo.Location = new Point(154, 345);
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
			label10.Location = new Point(81, 345);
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
			label9.Location = new Point(72, 304);
			label9.Name = "label9";
			label9.Size = new Size(67, 17);
			label9.TabIndex = 74;
			label9.Text = "Autorizo :";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.ForeColor = Color.FromArgb(31, 95, 145);
			label7.Location = new Point(355, 232);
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
			label1.Location = new Point(86, 264);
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
			label3.Location = new Point(370, 193);
			label3.Name = "label3";
			label3.Size = new Size(124, 17);
			label3.TabIndex = 70;
			label3.Text = "Importe Periodico :";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.FromArgb(31, 95, 145);
			label2.Location = new Point(49, 232);
			label2.Name = "label2";
			label2.Size = new Size(90, 17);
			label2.TabIndex = 67;
			label2.Text = "Saldo Actual :";
			// 
			// dtpFechaAplicacion
			// 
			dtpFechaAplicacion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			dtpFechaAplicacion.Format = DateTimePickerFormat.Custom;
			dtpFechaAplicacion.Location = new Point(154, 143);
			dtpFechaAplicacion.Name = "dtpFechaAplicacion";
			dtpFechaAplicacion.Size = new Size(189, 25);
			dtpFechaAplicacion.TabIndex = 66;
			// 
			// txbNombre
			// 
			txbNombre.Enabled = false;
			txbNombre.Location = new Point(294, 73);
			txbNombre.Name = "txbNombre";
			txbNombre.Size = new Size(344, 27);
			txbNombre.TabIndex = 65;
			// 
			// btnBuscar
			// 
			btnBuscar.BackgroundImageLayout = ImageLayout.Stretch;
			btnBuscar.Font = new Font("Segoe UI", 14F);
			btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
			btnBuscar.Location = new Point(260, 73);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(28, 27);
			btnBuscar.TabIndex = 64;
			btnBuscar.TextAlign = ContentAlignment.MiddleRight;
			btnBuscar.UseVisualStyleBackColor = true;
			btnBuscar.Click += btnBuscar_Click;
			// 
			// txbCodigo
			// 
			txbCodigo.Location = new Point(154, 73);
			txbCodigo.MaxLength = 6;
			txbCodigo.Name = "txbCodigo";
			txbCodigo.Size = new Size(100, 27);
			txbCodigo.TabIndex = 63;
			txbCodigo.Leave += txbCodigo_Leave;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.FromArgb(31, 95, 145);
			label11.Location = new Point(53, 193);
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
			label8.Location = new Point(64, 83);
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
			label20.Location = new Point(12, 118);
			label20.Name = "label20";
			label20.Size = new Size(127, 17);
			label20.TabIndex = 54;
			label20.Text = "Tipo de Deduccion :";
			// 
			// cboTipoDeducion
			// 
			cboTipoDeducion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cboTipoDeducion.FormattingEnabled = true;
			cboTipoDeducion.Location = new Point(154, 110);
			cboTipoDeducion.Name = "cboTipoDeducion";
			cboTipoDeducion.Size = new Size(313, 25);
			cboTipoDeducion.TabIndex = 59;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label6.ForeColor = Color.FromArgb(31, 95, 145);
			label6.Location = new Point(5, 151);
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
			btnAgregar.Location = new Point(362, 662);
			btnAgregar.Name = "btnAgregar";
			btnAgregar.Padding = new Padding(12, 0, 12, 0);
			btnAgregar.Size = new Size(133, 41);
			btnAgregar.TabIndex = 21;
			btnAgregar.Text = "Guardar";
			btnAgregar.TextAlign = ContentAlignment.MiddleRight;
			btnAgregar.UseVisualStyleBackColor = true;
			btnAgregar.Click += btnAgregar_Click;
			// 
			// btnCancelar
			// 
			btnCancelar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnCancelar.ForeColor = Color.FromArgb(31, 95, 145);
			btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
			btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
			btnCancelar.Location = new Point(532, 662);
			btnCancelar.Name = "btnCancelar";
			btnCancelar.Padding = new Padding(12, 0, 12, 0);
			btnCancelar.Size = new Size(133, 41);
			btnCancelar.TabIndex = 22;
			btnCancelar.Text = "Cancelar";
			btnCancelar.TextAlign = ContentAlignment.MiddleRight;
			btnCancelar.UseVisualStyleBackColor = true;
			btnCancelar.Click += btnCancelar_Click;
			// 
			// FrmDeduccionPrestamo
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(244, 247, 251);
			ClientSize = new Size(677, 715);
			Controls.Add(btnCancelar);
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
			((System.ComponentModel.ISupportInitialize)nudCondonado).EndInit();
			((System.ComponentModel.ISupportInitialize)nudPeriodico).EndInit();
			((System.ComponentModel.ISupportInitialize)nudActual).EndInit();
			((System.ComponentModel.ISupportInitialize)nudInicial).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel5;
		private PictureBox pictureBox9;
		private Label label4;
		private GroupBox groupBox1;
		private Label label20;
		private Label label6;
		public ComboBox cboTipoDeducion;
		private Label label1;
		private Label label11;
		private TextBox txbNombre;
		public Button btnBuscar;
		public TextBox txbCodigo;
		private Label label8;
		private Label label2;
		public TextBox textBox2;
		public TextBox txbId;
		private Label label7;
		private Label label3;
		private Label label10;
		private Label label9;
		public Button btnAgregar;
		public Button btnCancelar;
		public TextBox txbCondonado;
		public Label lblTitulo;
		public Label lblSubtitulo;
		public TextBox txbAutorizo;
		public NumericUpDown nudPeriodico;
		public NumericUpDown nudActual;
		public NumericUpDown nudInicial;
		public NumericUpDown nudCondonado;
		public TextBox txbMotivo;
		public CheckBox chkActivo;
		public DateTimePicker dtpFechaAplicacion;
	}
}