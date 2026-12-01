using System;

public class Program
{
    public static void Main ()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("------------Calculadora Básica------------ DAJG -------------");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.WriteLine("5. Salir");
            Console.WriteLine("Seleccione una Opcion: ");

            try
            {
                opcion = int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Debe ingresar un número valido.");
                opcion = -1;
            }

            double num1, num2, resultado;

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingrese el primer número: ");
                    num1 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo número: ");
                    num2 = Convert.ToDouble(Console.ReadLine());
                    resultado = sumar(num1, num2);
                    Console.WriteLine($"El resultado de la suma es: {resultado}");
                    break;

                case 2:
                    Console.WriteLine("Ingrese el primer número: ");
                    num1 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo número: ");
                    num2 = Convert.ToDouble(Console.ReadLine());
                    resultado = restar(num1, num2);
                    Console.WriteLine($"El resultado de la resta es: {resultado}");
                    break;

                case 3:
                    Console.WriteLine("Ingrese el primer número: ");
                    num1 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo número: ");
                    num2 = Convert.ToDouble(Console.ReadLine());
                    resultado = multiplicar(num1, num2);
                    Console.WriteLine($"El resultado de la multiplicación es: {resultado}");
                    break;

                case 4:
                    Console.WriteLine("Ingrese el primer número: ");
                    num1 = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo número: ");
                    num2 = Convert.ToDouble(Console.ReadLine());
                    resultado = Dividir(num1, num2);
                    Console.WriteLine($"El resultado de la división es: {resultado}");
                    break;

                case 5:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Por favor, seleccione una opción válida.");
                    break;


            }

            if (opcion != 0)
            {
                Console.WriteLine("Presione cualquier tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }


    static double sumar(double a, double b)
    {
        return a + b;
    }

    static double restar(double a, double b)
    {
        return a - b;
    }

    static double multiplicar(double a, double b)
    {
        return a * b;
    }

    static double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: No se puede dividir entre cero.");
            return double.NaN;
        }
        return a / b;
    }
}