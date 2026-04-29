using ReembolsoExpress.Api.Models.Entities;

namespace ReembolsoExpress.Api.Repositories.Interfaces;

public interface IDespesaRepository
{
    Task<int> AdicionarAsync(Despesa despesa);
    Task<Despesa?> ObterPorIdAsync(int id);
}