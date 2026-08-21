namespace Investigacao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> perguntas = new List<string>();
            perguntas.Add("Telefonou para a vítima? (s/n)");
            perguntas.Add("Esteve no local do crime? (s/n)");
            perguntas.Add("Mora perto da vítima? (s/n)");
            perguntas.Add("Devia para a vítima? (s/n)");
            perguntas.Add("Já trabalhou com a vítima? (s/n)");

            int sim = 0;

            Console.WriteLine(perguntas[0]);
            string r1 = Console.ReadLine().ToLower();
            if (r1 == "s" || r1 == "sim")
            {
                sim = sim + 1;
            }

            Console.WriteLine(perguntas[1]);
            string r2 = Console.ReadLine().ToLower();
            if (r2 == "s" || r2 == "sim")
            {
                sim = sim + 1;
            }

            Console.WriteLine(perguntas[2]);
            string r3 = Console.ReadLine().ToLower();
            if (r3 == "s" || r3 == "sim")
            {
                sim = sim + 1;
            }

            Console.WriteLine(perguntas[3]);
            string r4 = Console.ReadLine().ToLower();
            if (r4 == "s" || r4 == "sim")
            {
                sim = sim + 1;
            }

            Console.WriteLine(perguntas[4]);
            string r5 = Console.ReadLine().ToLower();
            if (r5 == "s" || r5 == "sim")
            {
                sim = sim + 1;
            }

            Console.WriteLine("\nTotal de respostas SIM: " + sim);

            if (sim == 5)
            {
                Console.WriteLine("Classificação: Assassino");
            }
            else if (sim == 3 || sim == 4)
            {
                Console.WriteLine("Classificação: Cúmplice");
            }
            else if (sim == 2)
            {
                Console.WriteLine("Classificação: Suspeita");
            }
            else
            {
                Console.WriteLine("Classificação: Inocente");
            }
        }
    }
}