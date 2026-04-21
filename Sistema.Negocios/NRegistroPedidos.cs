using Sistema.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NRegistroPedidos

    {
        public static DataTable EstadoTurnoPuntoVenta(int codigo)
        {
            DRegistroPedidos datos = new DRegistroPedidos();
            return datos.EstadoTurnoPuntoVenta(codigo);
        }

        public static DataTable MostrarMesas(int codigo)
        {
            DRegistroPedidos datos = new DRegistroPedidos();
            return datos.MostrarMesas(codigo);

        }

        public static byte[] ImagenEstadoMesa(int codigo)
        {
            DRegistroPedidos datos = new DRegistroPedidos();
            return datos.ImagenEstadoMesa(codigo);
        }
    }
}