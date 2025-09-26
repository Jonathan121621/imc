using System;
using ProyectoIMC.Models;
using ProyectoIMC.Services;

namespace ProyectoIMC
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULADORA DE IMC ===");
            Console.WriteLine("Por favor ingrese los siguientes datos:\n");

            // Capturar datos desde consola
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Peso (kg): ");
            double peso = Convert.ToDouble(Console.ReadLine());

            Console.Write("Altura (m): ");
            double altura = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ocupación: ");
            string ocupacion = Console.ReadLine();

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Edad: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            Console.Write("Correo electrónico: ");
            string correo = Console.ReadLine();

            // Crear objeto Persona
            Persona persona = new Persona(nombre, apellido, peso, altura, 
                                         ocupacion, direccion, edad, correo);

            // Mostrar información básica
            persona.MostrarInfoBasica();

            // Calcular y clasificar IMC
            double imc = persona.CalcularIMC();
            CalculadoraIMC.ClasificarIMC(imc);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
