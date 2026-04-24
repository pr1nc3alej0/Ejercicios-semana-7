using System;
class Calculadora
{
    public string Marca { get; set; }
    public string Serie { get; set; }

    public Calculadora(string marca, string serie)
    {
        Marca = marca;
        Serie = serie;
    }

    public double Sumar(double a, double b)
    {
        return a + b;
    }

    public double Restar(double a, double b)
    {
        return a - b;
    }

    public double Multiplicar(double a, double b)
    {
        return a * b;
    }

    public double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("No se puede dividir entre cero");
            return 0;
        }
        return a / b;
    }
}
class CalculadoraCientifica : Calculadora
{
    public CalculadoraCientifica(string marca, string serie) : base(marca, serie)
    {
    }

    public double Potencias(double baseNum, double exponente)
    {
        return Math.Pow(baseNum, exponente);
    }

    public double Raiz(double numero)
    {
        return Math.Sqrt(numero);
    }

    public double Modulo(double a, double b)
    {
        return a % b;
    }

    public double Logaritmo(double numero)
    {
        return Math.Log10(numero);
    }
}
class Program
{
    static void Main(string[] args) {
        Calculadora calc = new Calculadora("Casio", "12345");

        Console.WriteLine("Suma: " + calc.Sumar(10, 5));
        Console.WriteLine("Resta: " + calc.Restar(10, 5));
        Console.WriteLine("Multiplicación: " + calc.Multiplicar(10, 5));
        Console.WriteLine("División: " + calc.Dividir(10, 5));

        CalculadoraCientifica calcCientifica = new CalculadoraCientifica("HP", "67890");

        Console.WriteLine("Potencia: " + calcCientifica.Potencias(2, 3));
        Console.WriteLine("Raíz: " + calcCientifica.Raiz(16));
        Console.WriteLine("Módulo: " + calcCientifica.Modulo(10, 3));
        Console.WriteLine("Logaritmo: " + calcCientifica.Logaritmo(100));
    }
}
