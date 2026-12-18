namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	partial class FrmContinuas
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmContinuas));
			panel5 = new Panel();
			pictureBox9 = new PictureBox();
			lblSubtitulo = new Label();
			lblTitulo = new Label();
			groupBox1 = new GroupBox();
			cbNo = new CheckBox();
			cbSi = new CheckBox();
			label2 = new Label();
			cbActivo = new CheckBox();
			txbDetalle = new TextBox();
			label10 = new Label();
			txbDeducido = new TextBox();
			txbTopeDeduccion = new TextBox();
			label7 = new Label();
			label1 = new Label();
			label3 = new Label();
			txbImporte = new TextBox();
			dtpFechaAplicacion = new DateTimePicker();
			txbNombre = new TextBox();
			btnBuscar = new Button();
			txbCodigo = new TextBox();
			label11 = new Label();
			label8 = new Label();
			label20 = new Label();
			cboTipoDeducion = new ComboBox();
			label6 = new Label();
			button1 = new Button();
			btnAgregar = new Button();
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
			panel5.Controls.Add(lblSubtitulo);
			panel5.Controls.Add(lblTitulo);
			panel5.Location = new Point(3, 3);
			panel5.Name = "panel5";
			panel5.Size = new Size(667, 118);
			panel5.TabIndex = 17;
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
			lblSubtitulo.Size = new Size(548, 40);
			lblSubtitulo.TabIndex = 8;
			lblSubtitulo.Text = "Registra descuentos recurrentes y establece sus condiciones de aplicación para \r\nmantener un control de las deducciones del empleado.";
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.BackColor = Color.Transparent;
			lblTitulo.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = Color.White;
			lblTitulo.Location = new Point(117, 11);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(509, 45);
			lblTitulo.TabIndex = 8;
			lblTitulo.Text = "Deducciones Continuas - Agregar";
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(cbNo);
			groupBox1.Controls.Add(cbSi);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(cbActivo);
			groupBox1.Controls.Add(txbDetalle);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(txbDeducido);
			groupBox1.Controls.Add(txbTopeDeduccion);
			groupBox1.Controls.Add(label7);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(txbImporte);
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
			groupBox1.Location = new Point(4, 127);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(664, 450);
			groupBox1.TabIndex = 21;
			groupBox1.TabStop = false;
			groupBox1.Text = "Datos de la Deduccion Continuas";
			// 
			// cbNo
			// 
			cbNo.AutoSize = true;
			cbNo.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cbNo.Location = new Point(207, 191);
			cbNo.Name = "cbNo";
			cbNo.Size = new Size(42, 20);
			cbNo.TabIndex = 81;
			cbNo.Text = "No";
			cbNo.UseVisualStyleBackColor = true;
			// 
			// cbSi
			// 
			cbSi.AutoSize = true;
			cbSi.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			cbSi.Location = new Point(154, 191);
			cbSi.Name = "cbSi";
			cbSi.Size = new Size(37, 20);
			cbSi.TabIndex = 80;
			cbSi.Text = "Si";
			cbSi.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.FromArgb(31, 95, 145);
			label2.Location = new Point(50, 194);
			label2.Name = "label2";
			label2.Size = new Size(89, 17);
			label2.TabIndex = 79;
			label2.Text = "Importe Fijo :";
			// 
			// cbActivo
			// 
			cbActivo.AutoSize = true;
			cbActivo.Location = new Point(500, 240);
			cbActivo.Name = "cbActivo";
			cbActivo.Size = new Size(15, 14);
			cbActivo.TabIndex = 78;
			cbActivo.UseVisualStyleBackColor = true;
			// 
			// txbDetalle
			// 
			txbDetalle.Location = new Point(154, 271);
			txbDetalle.Multiline = true;
			txbDetalle.Name = "txbDetalle";
			txbDetalle.Size = new Size(484, 146);
			txbDetalle.TabIndex = 77;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label10.ForeColor = Color.FromArgb(31, 95, 145);
			label10.Location = new Point(83, 271);
			label10.Name = "label10";
			label10.Size = new Size(56, 17);
			label10.TabIndex = 75;
			label10.Text = "Detalle :";
			// 
			// txbDeducido
			// 
			txbDeducido.Location = new Point(500, 184);
			txbDeducido.Name = "txbDeducido";
			txbDeducido.Size = new Size(100, 27);
			txbDeducido.TabIndex = 73;
			// 
			// txbTopeDeduccion
			// 
			txbTopeDeduccion.Location = new Point(500, 148);
			txbTopeDeduccion.Name = "txbTopeDeduccion";
			txbTopeDeduccion.Size = new Size(100, 27);
			txbTopeDeduccion.TabIndex = 72;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label7.ForeColor = Color.FromArgb(31, 95, 145);
			label7.Location = new Point(389, 194);
			label7.Name = "label7";
			label7.Size = new Size(105, 17);
			label7.TabIndex = 71;
			label7.Text = "Total Deducido :";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.FromArgb(31, 95, 145);
			label1.Location = new Point(441, 237);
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
			label3.Location = new Point(364, 158);
			label3.Name = "label3";
			label3.Size = new Size(130, 17);
			label3.TabIndex = 70;
			label3.Text = "Tope de Deduccion :";
			// 
			// txbImporte
			// 
			txbImporte.Location = new Point(154, 148);
			txbImporte.Name = "txbImporte";
			txbImporte.Size = new Size(100, 27);
			txbImporte.TabIndex = 68;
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
			btnBuscar.Location = new Point(260, 38);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(28, 27);
			btnBuscar.TabIndex = 64;
			btnBuscar.TextAlign = ContentAlignment.MiddleRight;
			btnBuscar.UseVisualStyleBackColor = true;
			// 
			// txbCodigo
			// 
			txbCodigo.Location = new Point(154, 38);
			txbCodigo.Name = "txbCodigo";
			txbCodigo.Size = new Size(100, 27);
			txbCodigo.TabIndex = 63;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.FromArgb(31, 95, 145);
			label11.Location = new Point(75, 158);
			label11.Name = "label11";
			label11.Size = new Size(64, 17);
			label11.TabIndex = 60;
			label11.Text = "Importe :";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.ForeColor = Color.FromArgb(31, 95, 145);
			label8.Location = new Point(64, 48);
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
			// button1
			// 
			button1.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			button1.ForeColor = Color.FromArgb(31, 95, 145);
			button1.Image = (Image)resources.GetObject("button1.Image");
			button1.ImageAlign = ContentAlignment.MiddleLeft;
			button1.Location = new Point(535, 595);
			button1.Name = "button1";
			button1.Padding = new Padding(12, 0, 12, 0);
			button1.Size = new Size(133, 41);
			button1.TabIndex = 24;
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
			btnAgregar.Location = new Point(365, 595);
			btnAgregar.Name = "btnAgregar";
			btnAgregar.Padding = new Padding(12, 0, 12, 0);
			btnAgregar.Size = new Size(133, 41);
			btnAgregar.TabIndex = 23;
			btnAgregar.Text = "Guardar";
			btnAgregar.TextAlign = ContentAlignment.MiddleRight;
			btnAgregar.UseVisualStyleBackColor = true;
			// 
			// FrmContinuas
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(244, 247, 251);
			ClientSize = new Size(675, 641);
			Controls.Add(button1);
			Controls.Add(btnAgregar);
			Controls.Add(groupBox1);
			Controls.Add(panel5);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmContinuas";
			Text = "Deducciones Continuas";
			Load += FrmContinuas_Load;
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
		private CheckBox cbActivo;
		private TextBox txbDetalle;
		private Label label10;
		private Label label9;
		public TextBox textBox2;
		public TextBox txbTopeDeduccion;
		private Label label7;
		private Label label1;
		private Label label3;
		public ComboBox cboAutorizo;
		public TextBox txbImporte;
		private DateTimePicker dtpFechaAplicacion;
		private TextBox txbNombre;
		public Button btnBuscar;
		public TextBox txbCodigo;
		private Label label11;
		private Label label8;
		private Label label20;
		public ComboBox cboTipoDeducion;
		private Label label6;
		public Button button1;
		public Button btnAgregar;
		private CheckBox cbNo;
		private CheckBox cbSi;
		private Label label2;
		private TextBox txbDeducido;
		public Label lblTitulo;
		public Label lblSubtitulo;
	}
}