using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Datagridview
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void form1_Load(object sender, EventArgs e)
        {
            dgvproductos.Columns.Add("codigo", "Código");
            dgvproductos.Columns.Add("producto", "Producto");
            dgvproductos.Columns.Add("precio", "Precio");
            dgvproductos.Columns.Add("cantidad", "Cantidad");
            dgvproductos.Columns.Add("total", "Total");
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (txtcodigo.Text == "" || txtproducto.Text == "" || txtprecio.Text == "" || txtcantidad.Text == "")
            {
                MessageBox.Show("No se permiten campos vacíos");
                return;
            }

            double precio = double.Parse(txtprecio.Text);
            int cantidad = int.Parse(txtcantidad.Text);
            double total = precio * cantidad;

            dgvproductos.Rows.Add(
                txtcodigo.Text,
                txtproducto.Text,
                precio,
                cantidad,
                total);
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtcodigo.Text = "";
            txtproducto.Text = "";
            txtprecio.Text = "";
            txtcantidad.Text = "";
            txtcodigo.Focus();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if(dgvproductos.SelectedRows.Count > 0)
            {
                dgvproductos.Rows.RemoveAt
                (dgvproductos.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar");
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
