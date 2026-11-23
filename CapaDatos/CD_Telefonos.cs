using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaDatos
{
    public class CD_Telefonos
    {
        //Abrimos la conexion
        private CD_Conexion Conexion = new CD_Conexion();

        //Muestra los telefonos de un contacto, uno por fila, para llenar el ComboBox
        public DataTable MostrarTelefono(int IdContacto, out string mensaje)
        {
            //creamos la tabla vacia donde se guardaran los resultados
            DataTable tabla = new DataTable();
            try
            {
                //crea el comando y conecta a la base de datos
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                //Se usa un select para pedir el Id y el Numero de los telefonos del contacto
                comando.CommandText = "SELECT IdTelefonos, Numero FROM Telefonos WHERE IdContacto = @IdContacto";
                //siempre agregamos parametros para evitar inyeccion SQL
                comando.Parameters.AddWithValue("@IdContacto", IdContacto);
                comando.CommandType = CommandType.Text;

                //ejecuta el select para abrir el lector leer, para leer las filas encontradas
                SqlDataReader leer = comando.ExecuteReader();
                //Agarra los datos que encontro leer y los mete en la tabla
                tabla.Load(leer);
                //Y aqui cierra el lector para no dejar cosas abiertas.
                leer.Close();
                mensaje = "";
            }
            catch (Exception ex)
            {
                mensaje = "Error al mostrar teléfonos: " + ex.Message;
            }
            finally
            {
                Conexion.CerrarConexion();
            }
            return tabla;
        }

        //hacemos el metodo de agregar telefono para agg un nuevo telefono a un contacto ya guardado
        public bool AgregarTelefono(int IdContacto, string Numero, out string mensaje)
        {
            //se hace lo mismo que en todos los metodos, conexion, parametros, siempre con atrapa errores.
            try
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                comando.CommandType = CommandType.Text;

                comando.CommandText = "INSERT INTO Telefonos (IdContacto, Numero) VALUES (@IdContacto, @Numero)";
                comando.Parameters.AddWithValue("@IdContacto", IdContacto);
                comando.Parameters.AddWithValue("@Numero", Numero);
                comando.ExecuteNonQuery();

                mensaje = "Telefono agregado exitosamente";
                return true;

            }
            catch (Exception ex)
            {
                mensaje = "Error al agregar teléfono: " + ex.Message;
                return false;
            }
            finally
            {
                Conexion.CerrarConexion();
            }
        }

        //Agregamos metodo de modificarTelefono
        public bool ModificarTelefono(int IdTelefonos, string Numero, out string mensaje)
        {
            try
            {   //Siempre creamos el comando y o conectamos a la base de datos
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                comando.CommandType = CommandType.Text;

                //aqui hacemos un update y con la condicion where se limitaria el cambio a una sola fila
                comando.CommandText = "UPDATE Telefonos SET Numero = @Numero WHERE IdTelefonos = @IdTelefonos";
                //siempre los parametros
                comando.Parameters.AddWithValue("@Numero", Numero);
                comando.Parameters.AddWithValue("@IdTelefonos", IdTelefonos);

                int filasAfectadas = comando.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    mensaje = "No se encontró el teléfono";
                    return false;
                }

                mensaje = "Teléfono modificado exitosamente";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = "Error al modificar el telefono:" +ex.Message;
                return false;
            }
            finally
            {
                Conexion.CerrarConexion();
            }

        }

        //Agregamos el metodo eliminarTelefono
        public bool EliminarTelefono(int IdTelefonos, int IdContacto, out string mensaje)
        {
            try
            {
                //creamos comando y conectamos a la BD
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                comando.CommandType = CommandType.Text;

                //Agregamos un delete con 3 condiciones, escoger el telefono exacto, que ese contacto si pertenezca al IdContacto y que con la subconsulta el contacto tenga mas de un telefono
                comando.CommandText = @"DELETE FROM Telefonos
                                      WHERE IdTelefonos = @IdTelefonos
                                      AND IdContacto = @IdContacto
                                      AND (SELECT COUNT(*) FROM Telefonos WHERE IdContacto = @IdContacto) > 1";
                comando.Parameters.AddWithValue("@IdTelefonos", IdTelefonos);
                comando.Parameters.AddWithValue("@IdContacto", IdContacto);

                //revisamos las filas afectadas
                int filasAfectadas = comando.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    mensaje = "No se pudo eliminar porque el contacto debe tener al menos un teléfono";
                    return false;
                }
                mensaje = "Telefono eliminado con éxito";
                return true;
            }
            catch (Exception ex)
            {
                mensaje = "Error al eliminar teléfono: " + ex.Message;
                return false;
            }
            finally
            {
                Conexion.CerrarConexion();
            }
        }
    }
}

      
               
         
