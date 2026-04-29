using System.ComponentModel.DataAnnotations;
using ReembolsoExpress.Api.Models.Enums;

namespace ReembolsoExpress.Api.Models.DTOs;

public class DespesaRequestDto
{
    [Required(ErrorMessage = "Nome do funcionário é obrigatório")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nome deve ter entre 2 e 100 caracteres")]
    public string NomeFuncionario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tipo de despesa é obrigatório")]
    public TipoDespesa Tipo { get; set; }

    [Required(ErrorMessage = "Valor é obrigatório")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que zero")]
    public decimal Valor { get; set; }
}