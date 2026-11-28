using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.Write("Digite a sua nota (0 a 10): ");
        string? entrada = Console.ReadLine();

        // Aceita tanto vírgula quanto ponto como separador decimal
        entrada = entrada?.Replace(',', '.');

        if (!double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double nota) || nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida! Digite um valor entre 0 e 10.");
            return;
        }

        if (nota >= 7.0)
        {
            Console.WriteLine("Situação: Aprovado");
        }
        else if (nota >= 5.0)
        {
            Console.WriteLine("Situação: Recuperação");
        }
        else
        {
            Console.WriteLine("Situação: Reprovado");
        }
    }
}

