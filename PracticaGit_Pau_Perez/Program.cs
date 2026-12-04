using System;
namespace PracticaGit_Pau_Perez
{
    class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Pau Perez Callejon");
            Salutador salutador = new Salutador();
            salutador.Saluda(persona);
        }
    }
}