using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace herencia_club
{
    internal class Socio : Persona
    {
        public Deportes DeporteQuePractica { get; set; }

        public long NLeg { get; set; }

        public void PracticarDeporte()
        {
            Console.WriteLine($"PRACTICANDO : {this.DeporteQuePractica}");
        }

        public void PagarCuota()
        {
            Console.WriteLine("PAGANDO CUOTA...");
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"NOMBRE {this.Nombre} - EDAD : {this.Edad} - DNI : {this.Dni} - DEPORTE {this.DeporteQuePractica} - LEGAJO : {this.NLeg}");
        }


    }

    enum Deportes
    {
        Tenis,
        Basquet,
        Futbol
    }

}
