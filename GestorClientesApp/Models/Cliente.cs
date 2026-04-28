using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorClientesApp.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Ciudad { get; set; }
        public int Edad { get; set; }

        public Cliente(int id, string nombre, string email, string ciudad, int edad)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
            Ciudad = ciudad;
            Edad = edad;
        }
    }
}
