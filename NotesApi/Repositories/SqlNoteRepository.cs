using Dapper;
using Microsoft.Data.SqlClient;
using NotesApi.Models;

namespace NotesApi.Repositories;

public class SqlNoteRepository : INoteRepository
{
    private readonly string _connectionString;

    public SqlNoteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Note>> GetAllAsync()
    {
        const string sql =
            """
            SELECT
                Id,
                Title,
                Body,
                Author,
                CreatedUtc
            FROM Notes;
            """;

        await using var connection = new SqlConnection(_connectionString);

        return await connection.QueryAsync<Note>(sql);
    }

    public async Task<Note?> FindAsync(int id)
    {
        const string sql =
            """
            SELECT
                Id,
                Title,
                Body,
                Author,
                CreatedUtc
            FROM Notes
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);

        return await connection.QuerySingleOrDefaultAsync<Note>(
            sql,
            new { Id = id });
    }
}
