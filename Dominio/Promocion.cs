using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Promocion
    {
        public int IdPromocion { get; set; }
        public string NombrePromocion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int DiaSemana { get; set; }
        public decimal DescuentoPorcentual { get; set; }
        public Estado Estado { get; set; }
    }
}
