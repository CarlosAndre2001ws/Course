using System.Formats.Asn1;

namespace Course.Secoes.Secao_8.Aula124;

public class Program
{
    public static void Run()
    {
        try
        {
            int n1 = int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());

            int result = n1 / n2;
            Console.WriteLine(result);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error! " + e.Message);
        }
    }
}