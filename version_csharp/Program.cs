using System;

namespace VersionCSharp
{
    class Program
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("=== Classificador de Nível de Herói ===");

            while (true)
            {
                Console.WriteLine("Digite o nome do herói:");
                string nome = Console.ReadLine();

                Console.WriteLine("Digite a quantidade de XP do herói:");
                if(!int.TryParse(Console.ReadLine(), out int XP))
                {
                    Console.WriteLine("XP inválido. Por favor, insira um número inteiro.");
                    return;
                }

                Hero heroi = new Hero(nome, XP);

                string nivel;
            
                switch (heroi.XP)
                {
                    case < 1000:
                        nivel = "Ferro";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                    break;
                    case >= 1000 and < 2000:
                        nivel = "Bronze";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                    case >= 2000 and < 5000:
                        nivel = "Prata";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                    case >= 5000 and < 7000:
                        nivel = "Ouro";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                    case >= 7000 and < 8500:
                        nivel = "Platina";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                    case >= 8501 and < 12599:
                        nivel = "Ascendente";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                    case >= 12601 and < 14999:
                        nivel = "Imortal";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;               
                    default:
                        nivel = "Radiante";
                        Console.WriteLine($"O Herói de nome **{heroi.Nome}**, está no nível **{nivel}**");
                        break;
                };
                Console.WriteLine("Deseja classificar outro herói? (s/n)");
                string resposta = Console.ReadLine().ToLower();
                if (resposta != "s")
                {
                    break;
            }
        }

        Console.WriteLine("Encerrando o classificador de nível de herói. Até mais!");
        }
        public class Hero
        {
            public string Nome { get; set; }
            public int XP { get; set; }

            public Hero(string nome, int xp)
            {
                Nome = nome;
                XP = xp;
            }
        }
    }
}