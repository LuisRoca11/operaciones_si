//Realizar un programa que lea por teclado dos numeros, si el primero es mayor al segundo informar su suma y diferencia, 
//en caso contrario informar el producto y la divisi�n del primero respecto al segundo.
using System;

namespace operaciones_si
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero 1: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el numero 2: ");
            double num2 = double.Parse(Console.ReadLine());

            if (num1 >= num2)
            {
                double suma = num1 + num2;
                double resta = num1 - num2;
                Console.WriteLine($"La suma de los numeros es: {suma}");
                Console.WriteLine($"La resta de los numeros es: {resta}");
            }
            else
            {
                double producto = num1 * num2;
                double division = num1 / num2;
                Console.WriteLine($"El producto de los numeros es: {producto}");
                Console.WriteLine($"La division del numero 1 respecto al numero 2 es: {division}");
            }

            Console.ReadKey();
        }
    }
}
