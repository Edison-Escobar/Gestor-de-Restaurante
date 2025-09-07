namespace Gestor_de_Restaurante.Views
{
    partial class FrmOrdenes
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
            dgvOrden = new DataGridView();
            cmbPlatillos = new ComboBox();
            btnAgregar = new Button();
            btnEliminarItem = new Button();
            btnFinalizarOrden = new Button();
            txtCantidad = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvOrden).BeginInit();
            SuspendLayout();
            // 
            // dgvOrden
            // 
            dgvOrden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrden.Location = new Point(8, 88);
            dgvOrden.Name = "dgvOrden";
            dgvOrden.Size = new Size(513, 271);
            dgvOrden.TabIndex = 1;
            // 
            // cmbPlatillos
            // 
            cmbPlatillos.FormattingEnabled = true;
            cmbPlatillos.Location = new Point(12, 12);
            cmbPlatillos.Name = "cmbPlatillos";
            cmbPlatillos.Size = new Size(314, 23);
            cmbPlatillos.TabIndex = 2;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(527, 196);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminarItem
            // 
            btnEliminarItem.Location = new Point(612, 196);
            btnEliminarItem.Name = "btnEliminarItem";
            btnEliminarItem.Size = new Size(75, 23);
            btnEliminarItem.TabIndex = 4;
            btnEliminarItem.Text = "Editar";
            btnEliminarItem.UseVisualStyleBackColor = true;
            btnEliminarItem.Click += btnEliminarItem_Click;
            // 
            // btnFinalizarOrden
            // 
            btnFinalizarOrden.Location = new Point(713, 196);
            btnFinalizarOrden.Name = "btnFinalizarOrden";
            btnFinalizarOrden.Size = new Size(75, 23);
            btnFinalizarOrden.TabIndex = 5;
            btnFinalizarOrden.Text = "Finalizar";
            btnFinalizarOrden.UseVisualStyleBackColor = true;
            btnFinalizarOrden.Click += btnFinalizarOrden_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(545, 114);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(165, 23);
            txtCantidad.TabIndex = 6;
            // 
            // FrmOrdenes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtCantidad);
            Controls.Add(btnFinalizarOrden);
            Controls.Add(btnEliminarItem);
            Controls.Add(btnAgregar);
            Controls.Add(cmbPlatillos);
            Controls.Add(dgvOrden);
            Name = "FrmOrdenes";
            Text = "FrmOrdenes";
            Load += FrmOrdenes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrden).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvOrden;
        private ComboBox cmbPlatillos;
        private Button btnAgregar;
        private Button btnEliminarItem;
        private Button btnFinalizarOrden;
        private TextBox txtCantidad;
    }
}