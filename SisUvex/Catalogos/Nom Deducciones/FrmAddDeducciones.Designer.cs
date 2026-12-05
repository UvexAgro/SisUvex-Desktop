namespace SisUvex.Catalogos.Nom_Deducciones
{
	partial class FrmAddDeducciones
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddDeducciones));
			txbId = new TextBox();
			lblId = new Label();
			txbDescripccion = new TextBox();
			lblConcepto = new Label();
			label1 = new Label();
			txbPrioridad = new TextBox();
			btnCancel = new Button();
			btnAccept = new Button();
			panel1 = new Panel();
			pictureBox1 = new PictureBox();
			lblSub = new Label();
			lblTitulo = new Label();
			panel2 = new Panel();
			ndImporte = new NumericUpDown();
			btnBuscar = new Button();
			txbCuenta = new TextBox();
			label8 = new Label();
			label5 = new Label();
			panel3 = new Panel();
			pictureBox2 = new PictureBox();
			label4 = new Label();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)ndImporte).BeginInit();
			panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
			SuspendLayout();
			// 
			// txbId
			// 
			txbId.Enabled = false;
			txbId.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			txbId.Location = new Point(129, 44);
			txbId.Name = "txbId";
			txbId.Size = new Size(68, 29);
			txbId.TabIndex = 102;
			txbId.TextAlign = HorizontalAlignment.Center;
			// 
			// lblId
			// 
			lblId.AutoSize = true;
			lblId.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblId.Location = new Point(6, 52);
			lblId.Name = "lblId";
			lblId.Size = new Size(23, 17);
			lblId.TabIndex = 101;
			lblId.Text = "Id:";
			// 
			// txbDescripccion
			// 
			txbDescripccion.Font = new Font("Segoe UI", 12F);
			txbDescripccion.Location = new Point(129, 82);
			txbDescripccion.MaxLength = 100;
			txbDescripccion.Name = "txbDescripccion";
			txbDescripccion.Size = new Size(366, 29);
			txbDescripccion.TabIndex = 104;
			// 
			// lblConcepto
			// 
			lblConcepto.AutoSize = true;
			lblConcepto.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblConcepto.Location = new Point(6, 88);
			lblConcepto.Name = "lblConcepto";
			lblConcepto.Size = new Size(86, 17);
			lblConcepto.TabIndex = 103;
			lblConcepto.Text = "Descripccion:";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(6, 136);
			label1.Name = "label1";
			label1.Size = new Size(70, 17);
			label1.TabIndex = 105;
			label1.Text = "Prioridad :";
			// 
			// txbPrioridad
			// 
			txbPrioridad.Font = new Font("Segoe UI", 12F);
			txbPrioridad.Location = new Point(129, 122);
			txbPrioridad.MaxLength = 8;
			txbPrioridad.Name = "txbPrioridad";
			txbPrioridad.Size = new Size(74, 29);
			txbPrioridad.TabIndex = 106;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(555, 357);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(75, 29);
			btnCancel.TabIndex = 108;
			btnCancel.Text = "Cancelar";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// btnAccept
			// 
			btnAccept.Location = new Point(446, 357);
			btnAccept.Name = "btnAccept";
			btnAccept.Size = new Size(75, 29);
			btnAccept.TabIndex = 107;
			btnAccept.Text = "Aceptar";
			btnAccept.UseVisualStyleBackColor = true;
			btnAccept.Click += btnAccept_Click;
			// 
			// panel1
			// 
			panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panel1.BackColor = Color.FromArgb(35, 103, 149);
			panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
			panel1.BackgroundImageLayout = ImageLayout.Stretch;
			panel1.Controls.Add(pictureBox1);
			panel1.Controls.Add(lblSub);
			panel1.Controls.Add(lblTitulo);
			panel1.Location = new Point(1, 3);
			panel1.Name = "panel1";
			panel1.Size = new Size(638, 84);
			panel1.TabIndex = 113;
			// 
			// pictureBox1
			// 
			pictureBox1.BackColor = Color.Transparent;
			pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
			pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
			pictureBox1.Location = new Point(4, 11);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(97, 70);
			pictureBox1.TabIndex = 9;
			pictureBox1.TabStop = false;
			// 
			// lblSub
			// 
			lblSub.AutoSize = true;
			lblSub.BackColor = Color.Transparent;
			lblSub.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblSub.ForeColor = Color.White;
			lblSub.Location = new Point(126, 58);
			lblSub.Name = "lblSub";
			lblSub.Size = new Size(211, 20);
			lblSub.TabIndex = 8;
			lblSub.Text = "Registro de nueva deduccion.";
			// 
			// lblTitulo
			// 
			lblTitulo.AutoSize = true;
			lblTitulo.BackColor = Color.Transparent;
			lblTitulo.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblTitulo.ForeColor = Color.White;
			lblTitulo.Location = new Point(117, 8);
			lblTitulo.Name = "lblTitulo";
			lblTitulo.Size = new Size(500, 45);
			lblTitulo.TabIndex = 8;
			lblTitulo.Text = "Agregar - Catalago Deducciones ";
			// 
			// panel2
			// 
			panel2.BackColor = Color.FromArgb(232, 242, 252);
			panel2.Controls.Add(ndImporte);
			panel2.Controls.Add(btnBuscar);
			panel2.Controls.Add(txbCuenta);
			panel2.Controls.Add(label8);
			panel2.Controls.Add(label5);
			panel2.Controls.Add(panel3);
			panel2.Controls.Add(txbPrioridad);
			panel2.Controls.Add(lblId);
			panel2.Controls.Add(txbId);
			panel2.Controls.Add(lblConcepto);
			panel2.Controls.Add(label1);
			panel2.Controls.Add(txbDescripccion);
			panel2.Location = new Point(5, 93);
			panel2.Name = "panel2";
			panel2.Size = new Size(634, 258);
			panel2.TabIndex = 114;
			// 
			// ndImporte
			// 
			ndImporte.DecimalPlaces = 2;
			ndImporte.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
			ndImporte.Location = new Point(129, 169);
			ndImporte.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
			ndImporte.Name = "ndImporte";
			ndImporte.Size = new Size(74, 23);
			ndImporte.TabIndex = 123;
			ndImporte.TextAlign = HorizontalAlignment.Right;
			ndImporte.ThousandsSeparator = true;
			// 
			// btnBuscar
			// 
			btnBuscar.BackgroundImageLayout = ImageLayout.Stretch;
			btnBuscar.Font = new Font("Segoe UI", 14F);
			btnBuscar.Image = (Image)resources.GetObject("btnBuscar.Image");
			btnBuscar.Location = new Point(264, 209);
			btnBuscar.Name = "btnBuscar";
			btnBuscar.Size = new Size(28, 25);
			btnBuscar.TabIndex = 122;
			btnBuscar.TextAlign = ContentAlignment.MiddleRight;
			btnBuscar.UseVisualStyleBackColor = true;
			btnBuscar.Click += btnBuscar_Click;
			// 
			// txbCuenta
			// 
			txbCuenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			txbCuenta.Location = new Point(129, 205);
			txbCuenta.Name = "txbCuenta";
			txbCuenta.Size = new Size(133, 29);
			txbCuenta.TabIndex = 121;
			txbCuenta.TextAlign = HorizontalAlignment.Center;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.Location = new Point(3, 215);
			label8.Name = "label8";
			label8.Size = new Size(116, 17);
			label8.TabIndex = 120;
			label8.Text = "Cuenta Contable :";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label5.Location = new Point(6, 175);
			label5.Name = "label5";
			label5.Size = new Size(89, 17);
			label5.TabIndex = 116;
			label5.Text = "Importe Fijo :";
			// 
			// panel3
			// 
			panel3.BackColor = Color.FromArgb(220, 232, 244);
			panel3.Controls.Add(pictureBox2);
			panel3.Controls.Add(label4);
			panel3.Location = new Point(0, 1);
			panel3.Name = "panel3";
			panel3.Size = new Size(631, 32);
			panel3.TabIndex = 115;
			// 
			// pictureBox2
			// 
			pictureBox2.BackColor = Color.Transparent;
			pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
			pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
			pictureBox2.Location = new Point(11, 3);
			pictureBox2.Name = "pictureBox2";
			pictureBox2.Size = new Size(32, 26);
			pictureBox2.TabIndex = 10;
			pictureBox2.TabStop = false;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.BackColor = Color.Transparent;
			label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label4.ForeColor = Color.FromArgb(38, 52, 69);
			label4.Location = new Point(49, 5);
			label4.Name = "label4";
			label4.Size = new Size(213, 20);
			label4.TabIndex = 10;
			label4.Text = "Informacion de la Deduccion ";
			// 
			// FrmAddDeducciones
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(642, 398);
			Controls.Add(panel2);
			Controls.Add(panel1);
			Controls.Add(btnCancel);
			Controls.Add(btnAccept);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "FrmAddDeducciones";
			Text = "Añadir Deduccion";
			Load += FrmAddDeducciones_Load;
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			panel2.ResumeLayout(false);
			panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)ndImporte).EndInit();
			panel3.ResumeLayout(false);
			panel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
			ResumeLayout(false);
		}

		#endregion

		public TextBox txbId;
		private Label lblId;
		public TextBox txbDescripccion;
		private Label lblConcepto;
		private Label label1;
		public TextBox txbPrioridad;
		private Button btnCancel;
		private Button btnAccept;
		private Panel panel1;
		private PictureBox pictureBox1;
		private Label label2;
		private Label label3;
		private Panel panel2;
		private Panel panel3;
		private Label label4;
		private PictureBox pictureBox2;
		private Label label8;
		public Button btnBuscar;
		public TextBox txbCuenta;
		private Label label5;
		public NumericUpDown ndImporte;
		public Label lblTitulo;
		public Label lblSub;
	}
}