namespace EspacioCalculadora;

public class Calculadora
{
    // atributo
    private double dato;

    // métodos
    public void Sumar(double termino)
    {
        dato += termino;
    }

    public void Restar(double termino)
    {
        dato -= termino;
    }

    public void Multiplicar(double termino)
    {
        dato *= termino;
    }

    public void Dividir(double termino)
    {
        if (termino != 0)
            dato /= termino;
        else
            Console.WriteLine("Error: No se puede dividir por cero");
    }

    public void Limpiar()
    {
        dato = 0;
    }

    // propiedades
    public double Resultado
    {
        get => dato;
    }
}