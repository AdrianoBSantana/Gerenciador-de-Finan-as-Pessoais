// Transacao.cs
using System;

// Enum para definir claramente o tipo da transação
public enum TipoTransacao
{
    Receita,
    Despesa
}

public class Transacao
{
    /// <summary>
    /// A data em que a transação ocorreu.
    /// </summary>
    public DateTime Data { get; set; }

    /// <summary>
    /// Uma breve descrição da transação (ex: "Salário", "Almoço").
    /// </summary>
    public string Descricao { get; set; }

    /// <summary>
    /// O valor monetário. Usamos 'decimal' para precisão financeira.
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>
    /// A categoria da transação (ex: "Trabalho", "Alimentação").
    /// </summary>
    public string Categoria { get; set; }

    /// <summary>
    /// O tipo da transação: Receita ou Despesa.
    /// </summary>
    public TipoTransacao Tipo { get; set; }

    // Construtor para facilitar a criação de novas transações
    public Transacao(DateTime data, string descricao, decimal valor, string categoria, TipoTransacao tipo)
    {
        Data = data;
        Descricao = descricao;
        // Garantimos que o valor seja sempre positivo e o tipo controle se soma ou subtrai
        Valor = Math.Abs(valor); 
        Categoria = categoria;
        Tipo = tipo;
    }
}