using System;

namespace ProyectoIMC.Services
{
    public class CalculadoraIMC
    {
        public static void ClasificarIMC(double imc)
        {
            Console.WriteLine($"\n--- RESULTADO DEL IMC ---");
            Console.WriteLine($"Su IMC es: {imc}");
            
            string composicionCorporal = "";
            string riesgoAsociado = "";

            if (imc < 18.5)
            {
                composicionCorporal = "Bajo peso";
                riesgoAsociado = "Riesgo de deficiencias nutricionales, anemia y osteoporosis.";
            }
            else if (imc >= 18.5 && imc <= 24.9)
            {
                composicionCorporal = "Normal";
                riesgoAsociado = "Riesgo bajo; estado saludable.";
            }
            else if (imc >= 25 && imc <= 29.9)
            {
                composicionCorporal = "Sobrepeso";
                riesgoAsociado = "Riesgo aumentado de enfermedades cardiovasculares, hipertensión y diabetes.";
            }
            else if (imc >= 30 && imc <= 34.9)
            {
                composicionCorporal = "Obesidad (moderada) Tipo I";
                riesgoAsociado = "Riesgo alto de diabetes tipo 2, hipertensión y problemas cardiovasculares.";
            }
            else if (imc >= 35 && imc <= 39.9)
            {
                composicionCorporal = "Obesidad (severa) Tipo II";
                riesgoAsociado = "Riesgo muy alto de complicaciones graves: infartos, apnea del sueño, artrosis.";
            }
            else
            {
                composicionCorporal = "Obesidad (mórbida) Tipo III";
                riesgoAsociado = "Riesgo extremadamente alto: enfermedades cardiovasculares, metabólicas y mayor mortalidad.";
            }

            Console.WriteLine($"Composición corporal: {composicionCorporal}");
            Console.WriteLine($"Riesgo asociado: {riesgoAsociado}");
        }
    }
}