using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PracticaGit_cesar_cordero
{
    internal class Salutador
    {
        public void Saluda(Persona p)
        {
            Console.WriteLine($"Hola, {p.Nom}!");
        }
    }
}
