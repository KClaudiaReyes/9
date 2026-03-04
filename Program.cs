using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary < string, int> notas = new Dictionary<string ,int> ();

            notas.Add("Ana Martinez",62);
            notas.Add("Ricardo Fonseca",78);
            notas.Add("Alendro Lopez" ,89);
            notas.Add("Marta Roca",57);

            Console.WriteLine(" ingrese el nombre del estudiante: ");
            string BuscarNombre = Console.ReadLine();

            if (notas.ContainsKey(BuscarNombre))
            {
                int nota = notas[BuscarNombre];
                Console.WriteLine("la nota de " + BuscarNombre + " es " + nota);

            }
            else
            {
                Console.WriteLine(" el estudinte " + BuscarNombre + "  no existe");
            }

        }
    }
}
