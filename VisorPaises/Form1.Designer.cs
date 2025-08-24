namespace VisorPaises
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPais = new TextBox();
            btnBuscar = new Button();
            btnCancelar = new Button();
            picBandera = new PictureBox();
            lblResultado = new Label();
            dgvHistorial = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colCapital = new DataGridViewTextBoxColumn();
            colPoblacion = new DataGridViewTextBoxColumn();
            colContinente = new DataGridViewTextBoxColumn();
            lblBuscarPais = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label1 = new Label();
            lblResultados = new Label();
            ((System.ComponentModel.ISupportInitialize)picBandera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // txtPais
            // 
            txtPais.BackColor = Color.White;
            txtPais.Location = new Point(12, 50);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(213, 27);
            txtPais.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.MistyRose;
            btnBuscar.Font = new Font("Cambria", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(12, 114);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.MistyRose;
            btnCancelar.Font = new Font("Cambria", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(142, 114);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // picBandera
            // 
            picBandera.BackColor = Color.LavenderBlush;
            picBandera.Location = new Point(314, 43);
            picBandera.Name = "picBandera";
            picBandera.Size = new Size(149, 82);
            picBandera.SizeMode = PictureBoxSizeMode.StretchImage;
            picBandera.TabIndex = 7;
            picBandera.TabStop = false;
            // 
            // lblResultado
            // 
            lblResultado.BackColor = Color.LavenderBlush;
            lblResultado.BorderStyle = BorderStyle.FixedSingle;
            lblResultado.Font = new Font("Cambria", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.ImageKey = "(ninguna)";
            lblResultado.Location = new Point(541, 43);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(162, 117);
            lblResultado.TabIndex = 8;
            // 
            // dgvHistorial
            // 
            dgvHistorial.BackgroundColor = Color.LavenderBlush;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Columns.AddRange(new DataGridViewColumn[] { colNombre, colCapital, colPoblacion, colContinente });
            dgvHistorial.GridColor = Color.LavenderBlush;
            dgvHistorial.Location = new Point(377, 174);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.Size = new Size(345, 181);
            dgvHistorial.TabIndex = 9;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.Visible = false;
            colNombre.Width = 125;
            // 
            // colCapital
            // 
            colCapital.HeaderText = "Capital";
            colCapital.MinimumWidth = 6;
            colCapital.Name = "colCapital";
            colCapital.ReadOnly = true;
            colCapital.Visible = false;
            colCapital.Width = 125;
            // 
            // colPoblacion
            // 
            colPoblacion.HeaderText = "Poblacion";
            colPoblacion.MinimumWidth = 6;
            colPoblacion.Name = "colPoblacion";
            colPoblacion.ReadOnly = true;
            colPoblacion.Visible = false;
            colPoblacion.Width = 125;
            // 
            // colContinente
            // 
            colContinente.HeaderText = "Continente";
            colContinente.MinimumWidth = 6;
            colContinente.Name = "colContinente";
            colContinente.ReadOnly = true;
            colContinente.Visible = false;
            colContinente.Width = 125;
            // 
            // lblBuscarPais
            // 
            lblBuscarPais.AutoSize = true;
            lblBuscarPais.BackColor = Color.Transparent;
            lblBuscarPais.Font = new Font("Cambria", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBuscarPais.Location = new Point(24, 26);
            lblBuscarPais.Name = "lblBuscarPais";
            lblBuscarPais.Size = new Size(125, 21);
            lblBuscarPais.TabIndex = 10;
            lblBuscarPais.Text = "Search Country";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.vene;
            pictureBox1.Location = new Point(37, 385);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(102, 53);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.espa_a;
            pictureBox2.Location = new Point(198, 385);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(97, 53);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.cana;
            pictureBox3.Location = new Point(357, 385);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(117, 53);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 13;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.rd;
            pictureBox4.Location = new Point(541, 385);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(120, 53);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 14;
            pictureBox4.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cambria", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(344, 19);
            label1.Name = "label1";
            label1.Size = new Size(73, 21);
            label1.TabIndex = 15;
            label1.Text = "Bandera";
            // 
            // lblResultados
            // 
            lblResultados.AutoSize = true;
            lblResultados.BackColor = Color.Transparent;
            lblResultados.Font = new Font("Cambria", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblResultados.Location = new Point(575, 19);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(91, 21);
            lblResultados.TabIndex = 16;
            lblResultados.Text = "Resultados";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            BackgroundImage = Properties.Resources.dddd;
            ClientSize = new Size(734, 450);
            Controls.Add(lblResultados);
            Controls.Add(label1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(lblBuscarPais);
            Controls.Add(dgvHistorial);
            Controls.Add(lblResultado);
            Controls.Add(picBandera);
            Controls.Add(btnCancelar);
            Controls.Add(btnBuscar);
            Controls.Add(txtPais);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picBandera).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPais;
        private Button btnBuscar;
        private Button btnCancelar;
        private PictureBox picBandera;
        private Label lblResultado;
        private DataGridView dgvHistorial;
        private Label lblBuscarPais;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label1;
        private Label lblResultados;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCapital;
        private DataGridViewTextBoxColumn colPoblacion;
        private DataGridViewTextBoxColumn colContinente;
    }
}
