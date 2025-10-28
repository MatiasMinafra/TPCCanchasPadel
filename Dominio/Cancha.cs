using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Cancha
    {
        public int IdCancha { get; set; }
        public Estado Estado { get; set; }
        public Sucursal Sucursal { get; set; }
        public string Nombre { get; set; }
        public bool Iluminacion { get; set; }
        public bool Techada { get; set; }
    }
}
