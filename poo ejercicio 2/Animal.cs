using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poo_ejercicio_2
{
    internal class Animal
    {

        //atributos
        public string especie;
        public string genero;
        public string nombre;
        public string altura;
        public string dieta;

        public Animal() { }


        //metodos
        public void Dormir()
        {
            Console.WriteLine($"el/la {especie} {nombre} esta durmiendo...  Zzz...");
        }

        public string comer(string dieta)
        {
            return $"la dieta del/la {especie} {nombre}  es {dieta}";
        }

        public void correr()
        {
            Console.WriteLine($"el/la {especie} {nombre} esta corriendo ");
        }


    }
}



