using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("1. Ejercicio 1");
            Console.WriteLine("2. Ejercicio 2");
            Console.WriteLine("3. Ejercicio 3");
            Console.WriteLine("4. Ejercicio 4");
            Console.WriteLine("5. Ejercicio 5");
            Console.WriteLine("6. Ejercicio 6");
            Console.WriteLine("7. Ejercicio 7");
            Console.WriteLine("8. Ejercicio 8");
            Console.WriteLine("9. Ejercicio 9");
            Console.WriteLine("10. Ejercicio 10");
            Console.WriteLine("0. Salir");
            Console.Write("Elegir una opción: ");

            opcion = int.Parse(Console.ReadLine()!);

            Console.Clear();

            switch (opcion)
            {
                case 1: Ejercicio1.Ejecutar(); break;
                case 2: Ejercicio2.Ejecutar(); break;
                case 3: Ejercicio3.Ejecutar(); break;
                case 4: Ejercicio4.Ejecutar(); break;
                case 5: Ejercicio5.Ejecutar(); break;
                case 7: Ejercicio7.Ejecutar(); break;
                case 9: Ejercicio9.Ejecutar(); break;
                case 10: Ejercicio10.Ejecutar(); break;
                default: Console.WriteLine("Opción inválida"); break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }
}

class Ejercicio1
{
    public static void Ejecutar()
    {
        List<double> notas = [4, 7.5, 6, 9, 10, 5, 8.5, 7, 6.5, 8];

        double suma = 0;
        notas.ForEach(n => suma += n);

        Console.WriteLine("Notas del alumno:");
        notas.ForEach(n => Console.Write(n + " "));

        Console.WriteLine("Promedio: " +suma / notas.Count);
    }
}

class Ejercicio2
{
    public static void Ejecutar()
    {
        List<int> edades = [15, 18, 21, 30, 12, 19, 40, 9, 17, 22, 16, 29, 50, 10, 33, 14, 45, 18, 23, 11];

        int mayores = 0;
        int menores = 0;

        foreach (var a in edades)
        {
            if (a >= 18) mayores++;
            else menores++;
        }

        Console.WriteLine("Mayores de edad: " +mayores);
        Console.WriteLine("Menores de edad: " +menores);
    }
}


class Ejercicio3
{
    public static void Ejecutar()
    {
        List<string> nombres = ["Ana", "Valentina", "Luis", "Carlos", "Maria"];

        string mayor = nombres.OrderByDescending(n => n.Length).First();
        string menor = nombres.OrderBy(n => n.Length).First();

        Console.WriteLine("Nombre con más letras: " +mayor);
        Console.WriteLine("Nombre con menos letras: " +menor);
    }
}

class Ejercicio4
{
    public static void Ejecutar()
    {
        List<string> lista = ["leche", "huevos", "pan", "arroz"]; 
        List<string> comprasQueNoEstan = [];

        string item;

        Console.WriteLine("Ingresar productos (ingresar 'fin' para terminar):");

        while (true)
        {
            item = Console.ReadLine()!.ToLower();
            if (item == "fin") break;

            if (lista.Contains(item))
            {
                comprasQueNoEstan.Add(item);
                Console.WriteLine( item+ "no estaba en la lista, lo agregamos");
            }
            else
            {
                lista.Remove(item);
                Console.WriteLine(item+ "sí estaba en la lista, lo quitamos");
            }
        }

        Console.WriteLine("Productos no comprados:");
        Console.WriteLine(string.Join(", ", lista));

        Console.WriteLine("Productos que compró pero no estaban en la lista:");
        Console.WriteLine(string.Join(", ", comprasQueNoEstan));
    }
}

class Ejercicio5
{
    public static void Ejecutar()
    {
        char[,] matriz = new char[5, 5];

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                matriz[i, j] = ((i + j) % 2 == 0) ? 'P' : 'I';
                Console.Write(matriz[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}

class Ejercicio7
{
    public static void Ejecutar()
    {
        int[,] tabla = new int[10, 10];

        for (int i = 0; i < 10; i++)
        {
            tabla[i, 0] = i;
            tabla[0, i] = i;
        }

        for (int i = 1; i < 10; i++)
        {
            for (int j = 1; j < 10; j++)
            {
                tabla[i, j] = tabla[i, 0] * tabla[0, j];
            }
        }

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
                Console.Write(tabla[i, j] + " ");
            Console.WriteLine();
        }

    }
}

class Ejercicio9
{
    public static void Ejecutar()
    {
        Dictionary<string, double> notas = [];
        string nombre;

        while (true)
        {
            Console.Write("Nombre (escribir 'fin' para salir): ");
            nombre = Console.ReadLine()!;
            if (nombre == "fin") break;

            Console.Write("Nota: ");
            double nota = double.Parse(Console.ReadLine()!);

            notas[nombre] = nota;
        }
        Console.WriteLine("Listado de alumnos:");
        foreach (var item in notas)
        {
            Console.WriteLine($"Alumno: {item.Key} ,Nota: {item.Value}");
        }

        double suma = 0;
        foreach (var item in notas)
        {
            suma += item.Value;
        }
        double promedio = suma / notas.Count;

        var mejor = notas.OrderByDescending(x => x.Value).First();
        var peor = notas.OrderBy(x => x.Value).First();

        Console.WriteLine($"Promedio general: {promedio}");
        Console.WriteLine($"Mejor alumno: {mejor.Key} ({mejor.Value})");
        Console.WriteLine($"Peor alumno: {peor.Key} ({peor.Value})");
    }
}

class Ejercicio10
{
    public static void Ejecutar()
    {
        Queue<string> fila = new();

        fila.Enqueue("Ana");
        fila.Enqueue("Luis");
        fila.Enqueue("Carlos");
        fila.Enqueue("Marta");

        while (fila.Count > 0)
        {
            string atendido = fila.Dequeue();
            Console.WriteLine($"Atendiendo a: {atendido}. Quedan: {fila.Count}");
        }
    }
}







