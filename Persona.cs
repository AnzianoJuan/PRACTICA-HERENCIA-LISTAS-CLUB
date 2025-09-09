using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace herencia_club
{
    internal class Persona
    {
        public DateTime FecNac { get; set; }

        public string Nombre { get; set; }

        public long Dni { get; set; }

        public int Edad { get 
            {
                if(this.FecNac.Month < DateTime.Now.Month || this.FecNac.Month <= DateTime.Now.Month && this.FecNac.Day <= DateTime.Now.Day)
                    return DateTime.Now.Month - this.Edad;
                else 
                    return DateTime.Now.Day - this.Edad - 1;
            } 
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"NOMBRE {this.Nombre} - EDAD : {this.Edad} - DNI : {this.Dni}");
        }


    }
}
