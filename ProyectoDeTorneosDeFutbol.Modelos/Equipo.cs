using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDeTorneosDeFutbol.Modelos
{
    public class Equipo
    {
        [Key] public int Id { get; set; }

        // Atributos
        public string Nombre { get; set; }
        public string Entrenador { get; set; }
        public string Ciudad { get; set; }
        public List<Jugador?> Jugadores { get; set; } = new List<Jugador?>();
        public Torneo? Torneo { get; set; }

    }
}
