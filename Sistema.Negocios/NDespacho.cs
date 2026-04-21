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
    public class NDespacho
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DDespacho datos = new DDespacho();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DDespacho datos = new DDespacho();
            Despacho despacho = new Despacho();

            despacho.CodigoAD = codigo;
            despacho.DescripcionAD = descripcion;

            return datos.Guardar(opcion, despacho);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DDespacho datos = new DDespacho();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    }
}
