using FluentAssertions;
using Moq;
using ReembolsoExpress.Api.Exceptions;
using ReembolsoExpress.Api.Models.DTOs;
using ReembolsoExpress.Api.Models.Enums;
using ReembolsoExpress.Api.Repositories.Interfaces;
using ReembolsoExpress.Api.Services;
using Xunit;

namespace ReembolsoExpress.Tests.Services;

public class DespesaServiceTests
{
    private readonly Mock<IDespesaRepository> _repositoryMock;
    private readonly DespesaService _service;

    public DespesaServiceTests()
    {
        _repositoryMock = new Mock<IDespesaRepository>();
        _service = new DespesaService(_repositoryMock.Object);
    }

    [Fact]
    public async Task RegistrarDespesaAsync_TransporteValorBaixo_DeveAprovar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "João Silva",
            Tipo = TipoDespesa.Transporte,
            Valor = 50.00m
        };

        _repositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<ReembolsoExpress.Api.Models.Entities.Despesa>()))
            .ReturnsAsync(1);

        var resultado = await _service.RegistrarDespesaAsync(request);

        resultado.Status.Should().Be("APROVADO");
        resultado.NomeFuncionario.Should().Be("João Silva");
    }

    [Fact]
    public async Task RegistrarDespesaAsync_TransporteValorAlto_DeveAprovar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "Maria Santos",
            Tipo = TipoDespesa.Transporte,
            Valor = 500.00m
        };

        _repositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<ReembolsoExpress.Api.Models.Entities.Despesa>()))
            .ReturnsAsync(1);

        var resultado = await _service.RegistrarDespesaAsync(request);

        resultado.Status.Should().Be("APROVADO");
    }

    [Fact]
    public async Task RegistrarDespesaAsync_AlimentacaoNoLimite_DeveAprovar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "Pedro Costa",
            Tipo = TipoDespesa.Alimentacao,
            Valor = 100.00m
        };

        _repositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<ReembolsoExpress.Api.Models.Entities.Despesa>()))
            .ReturnsAsync(1);

        var resultado = await _service.RegistrarDespesaAsync(request);

        resultado.Status.Should().Be("APROVADO");
    }

    [Fact]
    public async Task RegistrarDespesaAsync_AlimentacaoAbaixoLimite_DeveAprovar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "Ana Oliveira",
            Tipo = TipoDespesa.Alimentacao,
            Valor = 85.50m
        };

        _repositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<ReembolsoExpress.Api.Models.Entities.Despesa>()))
            .ReturnsAsync(1);

        var resultado = await _service.RegistrarDespesaAsync(request);

        resultado.Status.Should().Be("APROVADO");
    }

    [Fact]
    public async Task RegistrarDespesaAsync_AlimentacaoAcimaLimite_DeveRecusar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "Carlos Lima",
            Tipo = TipoDespesa.Alimentacao,
            Valor = 100.01m
        };

        var act = () => _service.RegistrarDespesaAsync(request);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*acima do limite*");
    }

    [Fact]
    public async Task RegistrarDespesaAsync_AlimentacaoSignificativamenteAcima_DeveRecusar()
    {
        var request = new DespesaRequestDto
        {
            NomeFuncionario = "Paulo Souza",
            Tipo = TipoDespesa.Alimentacao,
            Valor = 150.00m
        };

        var act = () => _service.RegistrarDespesaAsync(request);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*acima do limite*");
    }
}