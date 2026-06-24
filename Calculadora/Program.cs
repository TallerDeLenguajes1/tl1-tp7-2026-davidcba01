using EspacioCalculadora;

// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

Calculadora calc = new Calculadora();

int opcion = 0;

do
{
    Console.WriteLine($"\nResultado actual: {calc.Resultado}");

    Console.WriteLine("----- CALCULADORA -----");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar");
    Console.WriteLine("0. Salir");

    Console.Write("\nIngrese una opción: ");
    string entrada = Console.ReadLine();
    bool esNumero = int.TryParse(entrada, out opcion);

    if (!esNumero)
    {
        Console.WriteLine("Opción inválida, ingrese nuevamente");
        opcion = -1; // Evita que el 0 por defecto de TryParse rompa el bucle
    }
    else
    {
        double numero = 0;

        if (opcion >= 1 && opcion <= 4)
        {
            bool esNumero1 = false;

            do
            {
                Console.Write("\nIngrese un número a calcular: ");
                string entrada1 = Console.ReadLine();
                esNumero1 = double.TryParse(entrada1, out numero);

                if (!esNumero1)
                {
                    Console.WriteLine("Número inválido, ingrese nuevamente");
                }
            } while (!esNumero1);
        }

        double resultadoAnterior = calc.Resultado;

        switch (opcion)
        {
            case 1:
                calc.Sumar(numero);
                Console.WriteLine($"La suma de {resultadoAnterior} + {numero} es igual a: {calc.Resultado}");
                break;

            case 2:
                calc.Restar(numero);
                Console.WriteLine($"\nLa resta de {resultadoAnterior} - {numero} es igual a: {calc.Resultado}");
                break;

            case 3:
                calc.Multiplicar(numero);
                Console.WriteLine($"\nLa multiplicación de {resultadoAnterior} * {numero} es igual a: {calc.Resultado}");
                break;

            case 4:
                calc.Dividir(numero);

                if (numero != 0)
                {
                    Console.WriteLine($"\nLa división de {resultadoAnterior} / {numero} es igual a: {calc.Resultado}");
                }
                break;

            case 5:
                calc.Limpiar();
                Console.WriteLine($"\nCalculadora reiniciada. Resultado actual: {calc.Resultado}");
                break;

            case 0:
                break;

            default:
                Console.WriteLine("Opción inválida, ingrese nuevamente");
                break;
        }
    }
} while (opcion != 0);