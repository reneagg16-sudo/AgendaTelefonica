using CapaNegocio;
using System;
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
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void linkIniciosesion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        //creamos un objeto para abrir la clase usuario de la capa negocio ya que nuestro metodo no es estatico.
        CN_Usuarios n_Usuarios = new CN_Usuarios();
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //creamor una variable de tipo booleano para saber si el registro se hizo
            bool registradocorrecto = n_Usuarios.RegistroUsuario
                (
                  txtNombreR.Text,
                  txtUsuarioR.Text,
                  txtContraseñaR.Text,
                  txtConfirmarcontraseña.Text,
                  out string mensaje
                );
            //agg un if para colocar un message.box y que nos muestre si se registro exitosamente
            if (registradocorrecto)
            {
                MessageBox.Show("Usuario registrado exitosamente");
                //para volver al login agregamos un this.close
                this.Close();
            }
            else            
            {
              MessageBox.Show(mensaje);
            }
            
        }
    }
}
