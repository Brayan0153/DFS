using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BFS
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
        public void BFS(int inicio)
        {
            bool[] visitado = new bool[V];
            int[] cola = new int[V];
            int iniciocola = 0;
            int fin = 0;

            visitado[inicio] = true;
            cola[fin++] = inicio;

            while (iniciocola < fin)
            {
                int v = cola[iniciocola++];
                Console.Write(v + " ");

                foreach (int vecino in adj[v])
                {
                    if (!visitado[vecino])
                    {
                        visitado[vecino] = true;
                        cola[fin++] = vecino;
                    }
                }
            }
        }
    }
}
