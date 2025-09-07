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
using Gestor_de_Restaurante.Data;

namespace Gestor_de_Restaurante.Views
{
    public partial class FrmCategorias : Form
    {
        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Categoria nueva = new Categoria()
            {
                Id = FoodServiceDB.categorias.Count + 1,
                Nombre = txtNombre.Text
            };


            FoodServiceDB.categorias.Add(nueva);


            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            RefrescarCategorias();
        }

        private void RefrescarCategorias()
        {
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = FoodServiceDB.categorias;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre para la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Categoria categoriaSeleccionada = (Categoria)dgvCategorias.CurrentRow.DataBoundItem;

            categoriaSeleccionada.Nombre = txtNombre.Text.Trim();

            dgvCategorias.Refresh();

            txtNombre.Clear();

            MessageBox.Show("Categoría editada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
            "¿Está seguro que desea eliminar esta categoría?",
            "Confirmar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);


            if (resultado == DialogResult.Yes)
            {
                
                Categoria categoriaSeleccionada = (Categoria)dgvCategorias.CurrentRow.DataBoundItem;

                
                FoodServiceDB.categorias.Remove(categoriaSeleccionada);

                
                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = FoodServiceDB.categorias;

                
                txtNombre.Clear();

                MessageBox.Show("Categoría eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
