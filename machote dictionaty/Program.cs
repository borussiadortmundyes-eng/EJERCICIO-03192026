// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<int, (string estudiante, double edad, string carrera)> estudiantes = new Dictionary<int, (string, double, string)>();
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. eliminar estudiante");
            Console.WriteLine("3. modificar edad");
            Console.WriteLine("4. Mostrar notas");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese ID del estudiante: ");
                    int id = int.Parse(Console.ReadLine());
                    if (estudiantes.ContainsKey(id))
                    {
                        Console.WriteLine("ID ya existe. Intente con otro ID.");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {

                        Console.Write("Ingrese nombre del producto: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Ingrese edad del estudiante: ");
                        double edad = double.Parse(Console.ReadLine());
                        Console.Write("Ingrese carrera del estudiante: ");
                        string carrera = Console.ReadLine();
                        estudiantes.Add(id, (nombre, edad, carrera));
                        Console.WriteLine("estudiante agregado.");
                    }
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Write("Ingrese ID del producto: ");
                    id = int.Parse(Console.ReadLine());
                    if (estudiantes.ContainsKey(id))
                    {
                        estudiantes.Remove(id);
                        Console.WriteLine("estudiante eliminado");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {

                        Console.Write(" Id no encontrado ");

                    }
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Write("Ingrese ID del producto: ");
                    id = int.Parse(Console.ReadLine());
                    if (estudiantes.ContainsKey(id))
                    {
                        Console.Write("Ingrese nueva edad: ");
                        double nuevanotas = double.Parse(Console.ReadLine());
                        var estudianteactual = estudiantes[id];
                        var nuevacarrera = estudianteactual.carrera;
                        estudiantes[id] = (estudianteactual.estudiante, nuevanotas, estudianteactual.carrera);
                        Console.WriteLine("se ha cambiado correctamente");
                        Console.ReadKey();
                        break;
                    }
                    else
                    {

                        Console.Write(" Id no encontrado ");

                    }
                    Console.ReadKey();
                    break;
                case 4:
                    Console.WriteLine("Lista de productos:");

                    foreach (var est in estudiantes)
                    {
                        Console.WriteLine("ID: " + est.Key + " Nombre: " + est.Value.estudiante + " eda es:  " + est.Value.edad + " carrera del estudiante " + est.Value.carrera);
                    }
                    Console.ReadKey();
                    Console.WriteLine();
                    break;

                case 5:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 5);
    }
}
