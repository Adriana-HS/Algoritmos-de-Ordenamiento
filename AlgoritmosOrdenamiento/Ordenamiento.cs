using System;

namespace ProyectoOrdenamiento
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] original = { 45, 12, 85, 32, 7, 11, 39, 50 };
            
            Console.WriteLine("--- Algoritmos de Ordenamiento ---");
            Console.WriteLine("Original: " + string.Join(", ", arregloOriginal));

            //Shell Sort
            int[] copiaShell = (int[])original.Clone();
            ShellSort(copiaShell);
            Console.WriteLine("\nShell Sort: " + string.Join(", ", copiaShell));

            //Heap Sort
            int[] copiaHeap = (int[])original.Clone();
            HeapSort(copiaHeap);
            Console.WriteLine("Heap Sort: " + string.Join(", ", copiaHeap));

            //Quick Sort
            int[] copiaQuick = (int[])original.Clone();
            QuickSort(copiaQuick, 0, copiaQuick.Length - 1);
            Console.WriteLine("Quick Sort: " + string.Join(", ", copiaQuick));
            
            Console.ReadKey();
        }

        //SHELL SORT 
        static void ShellSort(int[] arreglo)
        {
            int n = arreglo.Length;
            for (int brecha = n / 2; brecha > 0; brecha /= 2)
            {
                for (int i = brecha; i < n; i++)
                {
                    int temporal = arreglo[i];
                    int j;
                    for (j = i; j >= brecha && arreglo[j - brecha] > temporal; j -= brecha)
                    {
                        arreglo[j] = arreglo[j - brecha];
                    }
                    arreglo[j] = temporal;
                }
            }
        }

        //HEAP SORT
        static void HeapSort(int[] arreglo)
        {
            int tam = arreglo.Length;
            for (int i = tam / 2 - 1; i >= 0; i--)
                Heapify(arreglo, tam, i);
            // Extraer elementos uno a uno
            for (int i = n - 1; i > 0; i--)
            {
                // Intercambio raíz -->último
                (arreglo[0], arreglo[i]) = (arreglo[i], arreglo[0]);
                // Re-ordenar el arbol restante
                Heapify(arreglo, i, 0);
            }
        }

        static void Heapify(int[] arreglo, int tam, int i)
        {
            int mayor = i;
            int izq = 2 * i + 1;
            int der = 2 * i + 2;

            if (izq < tam && arreglo[izq] > arreglo[mayor]) mayor = izq;
            if (der < tam && arreglo[der] > arreglo[mayor]) mayor = der;

            if (mayor != i)
            {
                (arreglo[i], arreglo[mayor]) = (arreglo[mayor], arreglo[i]);
                Heapify(arreglo, tam, mayor);
            }
        }

        //QUICK SORT
        static void QuickSort(int[] arreglo, int bajo, int alto)
        {
            if (bajo < alto)
            {
                int indiceParticion = Particionar(arreglo, bajo, alto);
                QuickSort(arreglo, bajo, indiceParticion - 1);
                QuickSort(arreglo, indiceParticion + 1, alto);
            }
        }

        static int Particionar(int[] arreglo, int bajo, int alto)
        {
            int pivote = arreglo[alto];
            int i = (bajo - 1);

            for (int j = bajo; j < alto; j++)
            {
                if (arreglo[j] < pivote)
                {
                    i++;
                    (arreglo[i], arreglo[j]) = (arreglo[j], arreglo[i]);
                }
            }
            (arreglo[i + 1], arreglo[alto]) = (arreglo[alto], arreglo[i + 1]);
            return i + 1;
        }
    }
}