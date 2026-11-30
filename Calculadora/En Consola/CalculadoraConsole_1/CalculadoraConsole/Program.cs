//Calculadora Basica C#
using System;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Calculadora Basica C#");
        Console.WriteLine("Ingrese el primer número:");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese el segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Seleccione la operación (+, -, *, /):");
        string operacion = Console.ReadLine();
        double resultado = 0;
        switch (operacion)
        {
            case "+":
                resultado = num1 + num2;
                break;
            case "-":
                resultado = num1 - num2;
                break;
            case "*":
                resultado = num1 * num2;
                break;
            case "/":
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Error: División por cero no permitida.");
                    return;
                }
                break;
            default:
                Console.WriteLine("Operación no válida.");
                return;
        }
        Console.WriteLine($"El resultado de {num1} {operacion} {num2} es: {resultado}");
    }
}

/*
 * Estructura y entrada/salida en consola
Directiva using System;: Importa el espacio de nombres base de .NET para usar clases fundamentales como Console y Convert sin escribir su ruta completa.

Clase y método Main: Define la clase Program y el método de entrada public static void Main(string[] args), donde comienza la ejecución del programa.

Entrada y salida estándar: Usa Console.WriteLine(...) para mostrar mensajes en pantalla y Console.ReadLine() para leer texto ingresado por el usuario.

Interpolación de cadenas: Usa $"..." para insertar variables directamente dentro del texto de salida final.

Tipos de datos y conversión
Tipos primitivos y de referencia: Emplea double para números con decimales (num1, num2, resultado) y string para el texto de la operación (operacion).

Conversión explícita de tipos: Console.ReadLine() devuelve un string, por lo que Convert.ToDouble(...) convierte ese texto a un número de punto flotante de doble precisión.

Control de flujo y operadores
Operadores aritméticos: Realiza suma (+), resta (-), multiplicación (*) y división (/).

Estructura switch: Evalúa el valor de operacion para seleccionar entre distintos casos (+, -, *, /) y maneja entradas inválidas con default.

Condicional if / else y operador relacional !=: Antes de dividir, verifica que num2 sea distinto de cero para evitar una división entre cero.

Sentencia return: Finaliza de inmediato la ejecución de Main si ocurre un error (división por cero u operación no válida), evitando imprimir un resultado erróneo.
 */