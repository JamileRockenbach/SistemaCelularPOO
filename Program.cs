using System;
using System.Collections.Generic;
using DesafioPOO.Models;

class Program
{
    static void Main()
    {
        var aparelhos = new List<Smartphone>
        {
            new Nokia("123456789", "Nokia 3310", "123", 160),
            new Iphone("987654321", "iPhone 13", "456", 1024)
        };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Gerenciador de Smartphones ===");
            Console.WriteLine("Aparelhos disponíveis:");
            for (int i = 0; i < aparelhos.Count; i++)
            {
                var a = aparelhos[i];
                string info;
                try
                {
                    info = a.ToString();
                }
                catch
                {
                    info = $"{a.Modelo} ({a.Numero}) - ID: {a.ID}";
                }
                Console.WriteLine($"[{i}] {info}");
            }

            Console.WriteLine();
            Console.WriteLine("Opções:");
            Console.WriteLine("1 - Selecionar aparelho");
            Console.WriteLine("2 - Adicionar aparelho (rápido)");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha uma opção: ");
            var opc = Console.ReadLine();

            if (opc == "3") break;

            switch (opc)
            {
                case "1":
                    SelecionarAparelhoMenu(aparelhos);
                    break;
                case "2":
                    AdicionarAparelhoRapido(aparelhos);
                    break;
                default:
                    Console.WriteLine("Opção inválida. Pressione Enter para continuar...");
                    Console.ReadLine();
                    break;
            }
        }

        Console.WriteLine("Programa finalizado. Até mais!");
    }

    static void SelecionarAparelhoMenu(List<Smartphone> aparelhos)
    {
        Console.Write("Digite o índice do aparelho: ");
        if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= aparelhos.Count)
        {
            Console.WriteLine("Índice inválido. Pressione Enter para voltar...");
            Console.ReadLine();
            return;
        }

        var aparelho = aparelhos[idx];

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"--- {aparelho.Modelo} ({aparelho.Numero}) ---");
            Console.WriteLine("1 - Ligar");
            Console.WriteLine("2 - Receber ligação");
            Console.WriteLine("3 - Instalar aplicativo");
            Console.WriteLine("4 - Ver detalhes");
            Console.WriteLine("5 - Voltar ao menu principal");
            Console.Write("Escolha: ");
            var opc = Console.ReadLine();

            if (opc == "5") break;

            switch (opc)
            {
                case "1":
                    aparelho.Ligar();
                    Pausa();
                    break;
                case "2":
                    aparelho.ReceberLigacao();
                    Pausa();
                    break;
                case "3":
                    Console.Write("Nome do aplicativo: ");
                    var nomeApp = Console.ReadLine();
                    try
                    {
                        aparelho.InstalarAplicativo(nomeApp);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erro ao instalar: {ex.Message}");
                    }
                    Pausa();
                    break;
                case "4":
                    MostrarDetalhes(aparelho);
                    Pausa();
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    Pausa();
                    break;
            }
        }
    }

    static void AdicionarAparelhoRapido(List<Smartphone> aparelhos)
    {
        Console.Write("Marca (iphone/nokia): ");
        var marca = (Console.ReadLine() ?? "").Trim().ToLower();
        Console.Write("Número: ");
        var numero = Console.ReadLine() ?? "";
        Console.Write("Modelo: ");
        var modelo = Console.ReadLine() ?? "";
        Console.Write("ID: ");
        var id = Console.ReadLine() ?? "";
        Console.Write("Memória (MB): ");
        if (!int.TryParse(Console.ReadLine(), out int memoria) || memoria <= 0)
        {
            Console.WriteLine("Memória inválida. Pressione Enter para voltar...");
            Console.ReadLine();
            return;
        }

        Smartphone novo = null;
        if (marca.Contains("iphone"))
            novo = new Iphone(numero, modelo, id, memoria);
        else
            novo = new Nokia(numero, modelo, id, memoria);

        aparelhos.Add(novo);
        Console.WriteLine("Aparelho adicionado com sucesso! Pressione Enter para continuar...");
        Console.ReadLine();
    }

    static void MostrarDetalhes(Smartphone s)
    {
        Console.WriteLine("Detalhes do aparelho:");
        Console.WriteLine($"Modelo: {s.Modelo}");
        Console.WriteLine($"Número: {s.Numero}");
        Console.WriteLine($"ID: {s.ID}");
        Console.WriteLine($"Memória: {s.Memoria}MB");
    }

    static void Pausa()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}