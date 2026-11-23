using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AgendaTelefonica
{
    public partial class FrmPrincipal : Form

    {
        CN_Contactos N_Contactos = new CN_Contactos();
        private int IdContactoGuardado = 0;
        private string nombreselec = "";
        private string apellidoselect = "";
        private string edadselec = "";
        public FrmPrincipal()
        {
            InitializeComponent();
        }


        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            MostrarContactos();
        }
        private void MostrarContactos()
        {
            DataTable tabla = N_Contactos.Mostrar(SesionDeUsuario.IdUsuario, out string mensaje);

            if (mensaje != "")
            {
                MessageBox.Show(mensaje);
                return;
            }
            dgvContactos.DataSource = tabla;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            MostrarContactos();
        }

        private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evita fallos si se hace clic en el encabezado de columna o fuera de filas válidas
            if (e.RowIndex >= 0 && e.RowIndex < dgvContactos.Rows.Count)
            {
                DataGridViewRow fila = dgvContactos.Rows[e.RowIndex];

                // Guarda el ID del contacto seleccionado (ajusta el nombre de columna si en tu BD es Id_Contacto)
                if (fila.Cells["IdContacto"].Value != null && fila.Cells["IdContacto"].Value != DBNull.Value)
                {
                    IdContactoGuardado = Convert.ToInt32(fila.Cells["IdContacto"].Value);
                }

                // Pasa los valores a tus TextBox (ajusta los nombres de columnas y controles a los tuyos)
                nombreselec = fila.Cells["Nombres"].Value?.ToString() ?? string.Empty;
                apellidoselect = fila.Cells["Apellido"].Value?.ToString() ?? string.Empty;
                edadselec = fila.Cells["Edad"].Value?.ToString() ?? string.Empty;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAgregarModifcar frm = new FrmAgregarModifcar();

            frm.IdContacto = 0;
            frm.ShowDialog();
            MostrarContactos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (IdContactoGuardado <= 0)
            {
                MessageBox.Show("Por favor seleccione un contacto de la tabla");
                return;
            }

            FrmAgregarModifcar frm = new FrmAgregarModifcar();
            frm.IdContacto = IdContactoGuardado;
            frm.ContactoNombre = nombreselec;
            frm.ApellidoContacto = apellidoselect;
            frm.EdadContacto = edadselec;
            frm.ShowDialog();

            //al cerrar, volvemos a cargar el dgv
            MostrarContactos();
            IdContactoGuardado = 0;
        }

        //creamos un metodo de busqueda para despues llamarlo en el boton
        private void BuscadorContactos()
        {
          DataTable tabla = N_Contactos.Buscar(SesionDeUsuario.IdUsuario, txtBuscar.Text, out string mensaje);

            if (mensaje != "")
            {
                MessageBox.Show(mensaje);
                return;
            }

            dgvContactos.DataSource = tabla;

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscadorContactos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Se le agrega un if porque tiene que haber un contacto seleccionado
            if (IdContactoGuardado <= 0)
            {
                MessageBox.Show("Por favor seleccione un contacto de la tabla");
                return;
            }
             //Tambien mostramos un mensaje donde el usuario puede reconfirma su accion
             DialogResult resultado = MessageBox.Show("¿Seguro que deseas eliminar este contacto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resultado != DialogResult.Yes)
                return;

            //y tanto capa datos y negocio tendran que borrar el contacto
            bool ok = N_Contactos.Eliminar(IdContactoGuardado, SesionDeUsuario.IdUsuario, out string mensaje);
            MessageBox.Show(mensaje);

            //Recargamos el dgv para confirmar si se elimino
            if (ok)
            {
                MostrarContactos();
                IdContactoGuardado = 0;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult confirmacion = MessageBox.Show("¿Esta seguro de salir de la agenda?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //entonces si la respuesta es si 
            if (confirmacion == DialogResult.Yes)
            {
                SesionDeUsuario.IdUsuario = 0;
                this.Close();
            }
        }
    }

}

