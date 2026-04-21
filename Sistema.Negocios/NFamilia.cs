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
    public class NFamilia
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DFamilia datos = new DFamilia();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DFamilia datos = new DFamilia();
            Familia familia = new Familia();

            familia.CodigoFA = codigo;
            familia.DescripcionFA = descripcion;

            return datos.Guardar(opcion, familia);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DFamilia datos = new DFamilia();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    }
}
