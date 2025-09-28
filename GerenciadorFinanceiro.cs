// GerenciadorFinanceiro.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class GerenciadorFinanceiro
{
    private List<Transacao> _transacoes;
    private readonly string _caminhoArquivo = "transacoes.json";

    public GerenciadorFinanceiro()
    {
        _transacoes = new List<Transacao>();
        CarregarDados();
    }

    public void AdicionarTransacao(Transacao transacao)
    {
        _transacoes.Add(transacao);
        Console.WriteLine("Transação adicionada com sucesso!");
    }

    public void ListarTransacoes()
    {
        if (!_transacoes.Any())
        {
            Console.WriteLine("Nenhuma transação registrada.");
            return;
        }

        Console.WriteLine("--- Lista de Transações ---");
        foreach (var transacao in _transacoes.OrderBy(t => t.Data))
        {
            // Define a cor baseada no tipo de transação
            Console.ForegroundColor = transacao.Tipo == TipoTransacao.Receita ? ConsoleColor.Green : ConsoleColor.Red;
            
            string simbolo = transacao.Tipo == TipoTransacao.Receita ? "+" : "-";
            Console.WriteLine($"{transacao.Data:dd/MM/yyyy} | {transacao.Descricao,-20} | {transacao.Categoria,-15} | {simbolo} R$ {transacao.Valor:F2}");

            Console.ResetColor();
        }
    }

    public decimal CalcularSaldo()
    {
        decimal receitas = _transacoes.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor);
        decimal despesas = _transacoes.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor);
        return receitas - despesas;
    }

    public void SalvarDados()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(_transacoes, options);
        File.WriteAllText(_caminhoArquivo, jsonString);
        Console.WriteLine($"Dados salvos com sucesso em {_caminhoArquivo}");
    }

    public void CarregarDados()
    {
        try
        {
            if (File.Exists(_caminhoArquivo))
            {
                string jsonString = File.ReadAllText(_caminhoArquivo);
                var transacoesCarregadas = JsonSerializer.Deserialize<List<Transacao>>(jsonString);
                if (transacoesCarregadas != null)
                {
                    _transacoes = transacoesCarregadas;
                    Console.WriteLine("Dados carregados com sucesso.");
                }
            }
            else
            {
                Console.WriteLine("Arquivo de dados não encontrado. Um novo será criado ao salvar.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro ao carregar os dados: {ex.Message}");
        }
    }
}