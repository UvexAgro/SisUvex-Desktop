namespace SisUvex.Catalogos.Nom_deduciones_y_Prestamos
{
	partial class FrmRegistroAbono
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistroAbono));
			pictureBox9 = new PictureBox();
			label5 = new Label();
			label4 = new Label();
			groupBox1 = new GroupBox();
			nudAbono = new NumericUpDown();
			txbCondonador = new TextBox();
			label2 = new Label();
			txbActual = new TextBox();
			chkCondonado = new CheckBox();
			txbObservaciones = new TextBox();
			label10 = new Label();
			label1 = new Label();
			txbId = new TextBox();
			txbNombre = new TextBox();
			txbCodigo = new TextBox();
			label11 = new Label();
			label8 = new Label();
			label20 = new Label();
			label6 = new Label();
			button1 = new Button();
			btnAgregar = new Button();
			((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
			groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)nudAbono).BeginInit();
			SuspendLayout();
			// 
			// pictureBox9
			// 
			pictureBox9.BackColor = Color.Transparent;
			pictureBox9.BackgroundImage = (Image)resources.GetObject("pictureBox9.BackgroundImage");
			pictureBox9.BackgroundImageLayout = ImageLayout.Zoom;
			pictureBox9.Location = new Point(12, 12);
			pictureBox9.Name = "pictureBox9";
			pictureBox9.Size = new Size(97, 90);
			pictureBox9.TabIndex = 9;
			pictureBox9.TabStop = false;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.BackColor = Color.Transparent;
			label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label5.ForeColor = Color.Gray;
			label5.Location = new Point(133, 57);
			label5.Name = "label5";
			label5.Size = new Size(402, 34);
			label5.TabIndex = 8;
			label5.Text = "Registra los pagos realizados por el empleado y actualiza el saldo \r\npendiente de su préstamo";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.FromArgb(31, 95, 145);
			label4.Location = new Point(133, 12);
			label4.Name = "label4";
			label4.Size = new Size(291, 45);
			label4.TabIndex = 8;
			label4.Text = "Registro de Abono";
			// 
			// groupBox1
			// 
			groupBox1.BackColor = Color.White;
			groupBox1.Controls.Add(nudAbono);
			groupBox1.Controls.Add(txbCondonador);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(txbActual);
			groupBox1.Controls.Add(chkCondonado);
			groupBox1.Controls.Add(txbObservaciones);
			groupBox1.Controls.Add(label10);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(txbId);
			groupBox1.Controls.Add(txbNombre);
			groupBox1.Controls.Add(txbCodigo);
			groupBox1.Controls.Add(label11);
			groupBox1.Controls.Add(label8);
			groupBox1.Controls.Add(label20);
			groupBox1.Controls.Add(label6);
			groupBox1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
			groupBox1.ForeColor = Color.FromArgb(31, 95, 145);
			groupBox1.Location = new Point(2, 112);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(664, 402);
			groupBox1.TabIndex = 27;
			groupBox1.TabStop = false;
			groupBox1.Text = "Datos del Registro";
			// 
			// nudAbono
			// 
			nudAbono.DecimalPlaces = 2;
			nudAbono.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			nudAbono.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			nudAbono.Location = new Point(155, 150);
			nudAbono.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
			nudAbono.Name = "nudAbono";
			nudAbono.Size = new Size(100, 25);
			nudAbono.TabIndex = 82;
			// 
			// txbCondonador
			// 
			txbCondonador.Location = new Point(155, 214);
			txbCondonador.Name = "txbCondonador";
			txbCondonador.Size = new Size(484, 27);
			txbCondonador.TabIndex = 81;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label2.ForeColor = Color.FromArgb(31, 95, 145);
			label2.Location = new Point(44, 224);
			label2.Name = "label2";
			label2.Size = new Size(91, 17);
			label2.TabIndex = 80;
			label2.Text = "Condonador :";
			// 
			// txbActual
			// 
			txbActual.Location = new Point(155, 107);
			txbActual.Name = "txbActual";
			txbActual.Size = new Size(100, 27);
			txbActual.TabIndex = 79;
			// 
			// chkCondonado
			// 
			chkCondonado.AutoSize = true;
			chkCondonado.Location = new Point(155, 189);
			chkCondonado.Name = "chkCondonado";
			chkCondonado.Size = new Size(15, 14);
			chkCondonado.TabIndex = 78;
			chkCondonado.UseVisualStyleBackColor = true;
			// 
			// txbObservaciones
			// 
			txbObservaciones.Location = new Point(155, 254);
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
			label10.Location = new Point(31, 252);
			label10.Name = "label10";
			label10.Size = new Size(104, 17);
			label10.TabIndex = 75;
			label10.Text = "Observaciones :";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.FromArgb(31, 95, 145);
			label1.Location = new Point(32, 186);
			label1.Name = "label1";
			label1.Size = new Size(103, 17);
			label1.TabIndex = 58;
			label1.Text = "Es Condonado :";
			// 
			// txbId
			// 
			txbId.Enabled = false;
			txbId.Location = new Point(155, 34);
			txbId.MaxLength = 20;
			txbId.Name = "txbId";
			txbId.Size = new Size(132, 27);
			txbId.TabIndex = 68;
			// 
			// txbNombre
			// 
			txbNombre.Enabled = false;
			txbNombre.Location = new Point(261, 70);
			txbNombre.Name = "txbNombre";
			txbNombre.Size = new Size(344, 27);
			txbNombre.TabIndex = 65;
			// 
			// txbCodigo
			// 
			txbCodigo.Enabled = false;
			txbCodigo.Location = new Point(155, 70);
			txbCodigo.Name = "txbCodigo";
			txbCodigo.Size = new Size(100, 27);
			txbCodigo.TabIndex = 63;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label11.ForeColor = Color.FromArgb(31, 95, 145);
			label11.Location = new Point(62, 44);
			label11.Name = "label11";
			label11.Size = new Size(73, 17);
			label11.TabIndex = 60;
			label11.Text = "Prestamo :";
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.ForeColor = Color.FromArgb(31, 95, 145);
			label8.Location = new Point(60, 80);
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
			label20.Location = new Point(45, 117);
			label20.Name = "label20";
			label20.Size = new Size(90, 17);
			label20.TabIndex = 54;
			label20.Text = "Saldo Actual :";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label6.ForeColor = Color.FromArgb(31, 95, 145);
			label6.Location = new Point(4, 158);
			label6.Name = "label6";
			label6.Size = new Size(131, 17);
			label6.TabIndex = 56;
			label6.Text = "Importe del Abono :";
			// 
			// button1
			// 
			button1.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			button1.ForeColor = Color.FromArgb(31, 95, 145);
			button1.Image = (Image)resources.GetObject("button1.Image");
			button1.ImageAlign = ContentAlignment.MiddleLeft;
			button1.Location = new Point(529, 521);
			button1.Name = "button1";
			button1.Padding = new Padding(12, 0, 12, 0);
			button1.Size = new Size(133, 41);
			button1.TabIndex = 30;
			button1.Text = "Cancelar";
			button1.TextAlign = ContentAlignment.MiddleRight;
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// btnAgregar
			// 
			btnAgregar.Font = new Font("Tahoma", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			btnAgregar.ForeColor = Color.FromArgb(31, 95, 145);
			btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
			btnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
			btnAgregar.Location = new Point(359, 521);
			btnAgregar.Name = "btnAgregar";
			btnAgregar.Padding = new Padding(12, 0, 12, 0);
			btnAgregar.Size = new Size(133, 41);
			btnAgregar.TabIndex = 29;
			btnAgregar.Text = "Guardar";
			btnAgregar.TextAlign = ContentAlignment.MiddleRight;
			btnAgregar.UseVisualStyleBackColor = true;
			btnAgregar.Click += btnAgregar_Click;
			// 
			// FrmRegistroAbono
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(244, 247, 251);
			ClientSize = new Size(669, 569);
			Controls.Add(pictureBox9);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(button1);
			Controls.Add(btnAgregar);
			Controls.Add(groupBox1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmRegistroAbono";
			Text = "Registrar Abono de Prestamo";
			Load += FrmRegistroAbono_Load;
			((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)nudAbono).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private PictureBox pictureBox9;
		private Label label5;
		private Label label4;
		private GroupBox groupBox1;
		private TextBox txbObservaciones;
		private Label label10;
		private Label label1;
		public TextBox txbId;
		public TextBox txbCodigo;
		private Label label11;
		private Label label8;
		private Label label20;
		private Label label6;
		public Button button1;
		public Button btnAgregar;
		public TextBox txbCondonador;
		private Label label2;
		public TextBox txbActual;
		private NumericUpDown nud;
		public TextBox txbNombre;
		public NumericUpDown nudAbono;
		public CheckBox chkCondonado;
	}
}