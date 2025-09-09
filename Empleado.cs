using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace herencia_club
{
    internal class Empleado : Socio
    {
        public int Sueldo { get; set; }

        public void CobrarSueldo()
        {
            Console.WriteLine($"COBRANDO : {this.Sueldo} ");
        }

        public void LimpiarCancha()
        {
            Console.WriteLine("LIMPIANDO CANCHA.....");
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"NOMBRE {this.Nombre} - EDAD : {this.Edad} - DNI : {this.Dni} - LEGAJO : {this.NLeg} - SUELDO : {this.Sueldo}");
        }

    }
}
