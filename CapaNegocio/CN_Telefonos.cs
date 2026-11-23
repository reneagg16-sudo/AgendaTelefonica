using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class CN_Telefonos
    {
      //usamos el objeto
        private CD_Telefonos objCDatos = new CD_Telefonos();

        public DataTable MostrarTelefono(int IdContacto, out string mensaje)
        {
            if (IdContacto <= 0)
            {
                mensaje = "Seleccione un contacto válido.";
                return new DataTable();
            }

            return objCDatos.MostrarTelefono(IdContacto, out mensaje);
        }

        public bool AgregarTelefono(int IdContacto, string Numero, out string mensaje)
        {    
            //validando el contacto
            if (IdContacto <= 0)
            {
                mensaje = "Seleccione un contacto válido.";
                return false;
            }

            //Aqui validando para que el numero no este vacio
            if (string.IsNullOrWhiteSpace(Numero))
            {
                mensaje = "Ingrese un número de teléfono.";
                return false;
            }

            //Quita espacios extras y guarda ya limpio en numerosunEspacio
            string numeroSinEspacio = Numero.Trim();

            //Agregamos condicion para que no se excedan mas de 15 caracteres
            if (numeroSinEspacio.Length > 15)
            {
                mensaje = "El número no puede tener más de 15 caracteres";
                return false;
            }

            return objCDatos.AgregarTelefono(IdContacto, numeroSinEspacio, out mensaje);
        }

        public bool ModificarTelefono(int IdTelefonos, string Numero, out string mensaje)
        {   //Aqui valido el telefono su Id
            if (IdTelefonos <= 0)
            {
                mensaje = "Seleccione un teléfono valido";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Numero))
            {
                mensaje = "Ingrese un número de teléfono.";
                return false;
            }

            string numeroLimpio = Numero.Trim();

            if (numeroLimpio.Length > 15)
            {
                mensaje = "El número no puede tener más de 15 caracteres";
                return false;
            }

            return objCDatos.ModificarTelefono(IdTelefonos, numeroLimpio, out mensaje);
        }

        //Y ahora el metodo eliminar, llamando siempre a capa datos telefono
        public bool EliminarTelefono(int IdTelefonos, int IdContacto, out string mensaje)
        {
            //ambos tienen que ser mayores que 0 para poder eliminar
            if (IdTelefonos <= 0 || IdContacto <= 0)
            {
                mensaje = "Seleccione un contacto y un teléfono válidos.";
                return false;
            }

            return objCDatos.EliminarTelefono(IdTelefonos, IdContacto, out mensaje);
        }
    }
}
