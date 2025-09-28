// Program.cs
using System;

class Program
{
    // Instancia o nosso gerenciador, que já tenta carregar os dados salvos
    static GerenciadorFinanceiro gerenciador = new GerenciadorFinanceiro();

    static void Main(string[] args)
    {
        bool sair = false;
        while (!sair)
        {
            ExibirMenu();
            Console.Write("Escolha uma opção: ");
            string? opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarReceita();
                    break;
                case "2":
                    AdicionarDespesa();
                    break;
                case "3":
                    ListarTransacoes();
                    break;
                case "4":
                    ExibirSaldo();
                    break;
                case "5":
                    gerenciador.SalvarDados();
                    break;
                case "6":
                    Console.WriteLine("Salvando dados antes de sair...");
                    gerenciador.SalvarDados();
                    sair = true;
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
            PressioneQualquerTecla();
        }
    }

    static void ExibirMenu()
    {
        Console.Clear();
        Console.WriteLine("=====================================");
        Console.WriteLine("    Gerenciador de Finanças Pessoais   ");
        Console.WriteLine("=====================================");
        Console.WriteLine("1. Adicionar Receita");
        Console.WriteLine("2. Adicionar Despesa");
        Console.WriteLine("3. Listar Todas as Transações");
        Console.WriteLine("4. Exibir Saldo Atual");
        Console.WriteLine("5. Salvar Dados");
        Console.WriteLine("6. Sair");
        Console.WriteLine("=====================================");
    }

    static void AdicionarReceita()
    {
        AdicionarTransacao(TipoTransacao.Receita);
    }

    static void AdicionarDespesa()
    {
        AdicionarTransacao(TipoTransacao.Despesa);
    }

    static void AdicionarTransacao(TipoTransacao tipo)
    {
        Console.Clear();
        Console.WriteLine($"--- Adicionar Nova {tipo} ---");

        Console.Write("Descrição: ");
        string descricao = Console.ReadLine() ?? "N/A";

        decimal valor;
        while (true)
        {
            Console.Write("Valor (ex: 50,25): ");
            if (decimal.TryParse(Console.ReadLine(), out valor))
            {
                break;
            }
            Console.WriteLine("Valor inválido. Por favor, insira um número.");
        }

        Console.Write("Categoria (ex: Salário, Alimentação, Transporte): ");
        string categoria = Console.ReadLine() ?? "Geral";

        DateTime data;
        while (true)
        {
            Console.Write($"Data (dd/MM/yyyy) ou deixe em branco para hoje ({DateTime.Now:dd/MM/yyyy}): ");
            string? dataInput = Console.ReadLine();
            if (string.IsNullOrEmpty(dataInput))
            {
                data = DateTime.Now;
                break;
            }
            if (DateTime.TryParse(dataInput, out data))
            {
                break;
            }
            Console.WriteLine("Data inválida. Use o formato dd/MM/yyyy.");
        }

        Transacao novaTransacao = new Transacao(data, descricao, valor, categoria, tipo);
        gerenciador.AdicionarTransacao(novaTransacao);
    }

    static void ListarTransacoes()
    {
        Console.Clear();
        gerenciador.ListarTransacoes();
    }

    static void ExibirSaldo()
    {
        Console.Clear();
        decimal saldo = gerenciador.CalcularSaldo();
        Console.ForegroundColor = saldo >= 0 ? ConsoleColor.Cyan : ConsoleColor.Magenta;
        Console.WriteLine("--- Saldo Atual ---");
        Console.WriteLine($"Seu saldo é: R$ {saldo:F2}");
        Console.ResetColor();
    }

    static void PressioneQualquerTecla()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }
}