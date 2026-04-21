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
    public class NMesas
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DMesas datos = new DMesas();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion, int codigoPV)
        {
            DMesas datos = new DMesas();
            Mesas mesas = new Mesas();

            mesas.CodigoME = codigo;
            mesas.DescripcionME = descripcion;
            mesas.CodigoPV = codigoPV;

            return datos.Guardar(opcion, mesas);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DMesas datos = new DMesas();
            return datos.Eliminar(id);
        }


        //validar si un punto de venta existe
    }
}
