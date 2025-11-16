using System;
using System.Diagnostics;

class Program
{
    const int TAMANIO_DATOS = 20000; // Cantidad de datos que se generarán para las pruebas

    static void Main(string[] args)
    {
        // Se genera un solo arreglo base, que luego se clonará para cada algoritmo
        int[] arregloBase = GenerarArregloAleatorio(TAMANIO_DATOS);
        int opcion = -1;

        while (opcion != 0) // El menú se repite hasta que el usuario elija salir
        {
            MostrarMenu();

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Elige una opción: ");

            // Validamos que el usuario escriba un número
            if (!int.TryParse(Console.ReadLine(), out opcion))
                opcion = -1; // Si no escribe un número, se considera opción inválida

            Console.WriteLine();

            // Se ejecuta la opción correspondiente
            if (opcion == 1)
                EjecutarBubbleSort(arregloBase);
            else if (opcion == 2)
                EjecutarInsertionSort(arregloBase);
            else if (opcion == 3)
                EjecutarBusquedaLineal(arregloBase);
            else if (opcion == 4)
                EjecutarBusquedaBinaria(arregloBase);
            else if (opcion == 5)
                EjecutarTodos(arregloBase);
            else if (opcion == 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Saliendo del programa...");
            }
            else
            {
                // Si la opción no existe
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opción no válida.");
            }

            // Pausa antes de volver al menú
            if (opcion != 0)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Presiona cualquier tecla para volver al menú...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void MostrarMenu()
    {
        // Menú simple para seleccionar qué algoritmo ejecutar
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Comparación de Algoritmos");
        Console.WriteLine("Cantidad de datos: " + TAMANIO_DATOS);
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("1. Bubble Sort");
        Console.WriteLine("2. Insertion Sort");
        Console.WriteLine("3. Búsqueda Lineal");
        Console.WriteLine("4. Búsqueda Binaria");
        Console.WriteLine("5. Ejecutar todos");
        Console.WriteLine("0. Salir");
        Console.WriteLine();
    }

    static int[] GenerarArregloAleatorio(int cantidad)
    {
        // Crea un arreglo con números aleatorios, útil para probar algoritmos de ordenamiento
        int[] arreglo = new int[cantidad];
        Random r = new Random();

        for (int i = 0; i < cantidad; i++)
            arreglo[i] = r.Next(0, 1000000); // Números entre 0 y 1 millón

        return arreglo;
    }

    // ORDENAMIENTOS
    static void EjecutarBubbleSort(int[] arregloBase)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Ejecutando Bubble Sort...");

        // Se usa una copia porque el ordenamiento modifica el arreglo
        int[] copia = (int[])arregloBase.Clone();

        Stopwatch reloj = new Stopwatch(); // Reloj para medir tiempo
        reloj.Start();

        BubbleSort(copia); // Ejecución del algoritmo

        reloj.Stop();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Tiempo (ms): " + reloj.Elapsed.TotalMilliseconds);
    }

    static void EjecutarInsertionSort(int[] arregloBase)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Ejecutando Insertion Sort...");

        int[] copia = (int[])arregloBase.Clone();
        Stopwatch reloj = new Stopwatch();
        reloj.Start();

        InsertionSort(copia);

        reloj.Stop();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Tiempo (ms): " + reloj.Elapsed.TotalMilliseconds);
    }

    // Algoritmo de Bubble Sort: compara elementos adyacentes e intercambia si están mal ordenados.
    static void BubbleSort(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length - 1; i++)
        {
            for (int j = 0; j < arreglo.Length - 1 - i; j++)
            {
                // Si el elemento actual es mayor que el siguiente, se intercambian
                if (arreglo[j] > arreglo[j + 1])
                {
                    int aux = arreglo[j];
                    arreglo[j] = arreglo[j + 1];
                    arreglo[j + 1] = aux;
                }
            }
        }
    }

    // Algoritmo de Insertion Sort: inserta elementos en la posición correcta moviéndolos hacia la izquierda
    static void InsertionSort(int[] arreglo)
    {
        for (int i = 1; i < arreglo.Length; i++)
        {
            int clave = arreglo[i]; // Valor que se intentará insertar
            int j = i - 1;

            // Se desplazan elementos hacia la derecha hasta encontrar el lugar correcto
            while (j >= 0 && arreglo[j] > clave)
            {
                arreglo[j + 1] = arreglo[j];
                j--;
            }

            arreglo[j + 1] = clave; // Se inserta el valor donde corresponde
        }
    }

    // BÚSQUEDAS
    static void EjecutarBusquedaLineal(int[] arregloBase)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Ejecutando Búsqueda Lineal...");

        int[] copia = (int[])arregloBase.Clone();
        int buscado = copia[500]; // Se elige un valor existente para garantizar que se encuentre

        Stopwatch reloj = new Stopwatch();
        reloj.Start();

        int pos = BusquedaLineal(copia, buscado);

        reloj.Stop();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Tiempo (ms): " + reloj.Elapsed.TotalMilliseconds);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Posición encontrada: " + pos);
    }

    static void EjecutarBusquedaBinaria(int[] arregloBase)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Ejecutando Búsqueda Binaria...");

        int[] copia = (int[])arregloBase.Clone();
        Array.Sort(copia); // La búsqueda binaria requiere ordenamiento previo

        int buscado = arregloBase[500]; // Se busca un elemento que sí existe

        Stopwatch reloj = new Stopwatch();
        reloj.Start();

        int pos = BusquedaBinaria(copia, buscado);

        reloj.Stop();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Tiempo (ms): " + reloj.Elapsed.TotalMilliseconds);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Posición encontrada (arreglo ordenado): " + pos);
    }

    // Recorre el arreglo elemento por elemento hasta encontrar el valor
    static int BusquedaLineal(int[] arreglo, int buscado)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            if (arreglo[i] == buscado)
                return i; // Se devuelve la posición donde se encontró
        }
        return -1; // Si no se encuentra
    }

    // Búsqueda binaria: divide el arreglo en mitades repetidamente
    static int BusquedaBinaria(int[] arreglo, int buscado)
    {
        int inicio = 0;
        int fin = arreglo.Length - 1;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;

            if (arreglo[medio] == buscado)
                return medio; // Se encontró el dato

            // Se decide si buscar en la mitad izquierda o derecha
            if (arreglo[medio] < buscado)
                inicio = medio + 1;
            else
                fin = medio - 1;
        }
        return -1; // Si no se encontró
    }

    // Ejecuta todos los algoritmos uno tras otro
    static void EjecutarTodos(int[] arregloBase)
    {
        EjecutarBubbleSort(arregloBase);
        EjecutarInsertionSort(arregloBase);
        EjecutarBusquedaLineal(arregloBase);
        EjecutarBusquedaBinaria(arregloBase);
    }
}
