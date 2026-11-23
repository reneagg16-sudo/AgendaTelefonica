using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CD_Contactos
    {
        //Abrimos conexion
        private CD_Conexion Conexion = new CD_Conexion();

        public DataTable Mostrar(int IdUsuario, out string mensaje)
        {
            DataTable tabla = new DataTable();
            mensaje = "";

            try
            {
                
                //Comandos para mostrar Contactos
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                //Agregamos una consulta LEFT JOIN para que nos muestre en el dgv de las tablas que queremos
                comando.CommandText = @"SELECT C.IdContacto, C.Nombres, C.Apellido, C.Edad, 
                                       STRING_AGG(T.Numero, ', ') AS Telefonos
                                       FROM Contactos C
                                       LEFT JOIN Telefonos T ON C.IdContacto = T.IdContacto
                                       WHERE C.IdUsuario = @IdUsuario
                                       GROUP BY C.IdContacto, C.Nombres, C.Apellido, C.Edad";
                //Se agregan parametros
                comando.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                comando.CommandType = CommandType.Text;

                SqlDataReader leer = comando.ExecuteReader();
                tabla.Load(leer);
                leer.Close();
              
            }
            catch (Exception ex)
            {
                mensaje = "Error al mostrar:" + ex.Message;
            }
            finally
            {
                Conexion.CerrarConexion();

            }
            return tabla;
        }

        //Hacemos el metodo Agregar
        //agregamos una lista porque en el caso de los telefonos, un contacto puede tener varios telefonos.
        public bool Agregar(int IdUsuario, string Nombres, string Apellido, int? Edad, List<string> Numero, out string mensaje)
        {

            if (Numero == null || !Numero.Any(n => !string.IsNullOrWhiteSpace(n)))
            {
                mensaje = "Debe ingresar un número";
                return false;
            }
            //Declaro la transaccion fuera del try pra usarla en todo el metodo y pueda estar disponible en el cath sin errores de compilacion.
            SqlTransaction trans = null;
            try
            {
                //abrimos conexion a la BD y la guardo en CN, luego llamamos a begintransaccion() para crear el objeto de transaccion y guardarlo en la variable trans
                SqlConnection CN = Conexion.AbrirConexion();
                trans = CN.BeginTransaction();

                SqlCommand comando = new SqlCommand();
                comando.Connection = CN;
                comando.Transaction = trans;
                comando.CommandType = CommandType.Text;

                //insertamos contactos
                comando.CommandText = @"INSERT INTO Contactos (IdUsuario, Nombres, Apellido, Edad) VALUES (@IdUsuario, @Nombres, @Apellido, @Edad); SELECT SCOPE_IDENTITY();";

                //Agregamos los parametros 
                comando.Parameters.AddWithValue("@IdUsuario", IdUsuario);
                comando.Parameters.AddWithValue("@Nombres", Nombres);
                comando.Parameters.AddWithValue("@Apellido", string.IsNullOrWhiteSpace(Apellido) ? (object)DBNull.Value : Apellido.Trim());
                comando.Parameters.AddWithValue("@Edad", Edad.HasValue ? (object)Edad.Value : DBNull.Value);

                //el comando executeScalar funciona para devolver el primer valor, como del scope_identity
                int IdContactoGenerado = Convert.ToInt32(comando.ExecuteScalar());

                //insertando telefonos
                comando.CommandText = "INSERT INTO Telefonos (IdContacto, Numero) VALUES (@IdContacto, @Numero);";

                //Agregamos un bucle para que recorra cada numero de la lista
                foreach (string numero in Numero)
                {
                    if (string.IsNullOrWhiteSpace(numero)) continue;    
                    comando.Parameters.Clear();
                    comando.Parameters.AddWithValue("@IdContacto", IdContactoGenerado);
                    comando.Parameters.AddWithValue("@Numero", numero.Trim());
                    comando.ExecuteNonQuery();
                }
                //el commit guarda toda la transaccion definitivamente
                trans.Commit();
                mensaje = "Contacto agregado con éxito";
                return true;
            }
            catch (Exception ex)
            {
                //Esto deshace todos los cambios hechos de la transaccion para que no queden datos a medias
                trans?.Rollback();
                mensaje = "Error al agregar:" + ex.Message;
                return false;
            }
            finally
            {
                Conexion.CerrarConexion();
            }

        }

        //Hacemos el método de modificar
        public bool Modificar(int IdContacto, int IdUsuario, string Nombres, string Apellido, int? Edad, out string mensaje)
        {
            try
            {
                SqlConnection CN = Conexion.AbrirConexion();
                SqlCommand comando = new SqlCommand();
                comando.CommandType = CommandType.Text;
                comando.Connection = CN;


                //Modificamos datos de contacto
                //Hacemos un update para indicar que tabla modificar
                comando.CommandText = @"UPDATE Contactos
                                    SET Nombres = @Nombres, Apellido = @Apellido, Edad = @Edad
                                    WHERE IdContacto = @IdContacto AND IdUsuario = @IdUsuario";
                comando.Parameters.AddWithValue("@Nombres", Nombres);
                comando.Parameters.AddWithValue("@Apellido", string.IsNullOrWhiteSpace(Apellido) ? (object)DBNull.Value : Apellido.Trim());
                comando.Parameters.AddWithValue("@Edad", Edad.HasValue ? (object)Edad.Value : DBNull.Value);
                comando.Parameters.AddWithValue("@IdContacto", IdContacto);
                comando.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                int filasAfectadas = comando.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    mensaje = "No se encontró el contacto.";
                    return false;
                }
                    mensaje = "Contacto modificado con éxito";
                    return true;

            }
            catch (Exception ex)
            {
                mensaje = "Error al modificar contacto: " + ex.Message;
                return false;
            }
            finally
            {
                Conexion.CerrarConexion();
            }
        }

        //hacemos el metodo buscar
       public DataTable Buscar ( int IdUsuario, string Texto,  out string mensaje)
        {
            DataTable tabla = new DataTable();

            try
            {
                SqlConnection CN = Conexion.AbrirConexion();
                SqlCommand comando = new SqlCommand();
                comando.Connection = CN;

                //Unimos amblas tablas para buscar por un filtro, que en este caso seria el LIKE que nos busca coincidencias, el like busca coincidencias, el collate ignora las mayusculas y tildes
                //el letf join trae los telefonos y el string agg  los junta, con concatenar evitamos que desaparezcan los contactos sin un apellido, ya que apellido es null
                comando.CommandText = @"SELECT C.IdContacto, C.Nombres, C.Apellido, C.Edad,
                                       STRING_AGG(T.Numero, ', ') AS Telefonos
                                       FROM Contactos C
                                       LEFT JOIN Telefonos T ON C.IdContacto = T.IdContacto
                                       WHERE C.IdUsuario = @IdUsuario
                                       AND CONCAT(C.Nombres, ' ', C.Apellido) COLLATE Latin1_General_CI_AI LIKE @Texto
                                       GROUP BY C.IdContacto, C.Nombres, C.Apellido, C.Edad"; 
                comando.Parameters.AddWithValue ("@IdUsuario", IdUsuario);
                //Los % buscan el texto en cualquier coincidencia
                comando.Parameters.AddWithValue("@Texto", "%" + Texto + "%");
                comando.CommandType = CommandType.Text;

                //Se ejecuta la consulta y llena la tabla
                SqlDataReader leer = comando.ExecuteReader();
                tabla.Load(leer);
                leer.Close();
                mensaje = "";
          
            }
            catch (Exception ex)
            {
              mensaje = "Error al buscar:" + ex.Message;
            }
            finally
            { 
                Conexion.CerrarConexion ();
            }
            return tabla;
        }


        //Agregamos el metodo eliminar, para este caso no se hace mucho porque en sql server teniamos el borrado en cascada
        public bool Eliminar(int IdContacto, int IdUsuario, out string mensaje)
        {
            try
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = Conexion.AbrirConexion();
                comando.CommandType = CommandType.Text;

                //agregamos la instruccion sql para borrar fila de la tabla Contactos
                comando.CommandText = "DELETE FROM Contactos WHERE IdContacto = @IdContacto AND IdUsuario = @IdUsuario";

                //agregamos parametros para asi siempre evitar inyeccion SQl
                comando.Parameters.AddWithValue("@IdContacto", IdContacto);
                comando.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                //agregamos una variable para verificar la cantidad de filas que modifico el delete y agregamos un if por si no se afecto ninguna fila.
                int filasAfectadas = comando.ExecuteNonQuery();
                if (filasAfectadas == 0)
                {
                    mensaje = "No se encontró el contacto.";
                    return false;
                }

                mensaje = "Contacto eliminado con éxito";
                return true;
            }

            catch (Exception ex)
            {
                mensaje = "Error al eliminar contactos:" + ex.Message;
                return false;
            }
            finally 
            {
                Conexion.CerrarConexion();
            }
        }
    } 
}

    

