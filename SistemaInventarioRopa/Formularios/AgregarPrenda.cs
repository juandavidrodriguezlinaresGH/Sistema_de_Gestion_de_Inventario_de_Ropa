using SistemaInventarioRopa.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;

namespace SistemaInventarioRopa.Formularios
{
    public partial class AgregarPrenda: Form
    {
        public static List<Articulos> Inventario = new List<Articulos>();

        public AgregarPrenda()
        {
            InitializeComponent();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
           // Condicion donde se muestra un mensaje de confirmacion para cambiar de formulario o quedarse en el acutual

           
           
             
            DialogResult result = MessageBox.Show("¿Deseas Regresar al inventario ?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Abrir el nuevo formulario
                var form = new FrmMain();
                //this.Close();
                form.Show();
                


            }


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones simples
                if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                    throw new Exception("El código es obligatorio.");

                var art = new Articulos
                {
                    Codigo = txtCodigo.Text,
                     Producto =txtPrducto.Text,
                     Descripcion = txtDescripcion.Text,
                     Talla = cbxTalla.SelectedItem?.ToString(),
                     Unidades = int.Parse(txtUnidades.Text),
                    Stock = txtStock.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                     Fecha = dtpFechaReg.Value,


                };
                AgregarPrenda.Inventario.Add(art);
                MessageBox.Show("Artículo agregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Cantidad o precio con formato incorrecto.\n" + fe.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarPrenda_Load(object sender, EventArgs e)
        {

        }
    }
    }

