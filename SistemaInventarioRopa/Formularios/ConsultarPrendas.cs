using SistemaInventarioRopa.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaInventarioRopa.Formularios
{
    public partial class ConsultarPrendas : Form
    {
        public ConsultarPrendas()
        {
            InitializeComponent();
        }
        private void ConsultarPrendas_Load(object sender, EventArgs e)
        {
            dgwPrendas.DataSource = null;
            dgwPrendas.DataSource = AgregarPrenda.Inventario;
           // metodo para solo visualizar los datos y no editarlos de manera remota 
            dgwPrendas.ReadOnly = true;
        }

        private void icnbtnVolver_Click(object sender, EventArgs e)
        {
            // Condicion donde se muestra un mensaje de confirmacion para cambiar de formulario o quedarse en el acutual

            DialogResult result = MessageBox.Show("¿Deseas Regresar al inventario ?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Abrir el nuevo formulario
                var form = new FrmMain();
                this.Close();
                form.Show();
               

            }
        }

        private void iconbtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgwPrendas.CurrentRow == null) return;

            var art = (Articulos)dgwPrendas.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"¿Eliminar {art.Producto}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                AgregarPrenda.Inventario.Remove(art);
                ConsultarPrendas_Load(null, null);
            }


        }

        private void iconBtnBuscar_Click(object sender, EventArgs e)
        {
            // 1. Guardamos el texto que el usuario escribió en la caja de búsqueda (txtBuscar)
            // y lo pasamos a minúsculas para evitar problemas con mayúsculas/minúsculas al comparar.
            string textoBusqueda = txtConsultar.Text.Trim().ToLower();
            // 2. Verificamos si el usuario no escribió nada en el cuadro de búsqueda.
            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                // Si no hay texto, muestra todos los datos
                dgwPrendas.DataSource = null;
                dgwPrendas.DataSource = AgregarPrenda.Inventario;
                return;
            }

            // Filtrar los productos por nombre (contiene texto)
            var resultados = AgregarPrenda.Inventario
                .Where(a => a.Producto != null && a.Producto.ToLower().Contains(textoBusqueda))
                .ToList();

            // Mostrar resultados en el DataGridView
            dgwPrendas.DataSource = null;
            dgwPrendas.DataSource = resultados;

            if (resultados.Count == 0)
            {
                MessageBox.Show("No se encontraron productos con ese nombre.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void iconbtnEditar_Click(object sender, EventArgs e)
        {
            dgwPrendas.ReadOnly = false;
            MessageBox.Show("Puedes  Editar los valores  desde la tabla", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }
