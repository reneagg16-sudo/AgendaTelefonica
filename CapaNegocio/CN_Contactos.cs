using System;
using CapaDatos;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Contactos
    {
        //creamos un objeto de la capa de datos para poder usar los metodos correspondientes
        //se crean reglas validas para datos obligatorios
        private CD_Contactos objCDatos = new CD_Contactos();

        //Llamamos a los metodos de CD_Contactos
        public DataTable Mostrar(int IdUsuario, out string mensaje)
        {
            return objCDatos.Mostrar(IdUsuario, out mensaje);
        }

        //Ahora llamo al metodo agregar y le pongo sus respectivas reglas
        public bool Agregar(int IdUsuario, string Nombres, string Apellido, int? Edad, List<string> Numero, out string mensaje)

        //agregamos un if ya que el nombre para agregar es obligatorio
        {
            if (string.IsNullOrWhiteSpace(Nombres))
            {
                mensaje = "Ingrese el nombre de contacto";
                return false;
            }

            //ahora la edad, en este caso la edad puede ser opcional, puede quedar vacia
            if (Edad.HasValue && (Edad.Value < 0 || Edad.Value > 100))
            {
                mensaje = "La edad debe estar entre 0 y 100";
                return false;
            }

            //otra validacion para el telefono que es obligatorio
            List<string> NumerosSinVacio = new List<string>();
            if (Numero != null)
            {
                foreach (string N in Numero)
                {
                    if (!string.IsNullOrWhiteSpace(N))
                        NumerosSinVacio.Add(N.Trim());
                }
            }
            if (NumerosSinVacio.Count == 0)
            {
                mensaje = "Por favor ingrese al menos un telefono";
                return false;
            }

            //ahora si todos los datos estan correctos,los pasamos a la capaDatos
            return objCDatos.Agregar(IdUsuario, Nombres.Trim(), Apellido?.Trim(), Edad, NumerosSinVacio, out mensaje);
        }
           
        

        //Aqui llamo al metodo para modificar, pero solo nombre, apellido, edad, porque modificar un telefono esta en capa negocio telefonos
        public bool Modificar(int IdContacto, int IdUsuario, string Nombres, string Apellido, int? Edad, out string mensaje)
        {
            //obligatorio el campo de nombre
            if (string.IsNullOrWhiteSpace(Nombres)) 
            {
                mensaje = "Ingrese el nombre de contacto";
                return false;
            }

            //la edad tambien la validamos 
            if (Edad.HasValue && (Edad.Value < 0 || Edad.Value > 100))
            {
                mensaje = "La edad debe estar entre 0 y 100.";
                return false;
            }

            //Si esta todo bien sin error, volvemos a llamar a la capa de datos con el obj
            return objCDatos.Modificar(IdContacto, IdUsuario, Nombres.Trim(), Apellido?.Trim(), Edad, out mensaje);

        }

        //hacemos basicamente lo mismo 
        public DataTable Buscar(int IdUsuario, string Texto, out string mensaje)
        {
            // si el cuadro esta vacio, mostramos todos los contactos
            if (string.IsNullOrWhiteSpace(Texto))
            {
                return objCDatos.Mostrar(IdUsuario, out mensaje);
            }

            //Y si hay texto, buscamos las coincidencias correspondientes
            return objCDatos.Buscar(IdUsuario, Texto.Trim(), out mensaje);
        }

        //Y luego el ultimo metodo de eliminar
        public bool Eliminar(int IdContacto, int IdUsuario, out string mensaje)
        {
            return objCDatos.Eliminar(IdContacto, IdUsuario, out mensaje);
        }
    }
}
