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
    public class NProducto
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DProducto datos = new DProducto();
            return datos.Listar(valor);
        }


        //Listar los puntos de venta

        public static DataTable ListarPuntosVenta(int opcion, int codigo)
        {
            //crear un objeto de la capa de datos
            DProducto datos = new DProducto();
            return datos.ListarPuntosVenta(opcion, codigo);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, Producto producto, DataTable tabla)
        {
            DProducto datos = new DProducto();





            return datos.Guardar(opcion, producto, tabla);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DProducto datos = new DProducto();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    

    //Mostrar imagen de un producto
     public static byte[] MostrarImagen(int id)
        {
            DProducto datos = new DProducto();
            return datos.MostrarImagen(id);
        }

        //Mostrar imagen por defecto
        public static byte[] MostrarImagenDefecto()
        {
            DProducto datos = new DProducto();
            return datos.MostrarImagenDefecto();
        }
    }
}