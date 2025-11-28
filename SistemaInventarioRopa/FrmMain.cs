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

namespace SistemaInventarioRopa
{
    public partial class FrmMain: Form
    {
       

        public FrmMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RegistarPrenda_Click(object sender, EventArgs e)
        {
            Formularios.AgregarPrenda objetoFrmAgregarVentas = new Formularios.AgregarPrenda();
            objetoFrmAgregarVentas.Show(); 
       }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void IcnConsultarPrenda_Click(object sender, EventArgs e)
        {
            Formularios.ConsultarPrendas objetoFrmConsultarPrendas = new Formularios.ConsultarPrendas();
            objetoFrmConsultarPrendas.Show();
        }

        private void ConsultarStock_Click(object sender, EventArgs e)
        {
            Formularios.ConsultarStock objetoFrmConsultarStock = new Formularios.ConsultarStock();
            objetoFrmConsultarStock.Show();
        }

        private void Ayuda_Click(object sender, EventArgs e)
        {
            string mensaje = "INSTRUCCIONES:\n\n" +
                     "- Para agregar un artículo, completa todos los campos y presiona 'Agregar'.\n" +
                     "- Para buscar, escribe el nombre del producto y haz clic en 'Buscar'.\n" +
                     "- Para editar datos, presiona 'Editar', haz los cambios y guarda.\n" +
                     "- El botón 'Stock' muestra solo el nombre del producto y su cantidad disponible.";

            MessageBox.Show(mensaje, "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
