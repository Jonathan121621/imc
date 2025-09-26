using System;

namespace ProyectoIMC.Models
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double Peso { get; set; }
        public double Altura { get; set; }

        public string Ocupacion { get; set; }
        public string Direccion { get; set; }
        public int Edad { get; set; }
        public string CorreoElectronico { get; set; }

        public Persona(string nombre, string apellido, double peso, double altura,
                      string ocupacion, string direccion, int edad, string correo)
        {
            Nombre = nombre;
            Apellido = apellido;
            Peso = peso;
            Altura = altura;
            Ocupacion = ocupacion;
            Direccion = direccion;
            Edad = edad;
            CorreoElectronico = correo;
        }

        public double CalcularIMC()
        {
            if (Altura <= 0)
            {
                return 0;
            }

            double imc = Peso / (Altura * Altura);
            return Math.Round(imc, 2);
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"\n--- Datos de la Persona ---");
            Console.WriteLine($"Nombre: {Nombre} {Apellido}");
            Console.WriteLine($"Edad: {Edad} años");
            Console.WriteLine($"Ocupación: {Ocupacion}");
            Console.WriteLine($"Peso: {Peso} kg");
            Console.WriteLine($"Altura: {Altura} m");
        }
    }
}

// Método CalcularIMC implementado - Segundo commit