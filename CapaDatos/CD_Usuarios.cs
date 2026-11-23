using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Usuarios
    {
        //Primero vamos a llamar a nuestra clase CD_Conexion
        private CD_Conexion Conexion = new CD_Conexion();

        //creamos metodos de registro y de login
        public bool RegistroUsuario(string Nombre, string usuario, string contraseña, out string mensaje)
        {
            mensaje = string.Empty;
            // Empezamos con false para que cuando se de click al btnRegistrar se active y sea true
            bool result = false;

            try
            {
                //abrimos un using que permitira abrir y cerrar la conexion sin necesidad de hacerlo manualmente
                using (SqlConnection CN = Conexion.AbrirConexion())
                {
                    //Aqui se prepara la instruccion que queremos ejecutar
                    string query = "INSERT INTO Usuarios (Nombre, Usuario, Contraseña) VALUES (@Nombre, @Usuario, @Contraseña)";

                    using (SqlCommand comando = new SqlCommand(query, CN))
                    {
                        comando.Parameters.AddWithValue("@Nombre", Nombre);
                        comando.Parameters.AddWithValue("@Usuario", usuario);
                        comando.Parameters.AddWithValue("@Contraseña", contraseña);
                        //Agregamos una condicion para saber si se realizo la operacion 
                        int filasAfectadas = comando.ExecuteNonQuery();
                        if (filasAfectadas > 0)
                        {
                            result = true;
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                mensaje = "Error al registrar: " + ex.Message;
            }
            return result;
        }

        public int IniciarSesion(String usuario, String contraseña, out string mensaje)
        {  
            mensaje = string.Empty;
            //Hacemos un proceso similar al de registroUsuario
            int UsuarioSesion = 0;

            try
            {
                using (SqlConnection CN = Conexion.AbrirConexion())
                {
                    String query = "SELECT IdUsuario FROM Usuarios WHERE Usuario = @Usuario AND Contraseña = @Contraseña";

                    using (SqlCommand comando = new SqlCommand(query, CN))
                    {
                        comando.Parameters.AddWithValue("@Usuario", usuario);
                        comando.Parameters.AddWithValue("@Contraseña", contraseña);

                        //Agregamos un objeto porque no se sabe el tipo de dato que puede buscar
                        object result = comando.ExecuteScalar();
                        //Agregamos una condicion y colocamos un operador logico donde ambas condiciones sean verdaderas
                        if (result != null && result != DBNull.Value)
                        {
                            UsuarioSesion = Convert.ToInt32(result);
                        }
                        else
                        {
                            mensaje = "El usuario o contraseña son incorrectos";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = "Error al iniciar sesion: " + ex.Message;
            }
            return UsuarioSesion;

        }
    }
}






