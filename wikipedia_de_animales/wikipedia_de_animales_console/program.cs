using System;
using System.Collections.Generic;
using System.Diagnostics; 

class Program
{
    static void Main()
    {
        List<Animal> animales = BancoAnimales.ObtenerLista();
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("=== INVESTIGACIÓN DE ANIMALES EXÓTICOS ===");
            Console.WriteLine("Selecciona un animal para ver sus datos:\n");

            for (int i = 0; i < animales.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {animales[i].Nombre}");
            }
            Console.WriteLine($"{animales.Count + 1}. Salir del sistema");

            Console.Write("\nElige una opción: ");
            string opcionInput = Console.ReadLine();

            if (int.TryParse(opcionInput, out int opcion))
            {
                if (opcion >= 1 && opcion <= animales.Count)
                {
                    Animal seleccionado = animales[opcion - 1];
                    Console.Clear();
                    Console.WriteLine($"\n--- DATOS DE: {seleccionado.Nombre.ToUpper()} ---");
                    Console.WriteLine($"Origen: {seleccionado.Origen}");
                    Console.WriteLine($"Dato Curioso: {seleccionado.DatoCurioso}\n");
                    
                    // 1. Mostrar el Arte ASCII en la terminal
                    Console.WriteLine("Visualización en consola:");
                    Console.WriteLine(seleccionado.ArteAscii);
                    Console.WriteLine("---------------------------------------------");
                    
                    
                    AbrirImagenReal(seleccionado.RutaImagen);

                    continuar = PreguntarSiContinuar();
                }
                else if (opcion == animales.Count + 1)
                {
                    continuar = false;
                }
                else
                {
                    Console.WriteLine("\nOpción inválida. Presiona Enter.");
                    Console.ReadLine();
                }
            }
            else
            {
                Console.WriteLine("\nPor favor, introduce un número válido. Presiona Enter.");
                Console.ReadLine();
            }
        }

        Console.Clear();
        Console.WriteLine("¡Gracias por investigar con nosotros! Hasta pronto.");
    }

    
    static void AbrirImagenReal(string nombreArchivo)
    {
        
        if (File.Exists(nombreArchivo))
        {
            Console.WriteLine($"[Sistema]: Abriendo '{nombreArchivo}' en tu visor de imágenes...");
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = nombreArchivo,
                    UseShellExecute = true 
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"No se pudo abrir la foto de forma automática: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine($"[Aviso]: No se encontró el archivo '{nombreArchivo}' en la carpeta del proyecto para mostrar la foto real.");
        }
    }

    static bool PreguntarSiContinuar()
    {
        while (true)
        {
            Console.Write("\n¿Quieres investigar otro animal? (s/n): ");
            string respuesta = Console.ReadLine().Trim().ToLower();

            if (respuesta == "s") return true;
            if (respuesta == "n") return false;

            Console.WriteLine("Respuesta no válida. Escribe 's' o 'n'.");
        }
    }
}



/*
Recuerda: para ejecutar abre una terminal en esta carpeta y escribe: dotnet run

Este código en C# implementa un menú interactivo de consola llamado
"Investigación de Animales Exóticos". Permite al usuario consultar 
información sobre distintos animales, ver un dibujo en texto (arte ASCII)
directamente en la terminal e intentar abrir una imagen real del animal usando
el visor predeterminado del sistema operativo.

1. Flujo principal (Main)
Carga de datos: Obtiene una lista de objetos Animal mediante BancoAnimales.ObtenerLista() (una clase y un modelo que deben estar definidos en otra parte del proyecto).

Bucle de menú: Mientras continuar sea true, limpia la pantalla (Console.Clear()), muestra el título y enumera cada animal disponible más una última opción para salir (animales.Count + 1).

Validación de entrada: Lee lo que escribe el usuario con Console.ReadLine() e intenta convertirlo a entero con int.TryParse(...). Si el texto no es un número o el número está fuera de rango, avisa al usuario y espera Enter.

Visualización de ficha: Si el usuario elige un animal válido:

Limpia la consola y muestra Nombre (en mayúsculas), Origen y Dato curioso.

Imprime ArteAscii en la terminal.

Llama a AbrirImagenReal(seleccionado.RutaImagen) para intentar abrir la fotografía real.

Llama a PreguntarSiContinuar() para decidir si vuelve al menú o cierra el programa.

2. Funciones auxiliares
AbrirImagenReal(string nombreArchivo): Comprueba con File.Exists si el archivo existe en la ruta indicada. Si existe, usa Process.Start con UseShellExecute = true para lanzarlo con la aplicación asociada a ese tipo de archivo (como el visor de fotos del sistema). Si no existe o ocurre un error, muestra un mensaje informativo en consola sin detener el programa.

PreguntarSiContinuar(): Repite la pregunta ¿Quieres investigar otro animal? (s/n): hasta recibir 's' (devuelve true) o 'n' (devuelve false), normalizando espacios y mayúsculas con .Trim().ToLower().



Mas a futuro planeo hacer esto en todo un proyecto, talvez lo encuentres en el Repositorio de GitHub en el cual encontraste esto ---- DAJG------
*/