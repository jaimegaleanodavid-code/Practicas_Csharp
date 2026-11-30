//segunda version de la calculadora basica, usando expresion switch y top-level statements -- es la mas corta y limpia

Console.Write("Operacion (ej. 5+3): ");
var p = Console.ReadLine()!.Split(' ');
double a = double.Parse(p[0]), b = double.Parse(p[2]);

double res = p[1] switch
{
    "+" => a + b,
    "-" => a - b,
    "*" => a * b,
    "/" => a / b,
    _ => throw new InvalidOperationException("Operacion no soportada")
};
Console.WriteLine($"Resultado: {res}");

/*
 * La manera más rápida y con menos líneas de código
 * es usar una aplicación de consola con instrucciones de nivel superior (top-level statements)
 * y una expresión switch para evaluar el operador.
 * 
 * 
Por qué funciona tan corto

• Instrucciones de nivel superior: evitan escribir class Program y static void Main.
• Expresión switch: evalúa +, -, * y / en una sola estructura limpia.
• Entrada con espacios: escribir algo como 10 * 4 separa número, operador y número con Split(' ')

salida: 
Operacion (ej. 5+3): 5 + 3  // recuerda que debes separar los números y el operador con espacios.
Resultado: 8

--Mucho Ojo: al momento de ejecutar el programa, si se ingresa 
un operador no soportado, se lanzará una excepción InvalidOperationException.

tambien recuerda que al usar double.Parse, si el usuario ingresa un valor no numérico, se lanzará una excepción FormatException.

y por ultimo, si el usuario ingresa un valor nulo, se lanzará una excepción NullReferenceException al intentar acceder a p[0] o p[2].
 */