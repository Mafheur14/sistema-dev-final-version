using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NUnidadesMedida
    {

        public static DataTable Listar(string valor)
        {
            //crear un objeto de la capa de datos
            DUnidadesMedida datos = new DUnidadesMedida();
            return datos.Listar(valor);
        }

        //insertar o actualizar un punto de venta
        public static string Guardar(int opcion, int codigo, string descripcion)
        {
            DUnidadesMedida datos = new DUnidadesMedida();
            UnidadesMedida unidadesmedida = new UnidadesMedida();

            unidadesmedida.CodigoUM = codigo;
            unidadesmedida.DescripcionUM = descripcion;

            return datos.Guardar(opcion, unidadesmedida);

        }

        //Eliminar un punto de venta
        public static string Eliminar(int id)
        {
            DUnidadesMedida datos = new DUnidadesMedida();
            return datos.Eliminar(id);
        }

        //validar si un punto de venta existe
    }
}

