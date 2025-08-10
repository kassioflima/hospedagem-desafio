using Hospedagem.Models;
using Xunit;

namespace Hospedagem.Tests;

public class PessoaTests
{
    [Fact]
    public void NomeCompleto_DeveConcatenar_NomeESobrenome()
    {
        var p = new Pessoa("Maria", "Silva");
        Assert.Equal("Maria Silva", p.NomeCompleto);
    }

    [Fact]
    public void NomeCompleto_DeveRetornarSomenteNome_QuandoSemSobrenome()
    {
        var p = new Pessoa("João", "");
        Assert.Equal("João", p.NomeCompleto);
    }
}