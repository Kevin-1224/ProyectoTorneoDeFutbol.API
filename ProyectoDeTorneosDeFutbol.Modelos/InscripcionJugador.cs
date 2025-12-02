using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDeTorneosDeFutbol.Modelos
{
    public class InscripcionJugador
    {
       
        public int EquipoID { get; set; }
        public int JugadorID { get; set; }
        public int TorneoID { get; set; }
        public int NumeroCamiseta { get; set; }

        // Propiedades de Navegación (Objetos de Referencia)
        public Equipo? Equipo { get; set; }
        public Jugador? Jugador { get; set; }
    }
}
