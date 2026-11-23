using System;
using CapaDatos;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Usuarios
    {
        private CD_Usuarios objetoCD = new CD_Usuarios();

        //llamamos los metodos de la CD_Usuarios
        public bool RegistroUsuario(string nombre, string usuario, string contraseña, string confirmarContraseña, out string mensaje)
        {
            mensaje = string.Empty;
          //Agregamos reglas para que ningun campo este vacio, para que contraseña sea igual que la confirmacion y por si el campo de la contraseña es mayor al requerido.
            try
            {
             if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña) || string.IsNullOrWhiteSpace(confirmarContraseña))
                {
                    mensaje = "Complete todos los campos";
                    return false;
                }

             if (contraseña.Length > 50)
                {
                    mensaje = "La contraseña no puede ser mayor que 50 caracteres";
                    return false;
                }
             if (contraseña != confirmarContraseña)
                {
                    mensaje = "Las contraseñas no coinciden";
                    return false;
                }
             if (nombre.Trim().Length > 50)
                {
                    mensaje = "El nombre no puede ser mayor de 50 caracteres";
                    return false;
                }
             if (usuario.Trim().Length > 50)
                {
                    mensaje = "El usuario no puede ser mayor a 50 caracteres";
                    return false;
                }
             //llamamos a la capa datos
             return objetoCD.RegistroUsuario(nombre.Trim(), usuario.Trim(), contraseña, out mensaje);
            }
            catch (Exception ex) 
            {
            mensaje = "Error de registro: " + ex.Message;
             return false;
            }

        }


        public int IniciarSesion(String usuario, String contraseña, out String mensaje)
        {
          mensaje = "";
            try 
            {
             if(string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña))
                {
                    mensaje = "Complete todos los campos correctamente";
                    return 0;
                }
                //llamo a la capa de datos con int
                int IdUsuario = objetoCD.IniciarSesion(usuario, contraseña, out  mensaje );
             if (IdUsuario <= 0)
                {
                    if (string.IsNullOrWhiteSpace(mensaje))
                    mensaje = "el usuario o la contraseña son incorrectas";
                    return 0;
                }

                    return IdUsuario;
            }

            catch (Exception ex ) 
            {
                mensaje = "Error en capa negocio: " + ex.Message;
                return 0;
            }
            
   
        }



    }  
}   


