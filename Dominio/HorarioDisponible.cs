using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class HorarioDisponible
    {
        public int IdHorarioDisponible { get; set; }
        public Cancha Cancha { get; set; }
        public Estado Estado { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
        public int DiaSemana { get; set; }
    }
}
