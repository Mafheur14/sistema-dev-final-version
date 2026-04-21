using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NPuntoVenta
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DPuntoVenta datos = new DPuntoVenta();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DPuntoVenta datos = new DPuntoVenta();
            PuntoVenta puntoVenta = new PuntoVenta();

            puntoVenta.CodigoPV = codigo;
            puntoVenta.DescripcionPV = descripcion;

            return datos.Guardar(opcion, puntoVenta);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DPuntoVenta datos = new DPuntoVenta();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    }
}
