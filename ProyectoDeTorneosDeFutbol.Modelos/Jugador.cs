using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoDeTorneosDeFutbol.Modelos
{
    public class Jugador
    {
        [Key] public int Id { get; set; }
        public string Nombre { get; set; }
        public string Posicion { get; set; }
        public Equipo? Equipo { get; set; }



    }
}
