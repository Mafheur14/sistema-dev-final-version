using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class Despacho
    {
        public int CodigoAD { get; set; }
        public string DescripcionAD { get; set; }
        public bool Estado { get; set; }

        public string Impresora { get; set; }
    }
}
