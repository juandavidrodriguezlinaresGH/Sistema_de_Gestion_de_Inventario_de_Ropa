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
    public partial class ConsultarStock: Form
    {
       

        public ConsultarStock()
        {
            InitializeComponent();
        }

        private void ConsultarStock_Load(object sender, EventArgs e)
        {
            MostrarStockYproducto();
        }

        private void MostrarStockYproducto() {
            // Creamos una nueva lista anónima con solo los campos que queremos mostrar
            var datosFiltrados = AgregarPrenda.Inventario
                .Select(a => new
                {
                    Producto = a.Producto,
                    Stock = a.Stock
                })
                .ToList();

            // Asignamos esa lista como origen de datos del DataGridView
            dgwPrendas.DataSource = null; // Limpiamos primero
            dgwPrendas.DataSource = datosFiltrados;

            // Hacemos que las celdas no se puedan editar
            dgwPrendas.ReadOnly = true;

        }
        private void iconBtnBuscarStock_Click(object sender, EventArgs e)
        {
            // 1. Guardamos el texto que el usuario escribió en la caja de búsqueda (txtBuscar)
            // y lo pasamos a minúsculas para evitar problemas con mayúsculas/minúsculas al comparar.
            string textoBusqueda = txtConsultarStock.Text.Trim().ToLower();
            // 2. Verificamos si el usuario no escribió nada en el cuadro de búsqueda.
            if (string.IsNullOrWhiteSpace(textoBusqueda))
            {
                MostrarStockYproducto();
                return;
            }

            // Filtrar los productos que contienen el texto buscado
            var resultados = AgregarPrenda.Inventario
                .Where(a => a.Producto != null && a.Producto.ToLower().Contains(textoBusqueda))
                .Select(a => new
                {
                    NombreProducto = a.Producto,
                    StockDisponible = a.Stock
                })
                .ToList();

            // Mostrar resultados en el DataGridView
            dgwPrendas.DataSource = null;
            dgwPrendas.DataSource = resultados;
            dgwPrendas.ReadOnly = true;

            // Si no se encontró ningún resultado
            if (resultados.Count == 0)
            {
                MessageBox.Show("No se encontraron productos con ese nombre.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
    }
}
