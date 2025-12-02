using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDeTorneosDeFutbol.Modelos
{
    public class Partido
    {
        [Key] public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Lugar { get; set; }
        public Equipo? EquipoLocal { get; set; }
        public Equipo? EquipoVisitante { get; set; }


    }
}
