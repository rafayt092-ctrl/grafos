using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace grafos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GrafoPonderado grafo = new GrafoPonderado();
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("\n=============================================");
                Console.WriteLine("    REPRESENTACION DE GRAFOS - SEMANA 12");
                Console.WriteLine("=============================================");
                Console.WriteLine("  1 - Agregar Vertice");
                Console.WriteLine("  2 - Conectar Vertices (No Dirigido Ponderado)");
                Console.WriteLine("  3 - Mostrar Lista de Adyacencia");
                Console.WriteLine("  4 - Buscar Camino mas corto (Dijkstra)");
                Console.WriteLine("  5 - Precargar Grafo del PDF (Semana 12)");
                Console.WriteLine("  6 - Salir");
                Console.WriteLine("=============================================");
                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                    opcion = 0;

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n-- AGREGAR VERTICE --");
                        Console.Write("Nombre del Vertice (ej: A, B, C): ");
                        string nombre = Console.ReadLine()?.Trim() ?? "";
                        if (!string.IsNullOrEmpty(nombre))
                        {
                            grafo.AgregarVertice(nombre);
                        }
                        else
                        {
                            Console.WriteLine("  Error: El nombre del vertice no puede estar vacio.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("\n-- CONECTAR VERTICES (ARISTA BIDIRECCIONAL PONDERADA) --");
                        Console.Write("Vertice de Origen : ");
                        string origen = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Vertice de Destino: ");
                        string destino = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Peso de la conexion: ");
                        if (int.TryParse(Console.ReadLine(), out int peso))
                        {
                            grafo.Conectar(origen, destino, peso);
                        }
                        else
                        {
                            Console.WriteLine("  Error: El peso debe ser un numero entero valido.");
                        }
                        break;

                    case 3:
                        grafo.MostrarListaAdyacencia();
                        break;

                    case 4:
                        Console.WriteLine("\n-- BUSCAR CAMINO MAS CORTO (DIJKSTRA) --");
                        Console.Write("Vertice de Origen : ");
                        string origDijk = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Vertice de Destino: ");
                        string destDijk = Console.ReadLine()?.Trim() ?? "";
                        grafo.Dijkstra(origDijk, destDijk);
                        break;

                    case 5:
                        grafo.PrecargarGrafoImagen();
                        grafo.MostrarListaAdyacencia();
                        break;

                    case 6:
                        Console.WriteLine("\n  Saliendo del programa del Grafo Ponderado...");
                        break;

                    default:
                        Console.WriteLine("  Opcion invalida, intente de nuevo.");
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            } while (opcion != 6);
        }
    }
}
