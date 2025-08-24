using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAI___Ejercicios___Guia_1
{
    internal class Ejercicios
    {
        public void Ejercicio2()
        {
            string ingreso = "";

            Console.WriteLine("Ingrese porfavor su DNI: ");
            ingreso = Console.ReadLine();
        }

        public void Ejercicio3()
        {
           bool flag = false;
           int counter = 0;
            List<string> frases = new List<string>();

            Console.WriteLine("Ingrese debajo sus frases. Para salir ingrese 'Fin'.");

            do
            {
                string entrada = Console.ReadLine();
                if (entrada.ToLower() == "fin")
                {
                    flag = true;
                }
                else
                {
                    frases.Add(entrada);
                }
            } while (flag != true);
        }

        public void Ejercicio4()
        {
            Console.WriteLine("Por favor, ingrese su nombre: ");
            while (true)
            {
                string entrada = Console.ReadLine();
                if (entrada.ToLower() != "fin")
                {
                    Console.WriteLine($"Hola {entrada}");
                }
                else break;
            }
            Console.WriteLine("Programa finalizado.");
            
        }

        public void Ejercicio5()
        {
            Console.WriteLine("Por favor, ingrese una frase: ");
            while (true)
            {
                string entrada = Console.ReadLine();
               // Metodo 1
                if (entrada.ToLower().Contains("fin"))
                {
                    Console.WriteLine($"Esta frase contiene la palabra 'fin'.");
                    break;
                }

                // Metodo 2
                foreach (string palabra in entrada.Split(" ")) 
                {
                    if (palabra.ToLower() == "fin")
                    {
                        Console.WriteLine($"Esta frase contiene la palabra 'fin'.");
                        break;
                    }    
                }
            }
            Console.WriteLine("Programa finalizado.");
        }

        public void Ejercicio6y7()
        {
            Console.WriteLine("Por favor, ingrese su nombre: ");
            
            string entrada = Console.ReadLine();
            Console.WriteLine($"6. Upper: Hola! {entrada.ToUpper()}!");
            Console.WriteLine($"7. Lower: Hola! {entrada.ToLower()}!");
   
            Console.WriteLine("Programa finalizado.");

        }

        public void Ejercicio8()
        {
            Console.WriteLine("Por favor, ingrese una frase a continuación: ");
            string entrada = Console.ReadLine();

            entrada = entrada.ToLower().Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");
            Console.WriteLine($"Su frase sin tildes es: \n '{entrada}'");
        }

        public void Ejercicio9y10()
        {
            Console.WriteLine("Por favor, ingrese dos frases a continuación. Frase 1:... ");
            string frase_1 = Console.ReadLine();

            Console.WriteLine("Ingrese ahora la frase 2:... ");
            string frase_2 = Console.ReadLine();

            if (frase_1 == frase_2)
            {
                Console.WriteLine("Ha ingresado la misma frase".);
            }
            else if (frase_1.Length == frase_2.Length)
            {
                Console.WriteLine($"Ambas frases tienen una longitud de {frase_1.Length} chars.");
            }
           
        }

        public void Ejercicio11()
        {

        }




    }


}
