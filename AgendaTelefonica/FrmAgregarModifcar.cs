using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaTelefonica
{
    public partial class FrmAgregarModifcar : Form
    {
        public int IdContacto { get; set; } = 0;
        public string ContactoNombre { get; set; } = "";
        public string ApellidoContacto { get; set; } = "";
        public string EdadContacto { get; set; } = "";

        CN_Telefonos n_Telefonos = new CN_Telefonos();
        public FrmAgregarModifcar()
        {
            InitializeComponent();
        }

        //creamos un metodo para que consulte los telefonos del contacto y asi cargarlos en el combobox
        private void TelefonosCmb(int IdContacto)
        {
         //creamos una variable de texto vacia para recibir un mensaje por si algo falla
         string mensaje = string.Empty;
        //luego llamamos a la capa de datos negocio, para consultar los telefonos del contacto
        DataTable dtTelefonos = n_Telefonos.MostrarTelefono(IdContacto, out mensaje);

        //agregamos una condicion si hubo un error en las consultas
           if (!string.IsNullOrEmpty(mensaje))
           {
               MessageBox.Show(mensaje);
               return;
           }
           

           cmbNumerosAM.DisplayMember = "Numero";
           cmbNumerosAM.ValueMember = "IdTelefonos";
           cmbNumerosAM.DataSource = dtTelefonos;
        }


        private void FrmAgregarModifcar_Load(object sender, EventArgs e)
        {
            if (IdContacto > 0)
            {
                txtNombreAM.Text = ContactoNombre;
                txtApellidoAM.Text = ApellidoContacto;
                txtEdadAM.Text = EdadContacto;
                TelefonosCmb(IdContacto);
            }
        }


        private void btnModificarAM_Click(object sender, EventArgs e)
        {
            //Vemos si hay un contacto seleccionado para modificar, por eso la condicion, de si es menor que 0 se muestra ese messagebox.
            if (IdContacto <= 0 )
            {
                MessageBox.Show("No tienes un contacto seleccionado");
                return;
            }
            //si la edad esta la convertimos a null porque por si el usuario no ingresa nada, y si escribe letras se  le pondra en pantalla un mensaje que diga que solo se permiten valores enteros
            int? edad = null;
            if (!string.IsNullOrWhiteSpace(txtEdadAM.Text))
            {
                if (!int.TryParse(txtEdadAM.Text.Trim(), out int edadNumerica))
                { 
                MessageBox.Show("Por favor ingrese una edad que sea valida");
                return;
                }
                //si el numero es valido se guarda
                edad = edadNumerica;
                
            }
            //Llamamos a la capa de negocio
            //Reunimos los datos (id, usuario en sesion, textos y edad) y se los pasamos a negocio, que los valida y guarda
            CN_Contactos n_Contactos = new CN_Contactos();
            bool ok = n_Contactos.Modificar(IdContacto, SesionDeUsuario.IdUsuario, txtNombreAM.Text, txtApellidoAM.Text, edad, out string mensaje);

            MessageBox.Show(mensaje);
            if (ok)
            {
                this.Close();
            }
        }

        private void btnGuardarAM_Click(object sender, EventArgs e)
        {
            //Si ya hay un contacto cargado el formulario estara en modo modificar
            if (IdContacto > 0)
            {
                MessageBox.Show("Este contacto ya existe. Usa el botón Modificar");
                return;
            }
            //Hacemos lo mismo que haciamos en modificar con la edad
            int? edad = null;
            if (!string.IsNullOrWhiteSpace(txtEdadAM.Text))
            {
                if (!int.TryParse(txtEdadAM.Text.Trim(), out int edadNumerica))
                {
                    MessageBox.Show("Por favor ingrese una edad que sea valida");
                    return;
                }
                edad = edadNumerica;
            }

            //El telefono tiene que ser obligatorio
            if (string.IsNullOrWhiteSpace(txtNumerosAM.Text))
            {
                MessageBox.Show("Ingrese un teléfono.");
                return;
            }

            //La CD recibe una lista, pero solo para un numero
            List<string> numeros = new List<string>();
                numeros.Add(txtNumerosAM.Text.Trim());

            //enviamos el dato a la capa de negocio para que los guarde y valide siempre
            CN_Contactos n_Contactos = new CN_Contactos();
            bool ok = n_Contactos.Agregar(SesionDeUsuario.IdUsuario, txtNombreAM.Text,
                                          txtApellidoAM.Text, edad, numeros, out string mensaje);
            MessageBox.Show(mensaje);

            //y cerramos si se guardaron bien
            if (ok) 
            { 
                this.Close();
            }

        }

        private void cmbNumerosAM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumerosAM.SelectedValue != null)
            {
                //Pasamos el numero elegido al TextBox para poder editarlo
                txtNumerosAM.Text = cmbNumerosAM.Text;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (n_Telefonos.AgregarTelefono(IdContacto, txtNumerosAM.Text, out string mensaje))
            {
                MessageBox.Show(mensaje);
                txtNumerosAM.Clear();
                TelefonosCmb(IdContacto);
            }
            else MessageBox.Show(mensaje );
        }

        private void btnCambiarAM_Click(object sender, EventArgs e)
        {
            if (cmbNumerosAM.SelectedValue == null || !int.TryParse(cmbNumerosAM.SelectedValue.ToString(), out int idTelefonos)) return;

            if (n_Telefonos.ModificarTelefono(idTelefonos, txtNumerosAM.Text, out string mensaje))
            {
                MessageBox.Show(mensaje);
                txtNumerosAM.Clear();
                TelefonosCmb(IdContacto);
            }
            else MessageBox.Show(mensaje);
        }

        private void btnQuirarAM_Click(object sender, EventArgs e)
        {
            if (cmbNumerosAM.SelectedValue == null || !int.TryParse(cmbNumerosAM.SelectedValue.ToString(), out int IdTelefonos)) return;

            if (n_Telefonos.EliminarTelefono(IdTelefonos, IdContacto, out string mensaje))
            {
                MessageBox.Show(mensaje);
                txtNumerosAM.Clear();
                TelefonosCmb(IdContacto);
            }
            else MessageBox.Show(mensaje);
        }
        
    }
}


