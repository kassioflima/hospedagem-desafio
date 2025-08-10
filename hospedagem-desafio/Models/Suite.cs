namespace Hospedagem.Models;

public class Suite
{
    public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
    {
        if (capacidade <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidade), "Capacidade deve ser maior que zero.");
        if (valorDiaria < 0)
            throw new ArgumentOutOfRangeException(nameof(valorDiaria), "Valor da diária não pode ser negativo.");

        TipoSuite = tipoSuite?.Trim() ?? string.Empty;
        Capacidade = capacidade;
        ValorDiaria = valorDiaria;
    }

    public string TipoSuite { get; private set; }
    public int Capacidade { get; private set; }
    public decimal ValorDiaria { get; private set; }
}