using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaTelefonica
{
    public static class SesionDeUsuario
    {
        public static int IdUsuario { get; set; }
        public static string Nombres { get; set; }
        public static string Usuario { get; set; }

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            Nombres = null;
            Usuario = null;
        }
    }
}
