using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el lado AB:");
        double AB = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el lado BC:");
        double BC = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el lado CA:");
        double CA = Convert.ToDouble(Console.ReadLine());

        
        if (EsTrianguloValido(AB, BC, CA))
        {
            string tipo = TipoTriangulo(AB, BC, CA);
            Console.WriteLine($"El triángulo es: {tipo}");
        }
        else
        {
            Console.WriteLine("Las medidas ingresadas no forman un triángulo válido.");
        }
    }

    static bool EsTrianguloValido(double AB, double BC, double CA)
    {
        // La suma de dos lados debe ser mayor que el tercer lado
        return (AB + BC > CA) && (AB + CA > BC) && (BC + CA > AB);
    }

    static string TipoTriangulo(double AB, double BC, double CA)
    {
        if (AB == BC && BC == CA)
        {
            return "Equilátero";
        }
        else if (AB == BC || AB == CA || BC == CA)
        {
            return "Isósceles";
        }
        else
        {
            return "Escaleno";
        }
    }
}
