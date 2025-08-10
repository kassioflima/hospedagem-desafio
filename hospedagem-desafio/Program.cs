using Hospedagem.Models;

Console.WriteLine("=== Sistema de Hospedagem (Desafio) ===");

try
{
    // Entrada básica
    Console.Write("Tipo da suíte: ");
    var tipo = Console.ReadLine();

    Console.Write("Capacidade da suíte: ");
    int capacidade = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Valor da diária (ex: 199.90): ");
    decimal valorDiaria = decimal.Parse(Console.ReadLine() ?? "0");

    var suite = new Suite(tipo ?? "Padrão", capacidade, valorDiaria);

    Console.Write("Dias reservados: ");
    int dias = int.Parse(Console.ReadLine() ?? "1");
    var reserva = new Reserva(dias);
    reserva.CadastrarSuite(suite);

    Console.Write("Quantidade de hóspedes: ");
    int qtdHospedes = int.Parse(Console.ReadLine() ?? "1");

    var hospedes = new List<Pessoa>();
    for (int i = 1; i <= qtdHospedes; i++)
    {
        Console.Write($"Hóspede {i} - Nome: ");
        var nome = Console.ReadLine() ?? string.Empty;
        Console.Write($"Hóspede {i} - Sobrenome: ");
        var sobrenome = Console.ReadLine() ?? string.Empty;
        hospedes.Add(new Pessoa(nome, sobrenome));
    }

    reserva.CadastrarHospedes(hospedes);

    Console.WriteLine();
    Console.WriteLine($"Hóspedes cadastrados: {reserva.ObterQuantidadeHospedes()}");
    Console.WriteLine($"Valor total da hospedagem: R$ {reserva.CalcularValorDiaria():0.00}");
    Console.WriteLine("(Desconto de 10% aplicado automaticamente para estadias > 10 dias)");

    Console.WriteLine("\nPressione qualquer tecla para sair...");
    Console.ReadKey();
}
catch (Exception ex)
{
    Console.WriteLine($"Erro: {ex.Message}");
    Console.WriteLine("Pressione qualquer tecla para sair...");
    Console.ReadKey();
}