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
    public class NSubFamilia
    {
        //Listar los puntos de venta
        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DSubFamilia datos = new DSubFamilia();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion, int codigo_familia)
        {
            DSubFamilia datos = new DSubFamilia();
            SubFamilia subfamilia = new SubFamilia();

            subfamilia.CodigoSF = codigo;
            subfamilia.DescripcionSF = descripcion;
            subfamilia.CodigoFA = codigo_familia;


            return datos.Guardar(opcion, subfamilia);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DSubFamilia datos = new DSubFamilia();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    }
}
