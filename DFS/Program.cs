using DFS;
using System;
GrafoP g = new GrafoP(4);

g.AgregarArista(0, 1);
g.AgregarArista(0, 2);
g.AgregarArista(1, 2);
g.AgregarArista(2, 0);
g.AgregarArista(2, 3);
g.AgregarArista(3, 3);


Console.WriteLine("Ingrese el vertice inicial:");
int inicio = int.Parse(Console.ReadLine());

Console.WriteLine("Recorrido DFS desde el vertice " + inicio + ":");
g.DFS(inicio);

Console.ReadKey();
