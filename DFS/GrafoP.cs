using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DFS
{
    internal class GrafoP
    {
        private int V; 
        private List<int>[] adj; 
        public GrafoP(int v)
        {
            V = v;
            adj = new List<int>[v];
            for (int i = 0; i < v; i++)
                adj[i] = new List<int>();
        }
        public void AgregarArista(int v, int w)
        {
            adj[v].Add(w);
        }
        private void RecursivoProfundo(int v, bool[] visitado)
        {
            visitado[v] = true;  
            Console.Write(v + " ");           
            foreach (int vecino in adj[v])
            {
                if (!visitado[vecino])
                {
                    RecursivoProfundo(vecino, visitado);
                }
            }
        }      
        public void DFS(int verticeInicial)
        {       
            bool[] visitado = new bool[V];
            RecursivoProfundo(verticeInicial, visitado);
        }
    }
}
