using EspacioEmpleado;

// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


// c. Cargue los datos para 3 empleados en un arreglo de tipo empleados.

Empleado[] empleados = new Empleado[3];

empleados[0] = new Empleado(
    "Juan",
    "Perez",
    new DateTime(1990, 5, 12),
    'C',
    new DateTime(2010, 3, 10),
    650000,
    Cargos.Ingeniero);

empleados[1] = new Empleado(
    "Ana",
    "Lopez",
    new DateTime(1988, 8, 20),
    'S',
    new DateTime(2018, 7, 1),
    700000,
    Cargos.Administrativo);

empleados[2] = new Empleado(
    "Carlos",
    "Gomez",
    new DateTime(1975, 2, 15),
    'C',
    new DateTime(2000, 4, 5),
    900000,
    Cargos.Especialista);


// d. Obtener el Monto Total de lo que se paga en concepto de Salarios.

foreach (Empleado empleado in empleados)
{
    Console.WriteLine("----------------------------");
    Console.WriteLine($"Nombre: {empleado.Nombre}");
    Console.WriteLine($"Apellido: {empleado.Apellido}");
    Console.WriteLine($"Edad: {empleado.Edad()} años");
    Console.WriteLine($"Estado civil: {empleado.EstadoCivil}");
    Console.WriteLine($"Fecha de ingreso: {empleado.FechaIngreso.ToShortDateString()}");
    Console.WriteLine($"Antigüedad: {empleado.Antiguedad()} años");
    Console.WriteLine($"Cargo: {empleado.Cargo}");
    Console.WriteLine($"Sueldo básico: ${empleado.SueldoBasico}");
    Console.WriteLine($"Salario: ${empleado.Salario()}");
    Console.WriteLine($"Años para jubilarse: {empleado.AniosParaJubilarse()}");
}


// e. Muestre por pantalla los datos del empleado que esté más próximo a jubilarse 
// (incluyendo los datos del apartado 2.a y el salario correspondiente).

Empleado proximoJubilado = empleados[0];

foreach (Empleado empleado in empleados)
{
    if (empleado.AniosParaJubilarse() < proximoJubilado.AniosParaJubilarse())
    {
        proximoJubilado = empleado;
    }
}

Console.WriteLine("\n===== EMPLEADO PRÓXIMO A JUBILARSE =====");
Console.WriteLine($"Nombre: {proximoJubilado.Nombre}");
Console.WriteLine($"Apellido: {proximoJubilado.Apellido}");
Console.WriteLine($"Edad: {proximoJubilado.Edad()} años");
Console.WriteLine($"Cargo: {proximoJubilado.Cargo}");
Console.WriteLine($"Salario: ${proximoJubilado.Salario()}");
Console.WriteLine($"Años para jubilarse: {proximoJubilado.AniosParaJubilarse()}");




// Codigo Si hubieramos cargado datos de empleados por teclado
// Empleado[] empleados = new Empleado[3];

// for (int i = 0; i < empleados.Length; i++)
// {
//     Console.WriteLine($"\n========== EMPLEADO {i + 1} ==========");

//     Console.Write("Nombre: ");
//     string nombre = Console.ReadLine();

//     Console.Write("Apellido: ");
//     string apellido = Console.ReadLine();

//     Console.Write("Día de nacimiento: ");
//     int diaNacimiento = int.Parse(Console.ReadLine());

//     Console.Write("Mes de nacimiento: ");
//     int mesNacimiento = int.Parse(Console.ReadLine());

//     Console.Write("Año de nacimiento: ");
//     int anioNacimiento = int.Parse(Console.ReadLine());

//     DateTime fechaNacimiento = new DateTime(anioNacimiento, mesNacimiento, diaNacimiento);

//     Console.Write("Estado civil (C = Casado, S = Soltero): ");
//     char estadoCivil = char.Parse(Console.ReadLine().ToUpper());

//     Console.Write("Día de ingreso: ");
//     int diaIngreso = int.Parse(Console.ReadLine());

//     Console.Write("Mes de ingreso: ");
//     int mesIngreso = int.Parse(Console.ReadLine());

//     Console.Write("Año de ingreso: ");
//     int anioIngreso = int.Parse(Console.ReadLine());

//     DateTime fechaIngreso = new DateTime(anioIngreso, mesIngreso, diaIngreso);

//     Console.Write("Sueldo básico: ");
//     double sueldoBasico = double.Parse(Console.ReadLine());

//     Console.WriteLine("\nCargo:");
//     Console.WriteLine("0 - Auxiliar");
//     Console.WriteLine("1 - Administrativo");
//     Console.WriteLine("2 - Ingeniero");
//     Console.WriteLine("3 - Especialista");
//     Console.WriteLine("4 - Investigador");

//     Console.Write("Seleccione una opción: ");
//     int opcionCargo = int.Parse(Console.ReadLine());

//     cargos cargo = (cargos)opcionCargo;

//     empleados[i] = new Empleado(
//         nombre,
//         apellido,
//         fechaNacimiento,
//         estadoCivil,
//         fechaIngreso,
//         sueldoBasico,
//         cargo);
// }