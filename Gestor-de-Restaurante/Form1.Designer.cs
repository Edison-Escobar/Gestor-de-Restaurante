namespace Gestor_de_Restaurante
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
            btnOrdenes = new Button();
            btnPlatillos = new Button();
            btnCategoria = new Button();
            SuspendLayout();
            // 
            // btnOrdenes
            // 
            btnOrdenes.Location = new Point(429, 164);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(75, 23);
            btnOrdenes.TabIndex = 0;
            btnOrdenes.Text = "Ordenes";
            btnOrdenes.UseVisualStyleBackColor = true;
            btnOrdenes.Click += btnOrdenes_Click;
            // 
            // btnPlatillos
            // 
            btnPlatillos.Location = new Point(311, 164);
            btnPlatillos.Name = "btnPlatillos";
            btnPlatillos.Size = new Size(75, 23);
            btnPlatillos.TabIndex = 1;
            btnPlatillos.Text = "Platillos";
            btnPlatillos.UseVisualStyleBackColor = true;
            btnPlatillos.Click += btnPlatillos_Click;
            // 
            // btnCategoria
            // 
            btnCategoria.Location = new Point(185, 164);
            btnCategoria.Name = "btnCategoria";
            btnCategoria.Size = new Size(75, 23);
            btnCategoria.TabIndex = 2;
            btnCategoria.Text = "Categoria";
            btnCategoria.UseVisualStyleBackColor = true;
            btnCategoria.Click += btnCategoria_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCategoria);
            Controls.Add(btnPlatillos);
            Controls.Add(btnOrdenes);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnOrdenes;
        private Button btnPlatillos;
        private Button btnCategoria;
    }
}
