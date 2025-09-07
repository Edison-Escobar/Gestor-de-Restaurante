namespace Gestor_de_Restaurante.Views
{
    partial class FrmPlatillos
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
            dgvPlatillos = new DataGridView();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            cmbCategorias = new ComboBox();
            txtNombrePlatillo = new TextBox();
            txtPrecio = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).BeginInit();
            SuspendLayout();
            // 
            // dgvPlatillos
            // 
            dgvPlatillos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlatillos.Location = new Point(0, 64);
            dgvPlatillos.Name = "dgvPlatillos";
            dgvPlatillos.Size = new Size(403, 282);
            dgvPlatillos.TabIndex = 0;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(459, 177);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(564, 177);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(662, 177);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // cmbCategorias
            // 
            cmbCategorias.FormattingEnabled = true;
            cmbCategorias.Location = new Point(12, 12);
            cmbCategorias.Name = "cmbCategorias";
            cmbCategorias.Size = new Size(121, 23);
            cmbCategorias.TabIndex = 4;
            // 
            // txtNombrePlatillo
            // 
            txtNombrePlatillo.Location = new Point(459, 91);
            txtNombrePlatillo.Name = "txtNombrePlatillo";
            txtNombrePlatillo.PlaceholderText = "Ingrese el nombre del platillo";
            txtNombrePlatillo.Size = new Size(278, 23);
            txtNombrePlatillo.TabIndex = 5;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(459, 120);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.PlaceholderText = "Precio del Platillo";
            txtPrecio.Size = new Size(205, 23);
            txtPrecio.TabIndex = 6;
            // 
            // FrmPlatillos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombrePlatillo);
            Controls.Add(cmbCategorias);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPlatillos);
            Name = "FrmPlatillos";
            Text = "FrmPlatillos";
            Load += FrmPlatillos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlatillos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPlatillos;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private ComboBox cmbCategorias;
        private TextBox txtNombrePlatillo;
        private TextBox txtPrecio;
    }
}