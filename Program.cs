namespace Lista
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> Perguntas = [
                "Telefonou para a vítima?",
               "Esteve no local do crime?",
               "Mora perto da vítima?",
               "Devia para a vítima?",
               "Já trabalhou com a vítima?"

            ];

            List<string> Respostas = [];

            Console.WriteLine("--- INTERROGATÓRIO ---");
            Console.WriteLine("Responda com 'S (Sim) ou 'N' (Não) para cada pergunta:\n");

            foreach (var p in Perguntas)
            {
                while (true)
                {
                    Console.WriteLine($"{p} [S/N]: ");
                    string entrada = Console.ReadLine().Trim().ToLower();

                    if (entrada is "sim" or "s")
                    {
                        Respostas.Add(true);
                        break;
                    }

                    if (entrada is "não" or "n" or "nao")
                    {
                        Respostas.Add(false);
                        break;
                    }

                    Console.WriteLine("Resposta inválida! Por favor, responda apenas com 'S' ou 'N'. ");

                }
            }

            int Afirmativas = Respostas.Count(x => x);

            string classificacao = Afirmativas switch
            {
                2 => "Suspeita",
                3 or 4 => "Cúmplice",
                5 => "Assassino",
                _ => "Inocente" //Trata o caso com 0 ou com 1
            };

            Console.WriteLine("\n--- VEREDITO FINAL ---");
            Console.WriteLine($"Total de respostas 'Sim': {Afirmativas}");
            Console.WriteLine($"Classificação: {classificacao}");
        }

    }
}