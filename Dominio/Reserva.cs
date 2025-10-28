using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public Usuario Usuario { get; set; }
        public Cancha Cancha { get; set; }
        public Estado Estado { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime? HoraFin { get; set; }
        public DateTime FechaReserva { get; set; }
        public decimal? MontoTotal { get; set; }
    }
}
