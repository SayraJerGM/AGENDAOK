using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Agenda.Clases
{
    public class Persona
    {
        public String nombre { get; set; }
        public String appaterno { get; set; }
        public String apmaterno { get; set; }
        public String direccion { get; set; }
        public String telefono { get; set; }
        public String correo { get; set; }

        public Persona() { }
        public Persona(string nombre, string appaterno, string apmaterno,
            string direccion, string telefono, string correo)
        {
            this.nombre = nombre;
            this.appaterno = appaterno;
            this.apmaterno = apmaterno;
            this.direccion = direccion;
            this.telefono = telefono;
            this.direccion = correo;
        }
    }
}
