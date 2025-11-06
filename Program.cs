
namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("fale sua idade:");

            int idade = int.Parse(Console.ReadLine());

            if (idade >= 0 && idade <= 11)
            {
                Console.WriteLine("você é uma criança");
            }
            else if (idade >= 12 && idade <= 18)
            {
                Console.WriteLine("você é uma pessoa adolescente");
            }
            else if (idade >= 19 && idade <= 60)
            {
                Console.WriteLine("você é um adulto");
            }
            else
            {
                Console.WriteLine("você é um idoso");
            }

            Console.ReadLine();
        }
    }
}
