using Sistema.Datos;
using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocios
{
    public class NMarcas
    {
            //Listar las marcas
            public static DataTable Listar(string valor)
            {
                DMarcas datos = new DMarcas();
                return datos.Listar(valor);
            }
    
            //insertar o actualizar una marca
            public static string Guardar(int opcion, int codigo, string descripcion)
            {
                DMarcas datos = new DMarcas();
                Marcas marca = new Marcas();
    
                marca.CodigoMA = codigo;
                marca.DescripcionMA = descripcion;
    
                return datos.Guardar(opcion, marca);
    
            }
    
            //Eliminar una marca
            public static string Eliminar(int id)
            {
                DMarcas datos = new DMarcas();
                return datos.Eliminar(id);
            }

        //validar si una marca existe
    }
}
