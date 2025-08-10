using Hospedagem.Models;
using Xunit;

namespace Hospedagem.Tests;

public class SuiteTests
{
    [Fact]
    public void Construtor_DeveAtribuirPropriedadesValidas()
    {
        var s = new Suite("Master", 3, 200m);
        Assert.Equal("Master", s.TipoSuite);
        Assert.Equal(3, s.Capacidade);
        Assert.Equal(200m, s.ValorDiaria);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Construtor_DeveLancar_QuandoCapacidadeInvalida(int capacidade)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Suite("Std", capacidade, 100m));
    }

    [Fact]
    public void Construtor_DeveLancar_QuandoValorDiariaNegativo()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Suite("Std", 2, -10m));
    }
}