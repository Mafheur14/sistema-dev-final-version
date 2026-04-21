using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Entidad
{
    public class UnidadesMedida
    {

        public int CodigoUM { get; set; } //identificador de la unidad de medida
        public string DescripcionUM { get; set; } //descripcion de la unidad de medida
    
        public bool Estado { get; set; } //estado de la unidad de medida (activo o inactivo)
    }
}
