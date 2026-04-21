using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class Producto
    {
        public int CodigoProd { get; set; }
        public string DescripcionProd { get; set; }

        public int CodigoMarca { get; set; }

        public int CodigoUnidadMedida { get; set; }

        public int CodigoSubFamilia { get; set; }

        public int CodigoAreaDespacho { get; set; }

        public decimal PrecioUniatario { get; set; }
        
        public string Observacion { get; set; }

        public DateTime FechaCreacion { get; set; }  

       public DateTime FechaModificacion { get; set; }
        
        public bool Estado { get; set; }

        public byte[] Imagen { get; set; }
    }
}
