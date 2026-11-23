using System;
using CapaNegocio;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaTelefonica
{
    public partial class FrmLogin : Form
    {
        CN_Usuarios n_Usuarios = new CN_Usuarios();
        public FrmLogin()
        {
            InitializeComponent();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
        }

        private void lblContraseña_Click(object sender, EventArgs e)
        { 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void linkRegistrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegistro ventanaRegistro = new FrmRegistro();
            ventanaRegistro.ShowDialog();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            //primero la capa de negocio nos validara el campo
            int IdUsuario = n_Usuarios.IniciarSesion(txtUsuario.Text, txtContraseña.Text, out string mensaje);

            if (IdUsuario > 0)
            {
                //guardamos los datos para que los lean los frm
                SesionDeUsuario.IdUsuario = IdUsuario;
                SesionDeUsuario.Usuario = txtUsuario.Text;

                //abrimos el form principal
                FrmPrincipal principal = new FrmPrincipal();
                //este evento de formClosed es cuando se cierra el frm principal
                //este += asigna y suma, es decir una accion suscrita (metodo registrado para ejecutarse) 
                principal.FormClosed += (s, args) => this.Close();
                principal.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
