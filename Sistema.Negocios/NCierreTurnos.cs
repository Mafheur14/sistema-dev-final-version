using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Datos;

namespace Sistema.Negocios
{
    public class NCierreTurnos
    {
        public static string AbrirTurno(string fecha, int codigoPV, int codigoTurno)
        {
            DCierreTurnos datos = new DCierreTurnos();
            return datos.AbrirTurno(fecha, codigoPV, codigoTurno);
        }

        public static string CerrarTurno(string fecha, int codigoPV, int codigoTurno)
        {
            DCierreTurnos datos = new DCierreTurnos();
            return datos.CerrarTurno(fecha, codigoPV, codigoTurno);
        }

    }
}
