using ReembolsoExpress.Api.Models.DTOs;

namespace ReembolsoExpress.Api.Services.Interfaces;

public interface IDespesaService
{
    Task<DespesaResponseDto> RegistrarDespesaAsync(DespesaRequestDto request);
}