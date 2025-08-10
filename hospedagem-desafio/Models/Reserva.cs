namespace Hospedagem.Models;

public class Reserva
{
    private readonly List<Pessoa> _hospedes = new();

    public Reserva(int diasReservados)
    {
        if (diasReservados <= 0)
            throw new ArgumentOutOfRangeException(nameof(diasReservados), "Dias reservados deve ser maior que zero.");
        DiasReservados = diasReservados;
    }

    public Suite? Suite { get; private set; }
    public int DiasReservados { get; private set; }

    public void CadastrarSuite(Suite suite)
    {
        Suite = suite ?? throw new ArgumentNullException(nameof(suite));
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        if (Suite is null)
            throw new InvalidOperationException("Cadastre uma suíte antes de cadastrar hóspedes.");
        if (hospedes is null || hospedes.Count == 0)
            throw new ArgumentException("A lista de hóspedes não pode ser vazia.", nameof(hospedes));
        if (hospedes.Count > Suite.Capacidade)
            throw new InvalidOperationException($"Capacidade excedida: suíte comporta {Suite.Capacidade} e foram informados {hospedes.Count} hóspedes.");

        _hospedes.Clear();
        _hospedes.AddRange(hospedes);
    }

    public int ObterQuantidadeHospedes() => _hospedes.Count;

    public decimal CalcularValorDiaria()
    {
        if (Suite is null)
            throw new InvalidOperationException("Suite não cadastrada na reserva.");
        decimal total = DiasReservados * Suite.ValorDiaria;
        if (DiasReservados > 10)
            total *= 0.90m; // desconto de 10%
        return total;
    }
}