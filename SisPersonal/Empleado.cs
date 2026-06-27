namespace EspacioEmpleado;

public enum Cargos
{
    Auxiliar,
    Administrativo,
    Ingeniero,
    Especialista,
    Investigador
}

public class Empleado
{
    // atributos
    private string nombre;
    private string apellido;
    private DateTime fechaNacimiento;
    private char estadoCivil;
    private DateTime fechaIngreso;
    private double sueldoBasico;
    private Cargos cargo;

    // constructor
    public Empleado(
    string nombre,
    string apellido,
    DateTime fechaNacimiento,
    char estadoCivil,
    DateTime fechaIngreso,
    double sueldoBasico,
    Cargos cargo)
    {
        this.nombre = nombre;
        this.apellido = apellido;
        this.fechaNacimiento = fechaNacimiento;
        this.estadoCivil = estadoCivil;
        this.fechaIngreso = fechaIngreso;
        this.sueldoBasico = sueldoBasico;
        this.cargo = cargo;
    }

    // propiedades
    public string Nombre
    {
        get => nombre;
    }

    public string Apellido
    {
        get => apellido;
    }

    public DateTime FechaNacimiento
    {
        get => fechaNacimiento;
    }

    public char EstadoCivil
    {
        get => estadoCivil;
    }

    public DateTime FechaIngreso
    {
        get => fechaIngreso;
    }

    public double SueldoBasico
    {
        get => sueldoBasico;
    }

    public Cargos Cargo
    {
        get => cargo;
    }

    // métodos
    public int Antiguedad()
    {
        int antiguedad = DateTime.Now.Year - fechaIngreso.Year;

        // Comprobar si ya pasó el aniversario de ingreso.
        if (DateTime.Now.Month < fechaIngreso.Month)
        {
            antiguedad--;
        }
        else
        {
            if (DateTime.Now.Month == fechaIngreso.Month)
            {
                if (DateTime.Now.Day < fechaIngreso.Day)
                {
                    antiguedad--;
                }
            }
        }

        // Opcion 2
        // if (DateTime.Now < fechaIngreso.AddYears(antiguedad))
        // {
        //     antiguedad--;
        // }

        return antiguedad;
    }

    public int Edad()
    {
        int edad = DateTime.Now.Year - fechaNacimiento.Year;

        if (DateTime.Now.Month < fechaNacimiento.Month)
        {
            edad--;
        }
        else
        {
            if (DateTime.Now.Month == fechaNacimiento.Month)
            {
                if (DateTime.Now.Day < fechaNacimiento.Day)
                {
                    edad--;
                }
            }
        }

        // Opcion 2
        // if (DateTime.Now < fechaNacimiento.AddYears(edad))
        // {
        //     edad--;
        // }

        return edad;
    }

    public int AniosParaJubilarse()
    {
        int faltan = 65 - Edad();

        if (faltan < 0)
        {
            return 0;
        }

        return faltan;
    }

    public double Salario()
    {
        int antiguedad = Antiguedad();
        double adicional;

        if (antiguedad < 20)
        {
            adicional = sueldoBasico * (antiguedad * 0.01);
        }
        else
        {
            adicional = sueldoBasico * 0.25;
        }

        if (cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
        {
            adicional *= 1.5;
        }

        if (estadoCivil == 'C')
        {
            adicional += 150000;
        }

        return sueldoBasico + adicional;
    }
}