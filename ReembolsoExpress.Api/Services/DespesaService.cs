using ReembolsoExpress.Api.Exceptions;
using ReembolsoExpress.Api.Models.DTOs;
using ReembolsoExpress.Api.Models.Entities;
using ReembolsoExpress.Api.Models.Enums;
using ReembolsoExpress.Api.Repositories.Interfaces;
using ReembolsoExpress.Api.Services.Interfaces;

namespace ReembolsoExpress.Api.Services;

public class DespesaService : IDespesaService
{
    private readonly IDespesaRepository _repository;

    public DespesaService(IDespesaRepository repository)
    {
        _repository = repository;
    }

    public async Task<DespesaResponseDto> RegistrarDespesaAsync(DespesaRequestDto request)
    {
        var (status, mensagem) = AvaliarDespesa(request.Tipo, request.Valor);

        var despesa = new Despesa
        {
            NomeFuncionario = request.NomeFuncionario,
            Tipo = request.Tipo,
            Valor = request.Valor,
            Status = status,
            DataCriacao = DateTime.UtcNow
        };

        if (status == "RECUSADO")
        {
            throw new DomainException(mensagem);
        }

        var id = await _repository.AdicionarAsync(despesa);
        despesa.Id = id;

        return MapToResponse(despesa);
    }

    private static (string status, string mensagem) AvaliarDespesa(TipoDespesa tipo, decimal valor)
    {
        if (tipo == TipoDespesa.Alimentacao && valor > 100m)
        {
            return ("RECUSADO", $"Despesa de alimentação acima do limite permitido (R$ 100,00). Valor apresentado: R$ {valor:F2}");
        }

        return ("APROVADO", "Despesa aprovada com sucesso");
    }

    private static DespesaResponseDto MapToResponse(Despesa despesa)
    {
        return new DespesaResponseDto
        {
            Id = despesa.Id,
            NomeFuncionario = despesa.NomeFuncionario,
            Tipo = despesa.Tipo,
            Valor = despesa.Valor,
            Status = despesa.Status,
            DataCriacao = despesa.DataCriacao
        };
    }
}