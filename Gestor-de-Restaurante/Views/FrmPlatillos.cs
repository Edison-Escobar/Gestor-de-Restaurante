using Gestor_de_Restaurante.Data;
using Gestor_de_Restaurante.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_de_Restaurante.Views
{
    public partial class FrmPlatillos : Form
    {
        public FrmPlatillos()
        {
            InitializeComponent();
        }

        private void FrmPlatillos_Load(object sender, EventArgs e)
        {

            cmbCategorias.DataSource = null;
            cmbCategorias.DataSource = FoodServiceDB.categorias;
            cmbCategorias.DisplayMember = "Nombre";
            cmbCategorias.ValueMember = "Nombre";

            dgvPlatillos.DataSource = null;
            dgvPlatillos.DataSource = FoodServiceDB.Platillos;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePlatillo.Text) || cmbCategorias.SelectedItem == null || string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Ingrese un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Platillo nuevo = new Platillo
            {
                Nombre = txtNombrePlatillo.Text.Trim(),
                Categoria = (Categoria)cmbCategorias.SelectedItem,
                Precio = precio
            };

            FoodServiceDB.Platillos.Add(nuevo);

            dgvPlatillos.DataSource = null;
            dgvPlatillos.DataSource = FoodServiceDB.Platillos;

            txtNombrePlatillo.Clear();
            txtPrecio.Clear();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null)
                return;

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Ingrese un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Platillo seleccionado = (Platillo)dgvPlatillos.CurrentRow.DataBoundItem;
            seleccionado.Nombre = txtNombrePlatillo.Text.Trim();
            seleccionado.Categoria = (Categoria)cmbCategorias.SelectedItem;
            seleccionado.Precio = precio;

            dgvPlatillos.Refresh();

            txtNombrePlatillo.Clear();
            txtPrecio.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un platillo para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Confirmar eliminación
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea eliminar este platillo?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                
                Platillo platilloSeleccionado = (Platillo)dgvPlatillos.CurrentRow.DataBoundItem;

                
                FoodServiceDB.Platillos.Remove(platilloSeleccionado);

               
                dgvPlatillos.DataSource = null;
                dgvPlatillos.DataSource = FoodServiceDB.Platillos;

                
                txtNombrePlatillo.Clear();
                txtPrecio.Clear();

                MessageBox.Show("Platillo eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
