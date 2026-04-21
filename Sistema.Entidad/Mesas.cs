using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class Mesas
    {

        public int CodigoME { get; set; }
        public string DescripcionME { get; set; }
        public bool Estado { get; set; }

        public bool Disponible { get; set; }

        public int CodigoPV { get; set; }
    }
}
