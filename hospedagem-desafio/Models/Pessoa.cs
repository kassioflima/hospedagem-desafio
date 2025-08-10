namespace Hospedagem.Models;

public class Pessoa
{
    public Pessoa(string nome, string sobrenome)
    {
        Nome = nome?.Trim() ?? string.Empty;
        Sobrenome = sobrenome?.Trim() ?? string.Empty;
    }

    public string Nome { get; private set; }
    public string Sobrenome { get; private set; }

    public string NomeCompleto => string.IsNullOrWhiteSpace(Sobrenome)
        ? Nome
        : $"{Nome} {Sobrenome}";
}