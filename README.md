# Desafio: Sistema de Hospedagem (DIO - Trilha .NET)

Implementação de um sistema simples de hospedagem para praticar POO em C#.
Utiliza 3 classes principais:

- `Pessoa`: representa o hóspede (nome e sobrenome).
- `Suite`: representa a suíte (tipo, capacidade e valor da diária).
- `Reserva`: relaciona hóspedes e suíte, com regras de negócio.

## Regras de negócio
- A quantidade de hóspedes **não pode exceder** a capacidade da suíte.
- O método `ObterQuantidadeHospedes()` retorna o total de hóspedes da reserva.
- O método `CalcularValorDiaria()` retorna `dias * valorDiaria` e **aplica 10% de desconto** quando `dias > 10`.

## Como rodar
Requisitos: .NET 8.0 SDK

```bash
cd Hospedagem
dotnet run
```

## Estrutura
```
Hospedagem/
  Hospedagem.csproj
  Program.cs
  Models/
    Pessoa.cs
    Suite.cs
    Reserva.cs
```

## Publicar no seu GitHub
1. Crie um repositório novo (ex.: `desafio-hospedagem`).
2. Suba o conteúdo da pasta `Hospedagem`:
   ```bash
   git init
   git add .
   git commit -m "feat: desafio hospedagem (Pessoa, Suite, Reserva)"
   git branch -M main
   git remote add origin <url-do-seu-repo>
   git push -u origin main
   ```

---

> Desafio inspirado em: digitalinnovationone/trilha-net-explorando-desafio

## Testes unitários (xUnit) e Cobertura
O projeto inclui um pacote de testes em `Hospedagem.Tests` com **xUnit** e coleta de cobertura via **coverlet**.

### Rodar testes
```bash
dotnet test Hospedagem.Tests -c Release
```

### Gerar cobertura (lcov e opencover)
```bash
dotnet test Hospedagem.Tests -c Release /p:CollectCoverage=true /p:CoverletOutputFormat=lcov,opencover
```
Os relatórios serão gerados automaticamente (via `Directory.Build.props`) dentro da pasta `Hospedagem.Tests/TestResults/...`.
Para **enforçar** um mínimo de cobertura (ex.: 85% linhas), rode:
```bash
dotnet test Hospedagem.Tests -c Release /p:Threshold=85 /p:ThresholdType=line
```
Se a cobertura ficar abaixo do limite, o `dotnet test` falha — ajudando a manter qualidade.

### O que é coberto
- Casos felizes e de erro para `Pessoa`, `Suite` e `Reserva`.
- Cálculo da diária com e sem desconto de 10% (para estadias > 10 dias).
- Regras de capacidade e validações de argumentos.
