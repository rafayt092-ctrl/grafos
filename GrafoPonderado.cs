using System;
using System.Collections.Generic;

namespace grafos
{
    internal class GrafoPonderado
    {
        private string[] vertices;
        private Arista[] listas;
        private int cantVertices;
        private const int MAX = 100;

        public GrafoPonderado()
        {
            vertices = new string[MAX];
            listas = new Arista[MAX];
            cantVertices = 0;
        }

        public bool AgregarVertice(string nombre)
        {
            if (cantVertices >= MAX)
            {
                Console.WriteLine("  Error: El grafo ha alcanzado su capacidad maxima.");
                return false;
            }
            for (int i = 0; i < cantVertices; i++)
            {
                if (vertices[i].ToLower() == nombre.ToLower())
                {
                    Console.WriteLine($"  Advertencia: El vertice '{nombre}' ya existe.");
                    return false;
                }
            }
            vertices[cantVertices] = nombre;
            listas[cantVertices] = null;
            cantVertices++;
            return true;
        }

        private int BuscarIndice(string nombre)
        {
            for (int i = 0; i < cantVertices; i++)
            {
                if (vertices[i].ToLower() == nombre.ToLower())
                    return i;
            }
            return -1;
        }

        public bool Conectar(string origen, string destino, int peso)
        {
            int idxOrigen = BuscarIndice(origen);
            int idxDestino = BuscarIndice(destino);
            if (idxOrigen == -1)
            {
                Console.WriteLine($"  Error: No se encontro el vertice de origen '{origen}'");
                return false;
            }
            if (idxDestino == -1)
            {
                Console.WriteLine($"  Error: No se encontro el vertice de destino '{destino}'");
                return false;
            }
            if (idxOrigen == idxDestino)
            {
                Console.WriteLine("  Error: No se permiten bucles de un vertice hacia si mismo.");
                return false;
            }
            Arista nuevaArista = new Arista(destino, peso);
            if (listas[idxOrigen] == null)
            {
                listas[idxOrigen] = nuevaArista;
            }
            else
            {
                Arista actual = listas[idxOrigen];
                while (actual.Siguiente != null)
                {
                    if (actual.Destino.ToLower() == destino.ToLower())
                    {
                        actual.Peso = peso;
                        Console.WriteLine($"  Info: Conexion actualizada: {origen} -> {destino} con peso {peso}");
                        return true;
                    }
                    actual = actual.Siguiente;
                }
                if (actual.Destino.ToLower() == destino.ToLower())
                {
                    actual.Peso = peso;
                    Console.WriteLine($"  Info: Conexion actualizada: {origen} -> {destino} con peso {peso}");
                    return true;
                }
                actual.Siguiente = nuevaArista;
            }
            Console.WriteLine($"  Conexion exitosa: {origen} -> {destino} con peso {peso}");
            return true;
        }

        public void MostrarListaAdyacencia()
        {
            if (cantVertices == 0)
            {
                Console.WriteLine("  El grafo esta completamente vacio.");
                return;
            }
            Console.WriteLine("\n=== LISTAS DE ADYACENCIA DEL GRAFO DIRIGIDO PONDERADO ===");
            for (int i = 0; i < cantVertices; i++)
            {
                Console.Write($"  Vertice {vertices[i]}");
                Arista actual = listas[i];
                if (actual == null)
                {
                    Console.Write(" -> Sin conexiones");
                }
                while (actual != null)
                {
                    Console.Write($" ---> {actual.Destino} (peso {actual.Peso})");
                    actual = actual.Siguiente;
                }
                Console.WriteLine();
            }
            Console.WriteLine("=========================================================");
        }

        public void PrecargarGrafoImagen()
        {
            cantVertices = 0;
            for (int i = 0; i < MAX; i++)
            {
                listas[i] = null;
            }
            AgregarVertice("A");
            AgregarVertice("B");
            AgregarVertice("C");
            AgregarVertice("D");
            AgregarVertice("E");
            Conectar("A", "B", 2);
            Conectar("A", "C", 4);
            Conectar("B", "E", 3);
            Conectar("C", "D", 2);
            Conectar("D", "B", 4);
            Conectar("E", "D", 3);
            Console.WriteLine("\n  Exito: Grafo de la imagen cargado correctamente.");
        }

        public void Dijkstra(string origen, string destino)
        {
            int idxOrigen = BuscarIndice(origen);
            int idxDestino = BuscarIndice(destino);
            if (idxOrigen == -1 || idxDestino == -1)
            {
                Console.WriteLine("  Error: Vertice de origen o destino no encontrado.");
                return;
            }
            int[] distancia = new int[cantVertices];
            bool[] visitado = new bool[cantVertices];
            int[] prev = new int[cantVertices];
            for (int i = 0; i < cantVertices; i++)
            {
                distancia[i] = int.MaxValue;
                visitado[i] = false;
                prev[i] = -1;
            }
            distancia[idxOrigen] = 0;
            for (int paso = 0; paso < cantVertices - 1; paso++)
            {
                int u = -1;
                int minDist = int.MaxValue;
                for (int i = 0; i < cantVertices; i++)
                {
                    if (!visitado[i] && distancia[i] < minDist)
                    {
                        minDist = distancia[i];
                        u = i;
                    }
                }
                if (u == -1 || distancia[u] == int.MaxValue)
                    break;
                visitado[u] = true;
                Arista actual = listas[u];
                while (actual != null)
                {
                    int v = BuscarIndice(actual.Destino);
                    if (v != -1 && !visitado[v])
                    {
                        int alt = distancia[u] + actual.Peso;
                        if (alt < distancia[v])
                        {
                            distancia[v] = alt;
                            prev[v] = u;
                        }
                    }
                    actual = actual.Siguiente;
                }
            }
            if (distancia[idxDestino] == int.MaxValue)
            {
                Console.WriteLine($"\n  No existe un camino disponible desde '{origen}' hacia '{destino}'.");
                return;
            }
            Console.Write("  Camino: ");
            MostrarCaminoCorto(prev, idxDestino);
            Console.WriteLine($"\n  Costo / Peso Total Acumulado: {distancia[idxDestino]}");
        }

        private void MostrarCaminoCorto(int[] prev, int v)
        {
            if (prev[v] == -1)
            {
                Console.Write(vertices[v]);
                return;
            }
            MostrarCaminoCorto(prev, prev[v]);
            Console.Write(" -> " + vertices[v]);
        }
    }
}
