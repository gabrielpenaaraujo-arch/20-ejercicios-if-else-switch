using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=========== MENÚ DE 20 EJERCICIOS ===========");
            for (int i = 1; i <= 20; i++)
                Console.WriteLine($"{i}. Ejercicio {i}");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Ejercicio1(); break;
                case 2: Ejercicio2(); break;
                case 3: Ejercicio3(); break;
                case 4: Ejercicio4(); break;
                case 5: Ejercicio5(); break;
                case 6: Ejercicio6(); break;
                case 7: Ejercicio7(); break;
                case 8: Ejercicio8(); break;
                case 9: Ejercicio9(); break;
                case 10: Ejercicio10(); break;
                case 11: Ejercicio11(); break;
                case 12: Ejercicio12(); break;
                case 13: Ejercicio13(); break;
                case 14: Ejercicio14(); break;
                case 15: Ejercicio15(); break;
                case 16: Ejercicio16(); break;
                case 17: Ejercicio17(); break;
                case 18: Ejercicio18(); break;
                case 19: Ejercicio19(); break;
                case 20: Ejercicio20(); break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0);
    }

    // ======================================================
    //                EJERCICIOS COMPLETOS
    // ======================================================

    static void Ejercicio1()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 1 ===");

        Console.Write("Ingrese un número: ");
        int num = int.Parse(Console.ReadLine());

        if (num > 0)
            Console.WriteLine("El número es positivo.");
        else if (num < 0)
            Console.WriteLine("El número es negativo.");
        else
            Console.WriteLine("El número es cero.");
    }

    static void Ejercicio2()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 2 ===");

        Console.Write("Ingrese un número entero: ");
        int num = int.Parse(Console.ReadLine());

        if (num % 2 == 0)
            Console.WriteLine("El número es par.");
        else
            Console.WriteLine("El número es impar.");
    }

    static void Ejercicio3()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 3 ===");

        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 18)
            Console.WriteLine("Es mayor de edad.");
        else
            Console.WriteLine("Es menor de edad.");
    }

    static void Ejercicio4()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 4 ===");

        Console.Write("Ingrese un número: ");
        int num = int.Parse(Console.ReadLine());

        if (num % 5 == 0)
            Console.WriteLine("Es múltiplo de 5.");
        else
            Console.WriteLine("No es múltiplo de 5.");
    }

    static void Ejercicio5()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 5 ===");

        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad > 60)
            Console.WriteLine("Aplica para un 50% de descuento.");
        else
            Console.WriteLine("No aplica para descuento.");
    }

    static void Ejercicio6()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 6 ===");

        Console.Write("Ingrese calificación (0-100): ");
        int cal = int.Parse(Console.ReadLine());

        if (cal >= 60)
            Console.WriteLine("Aprobado.");
        else
            Console.WriteLine("Reprobado.");
    }

    static void Ejercicio7()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 7 ===");

        Console.Write("Ingrese un número (1-7): ");
        int dia = int.Parse(Console.ReadLine());

        switch (dia)
        {
            case 1: Console.WriteLine("Lunes"); break;
            case 2: Console.WriteLine("Martes"); break;
            case 3: Console.WriteLine("Miércoles"); break;
            case 4: Console.WriteLine("Jueves"); break;
            case 5: Console.WriteLine("Viernes"); break;
            case 6: Console.WriteLine("Sábado"); break;
            case 7: Console.WriteLine("Domingo"); break;
            default: Console.WriteLine("Número inválido."); break;
        }
    }

    static void Ejercicio8()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 8 ===");

        Console.Write("Ingrese el primer número: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int b = int.Parse(Console.ReadLine());

        if (a > b)
            Console.WriteLine("El mayor es: " + a);
        else if (b > a)
            Console.WriteLine("El mayor es: " + b);
        else
            Console.WriteLine("Son iguales.");
    }

    static void Ejercicio9()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 9 ===");

        Console.Write("Ingrese número 1: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.Write("Ingrese número 2: ");
        int n2 = int.Parse(Console.ReadLine());
        Console.Write("Ingrese número 3: ");
        int n3 = int.Parse(Console.ReadLine());

        int mayor = n1;

        if (n2 > mayor) mayor = n2;
        if (n3 > mayor) mayor = n3;

        Console.WriteLine("El mayor es: " + mayor);
    }

    static void Ejercicio10()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 10 ===");

        Console.Write("Ingrese un ángulo en grados: ");
        int ang = int.Parse(Console.ReadLine());

        if (ang < 90)
            Console.WriteLine("Ángulo agudo.");
        else if (ang == 90)
            Console.WriteLine("Ángulo recto.");
        else if (ang > 90 && ang < 180)
            Console.WriteLine("Ángulo obtuso.");
        else if (ang == 180)
            Console.WriteLine("Ángulo llano.");
        else
            Console.WriteLine("Ángulo fuera de rango.");
    }

    static void Ejercicio11()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 11 ===");

        Console.Write("Ingrese su salario: ");
        double salario = double.Parse(Console.ReadLine());

        double impuesto = 0;

        if (salario < 10000)
            impuesto = 0;
        else if (salario <= 30000)
            impuesto = salario * 0.10;
        else
            impuesto = salario * 0.20;

        Console.WriteLine("Impuesto a pagar: " + impuesto);
    }

    static void Ejercicio12()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 12 ===");

        Console.Write("Ingrese número 1: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Ingrese número 2: ");
        int y = int.Parse(Console.ReadLine());
        Console.Write("Ingrese número 3: ");
        int z = int.Parse(Console.ReadLine());

        if (x == 0 || y == 0 || z == 0)
            Console.WriteLine("Hay al menos un cero.");
        else if (x > 0 && y > 0 && z > 0)
            Console.WriteLine("Todos son positivos.");
        else if (x < 0 && y < 0 && z < 0)
            Console.WriteLine("Todos son negativos.");
        else
            Console.WriteLine("Los números son mixtos.");
    }

    static void Ejercicio13()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 13 ===");

        Console.Write("Ingrese un año: ");
        int año = int.Parse(Console.ReadLine());

        if ((año % 4 == 0 && año % 100 != 0) || (año % 400 == 0))
            Console.WriteLine("Es año bisiesto.");
        else
            Console.WriteLine("No es año bisiesto.");
    }

    static void Ejercicio14()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 14 ===");

        Console.Write("Ingrese calificación (0-100): ");
        int nota = int.Parse(Console.ReadLine());

        if (nota >= 90) Console.WriteLine("A");
        else if (nota >= 80) Console.WriteLine("B");
        else if (nota >= 70) Console.WriteLine("C");
        else if (nota >= 60) Console.WriteLine("D");
        else Console.WriteLine("F");
    }

    static void Ejercicio15()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 15 ===");

        Console.Write("Lado 1: ");
        double l1 = double.Parse(Console.ReadLine());
        Console.Write("Lado 2: ");
        double l2 = double.Parse(Console.ReadLine());
        Console.Write("Lado 3: ");
        double l3 = double.Parse(Console.ReadLine());

        if (l1 + l2 > l3 && l1 + l3 > l2 && l2 + l3 > l1)
            Console.WriteLine("Pueden formar un triángulo.");
        else
            Console.WriteLine("NO pueden formar un triángulo.");
    }

    static void Ejercicio16()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 16 ===");

        Console.Write("Precio del producto: ");
        double precio = double.Parse(Console.ReadLine());

        double total;

        if (precio < 50)
            total = precio;
        else if (precio <= 100)
            total = precio * 0.95;
        else
            total = precio * 0.90;

        Console.WriteLine("Precio final: " + total);
    }

    static void Ejercicio17()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 17 ===");

        Console.Write("Lado 1: ");
        double t1 = double.Parse(Console.ReadLine());
        Console.Write("Lado 2: ");
        double t2 = double.Parse(Console.ReadLine());
        Console.Write("Lado 3: ");
        double t3 = double.Parse(Console.ReadLine());

        if (t1 == t2 && t2 == t3)
            Console.WriteLine("Equilátero");
        else if (t1 == t2 || t1 == t3 || t2 == t3)
            Console.WriteLine("Isósceles");
        else
            Console.WriteLine("Escaleno");
    }

    static void Ejercicio18()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 18 ===");

        Console.Write("Ingrese la temperatura en °C: ");
        double temp = double.Parse(Console.ReadLine());

        if (temp < 0)
            Console.WriteLine("Hace mucho frío");
        else if (temp <= 20)
            Console.WriteLine("Clima fresco");
        else if (temp <= 30)
            Console.WriteLine("Clima agradable");
        else
            Console.WriteLine("Hace mucho calor");
    }

    static void Ejercicio19()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 19 ===");

        Console.Write("Ingrese la hora (0-23): ");
        int h = int.Parse(Console.ReadLine());

        if (h >= 6 && h <= 11)
            Console.WriteLine("Mañana");
        else if (h >= 12 && h <= 17)
            Console.WriteLine("Tarde");
        else if (h >= 18 && h <= 23)
            Console.WriteLine("Noche");
        else if (h >= 0 && h <= 5)
            Console.WriteLine("Madrugada");
        else
            Console.WriteLine("Hora inválida.");
    }

    static void Ejercicio20()
    {
        Console.Clear();
        Console.WriteLine("=== EJERCICIO 20 ===");

        Console.Write("Peso (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Altura (m): ");
        double altura = double.Parse(Console.ReadLine());

        double imc = peso / (altura * altura);

        Console.WriteLine("IMC = " + imc);

        if (imc < 18.5)
            Console.WriteLine("Bajo peso");
        else if (imc < 25)
            Console.WriteLine("Normal");
        else if (imc < 30)
            Console.WriteLine("Sobrepeso");
        else
            Console.WriteLine("Obesidad");
    }
}
