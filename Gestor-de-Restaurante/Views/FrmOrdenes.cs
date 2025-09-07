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
    public partial class FrmOrdenes : Form
    {
        private List<DetalleOrden> listaDetalle = new List<DetalleOrden>();
        public FrmOrdenes()
        {
            InitializeComponent();
        }

        private void FrmOrdenes_Load(object sender, EventArgs e)
        {

            cmbPlatillos.DataSource = null;
            cmbPlatillos.DataSource = FoodServiceDB.Platillos;
            cmbPlatillos.DisplayMember = "Nombre";

            dgvOrden.DataSource = null;
            dgvOrden.DataSource = listaDetalle;
        }

        private DetalleOrden ordenActual = new DetalleOrden();

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbPlatillos.SelectedItem == null || string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Seleccione un platillo y cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Platillo seleccionado = (Platillo)cmbPlatillos.SelectedItem;


            DetalleOrden item = new DetalleOrden
            {
                Platillo = seleccionado,
                Cantidad = cantidad
            };


            listaDetalle.Add(item);


            dgvOrden.DataSource = null;
            dgvOrden.DataSource = listaDetalle;

            txtCantidad.Clear();

        }

        private void btnEliminarItem_Click(object sender, EventArgs e)
        {
            if (dgvOrden.CurrentRow == null) return;

            DetalleOrden seleccionado = (DetalleOrden)dgvOrden.CurrentRow.DataBoundItem;
            listaDetalle.Remove(seleccionado);

            dgvOrden.DataSource = null;
            dgvOrden.DataSource = listaDetalle;
        }

        private void btnFinalizarOrden_Click(object sender, EventArgs e)
        {
            if ( listaDetalle.Count == 0)
            {
                MessageBox.Show("Agregue al menos un platillo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Orden nuevaOrden = new Orden();

            FoodServiceDB.Ordenes.Add(nuevaOrden);

            MessageBox.Show($"Orden registrada. Total: {nuevaOrden.Detalles.Sum(i => i.Platillo.Precio * i.Cantidad):C}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listaDetalle.Clear();
            dgvOrden.DataSource = null;
        }
    }
}
