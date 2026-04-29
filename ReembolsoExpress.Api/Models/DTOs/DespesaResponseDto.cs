using ReembolsoExpress.Api.Models.Enums;

namespace ReembolsoExpress.Api.Models.DTOs;

public class DespesaResponseDto
{
    public int Id { get; set; }
    public string NomeFuncionario { get; set; } = string.Empty;
    public TipoDespesa Tipo { get; set; }
    public decimal Valor { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
}