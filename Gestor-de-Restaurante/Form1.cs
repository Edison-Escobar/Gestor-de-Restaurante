using Gestor_de_Restaurante.Views;

namespace Gestor_de_Restaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            FrmCategorias frm = new FrmCategorias();
            frm.ShowDialog();
        }

        private void btnPlatillos_Click(object sender, EventArgs e)
        {

            FrmPlatillos frm = new FrmPlatillos();
            frm.ShowDialog();
        }

        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            FrmOrdenes frm = new FrmOrdenes();
            frm.ShowDialog();
        }
    }
}
