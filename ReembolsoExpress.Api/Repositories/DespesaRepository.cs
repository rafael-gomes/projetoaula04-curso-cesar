using Dapper;
using ReembolsoExpress.Api.Data;
using ReembolsoExpress.Api.Models.Entities;
using ReembolsoExpress.Api.Repositories.Interfaces;

namespace ReembolsoExpress.Api.Repositories;

public class DespesaRepository : IDespesaRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public DespesaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> AdicionarAsync(Despesa despesa)
    {
        const string sql = """
            INSERT INTO Despesas (NomeFuncionario, Tipo, Valor, Status, DataCriacao)
            VALUES (@NomeFuncionario, @Tipo, @Valor, @Status, @DataCriacao);
            SELECT last_insert_rowid();
            """;

        using var conn = _connectionFactory.Criar();
        await conn.OpenAsync();
        return await conn.ExecuteScalarAsync<int>(sql, despesa);
    }

    public async Task<Despesa?> ObterPorIdAsync(int id)
    {
        const string sql = "SELECT * FROM Despesas WHERE Id = @Id";

        using var conn = _connectionFactory.Criar();
        await conn.OpenAsync();
        return await conn.QueryFirstOrDefaultAsync<Despesa>(sql, new { Id = id });
    }
}