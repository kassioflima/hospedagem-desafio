using Hospedagem.Models;
using Xunit;

namespace Hospedagem.Tests;

public class ReservaTests
{
    [Fact]
    public void CadastrarSuite_DeveAceitarSuiteValida()
    {
        var r = new Reserva(5);
        var s = new Suite("Std", 2, 100m);
        r.CadastrarSuite(s);
        // Sem exceção significa ok
    }

    [Fact]
    public void CadastrarSuite_DeveLancar_QuandoSuiteNull()
    {
        var r = new Reserva(3);
        Assert.Throws<ArgumentNullException>(() => r.CadastrarSuite(null!));
    }

    [Fact]
    public void CadastrarHospedes_DeveLancar_QuandoSuiteNaoCadastrada()
    {
        var r = new Reserva(3);
        var hospedes = new List<Pessoa> { new Pessoa("Ana", "Souza") };
        var ex = Assert.Throws<InvalidOperationException>(() => r.CadastrarHospedes(hospedes));
        Assert.Contains("Cadastre uma suíte", ex.Message);
    }

    [Fact]
    public void CadastrarHospedes_DeveLancar_QuandoListaVazia()
    {
        var r = new Reserva(3);
        r.CadastrarSuite(new Suite("Std", 2, 100m));
        Assert.Throws<ArgumentException>(() => r.CadastrarHospedes(new List<Pessoa>()));
    }

    [Fact]
    public void CadastrarHospedes_DeveLancar_QuandoExcederCapacidade()
    {
        var r = new Reserva(3);
        r.CadastrarSuite(new Suite("Std", 2, 100m));
        var hospedes = new List<Pessoa> {
            new Pessoa("A","B"),
            new Pessoa("C","D"),
            new Pessoa("E","F")
        };

        var ex = Assert.Throws<InvalidOperationException>(() => r.CadastrarHospedes(hospedes));
        Assert.Contains("Capacidade excedida", ex.Message);
    }

    [Fact]
    public void ObterQuantidadeHospedes_DeveRetornarQuantidadeCorreta()
    {
        var r = new Reserva(2);
        r.CadastrarSuite(new Suite("Std", 3, 100m));
        r.CadastrarHospedes(new List<Pessoa> {
            new Pessoa("Ana","Silva"),
            new Pessoa("Bruno","Lima")
        });

        Assert.Equal(2, r.ObterQuantidadeHospedes());
    }

    [Theory]
    [InlineData(1, 100, 1, 100)]      // 1 dia, R$100 = 100
    [InlineData(5, 150, 5, 750)]      // 5 dias, 150 = 750
    [InlineData(11, 200, 11, 1980)]   // 11 dias, 200 = 2200 -10% = 1980
    [InlineData(15, 99.9, 15, 1348.650)] // 15 * 99.9 = 1498.5 - 10% = 1348.65 (arredonda para 1348.5 por precisão binária? usar decimal para exato)
    public void CalcularValorDiaria_DeveCalcularComOuSemDesconto(
        int dias, decimal valorDiaria, int _, decimal esperado) // '_' é ignorado, serve para manter os dados legíveis
    {
        var r = new Reserva(dias);
        r.CadastrarSuite(new Suite("Std", 2, valorDiaria));
        r.CadastrarHospedes(new List<Pessoa> { new Pessoa("X","Y") });
        var total = r.CalcularValorDiaria();
        Assert.Equal(esperado, total);
    }

    [Fact]
    public void CalcularValorDiaria_DeveLancar_QuandoSemSuite()
    {
        var r = new Reserva(3);
        Assert.Throws<InvalidOperationException>(() => r.CalcularValorDiaria());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Construtor_DeveLancar_QuandoDiasReservadosInvalidos(int dias)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Reserva(dias));
    }
}