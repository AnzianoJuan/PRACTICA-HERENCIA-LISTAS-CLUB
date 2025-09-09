using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace herencia_club
{
    internal class Club
    {
        public string NombreInstitucional { get; set; }

        public string Direccion { get; set; }

        public float Superficie { get; set; }

        private List<Empleado> EmpleadosContratados;
        private List<Socio> SocioAdheridos;
        public int CantSocios { get; set; } 

        public int CantEmpleados { get; set; }

        public Club(string nombre,string direccion,float superficie)
        {
            this.NombreInstitucional = nombre;
            this.Direccion = direccion;
            this.Superficie = superficie;
            this.SocioAdheridos = new List<Socio>();
            this.EmpleadosContratados = new List<Empleado>();
            this.CantSocios = 0;
            this.CantEmpleados = 0;
        }

        public void RegistrarSocio(Socio socioNuevo)
        {
            this.SocioAdheridos.Add(socioNuevo);
            Console.WriteLine($"AGREGADO SOCIO : ");
            socioNuevo.MostrarDatos();
            this.CantSocios++;
        }

        public void ContratarEmpleado(Empleado empleadoNuevo)
        {
            this.EmpleadosContratados.Add(empleadoNuevo);
            Console.WriteLine($"CONTRATADO EMPLEADO : ");
            empleadoNuevo.MostrarDatos();
            this.CantEmpleados++;
        }

        public void RealizarInforme()
        {
            Console.WriteLine($"NOMBRE INSTITUCIONAL : {this.NombreInstitucional} - DIRECCION :  {this.Direccion}- SUPERCIFIE :  {this.Superficie} - CANTIDAD DE SOCIOS : {this.CantSocios} - CANTIDAD DE EMPLEADOS : {this.CantEmpleados} ");
            Console.WriteLine("LISTA DE SOCIOS : ");
            foreach(Socio socio in this.SocioAdheridos)
            {
                socio.MostrarDatos();
            }

            Console.WriteLine("LISTA DE EMPLEADOS : ");
            foreach(Empleado empleado in this.EmpleadosContratados)
            {
                empleado.MostrarDatos();
            }
        
        }





    }
}
