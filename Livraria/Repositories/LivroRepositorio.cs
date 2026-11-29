using Livraria.Models;
using MySql.Data.MySqlClient;

namespace Livraria.Repositories
{
    public class LivroRepositorio : ILivroRepositorio
    {
        private readonly string _connectionString;

        public LivroRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Connection") ?? string.Empty;
        }

        public async Task<bool> ExisteIsbn(string isbn)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            var query = "SELECT COUNT(*) FROM livro WHERE isbn = @Isbn";

            using var comando = new MySqlCommand(query, conexao);

            comando.Parameters.AddWithValue("@Isbn", isbn);

            var resultado = await comando.ExecuteScalarAsync();

            return Convert.ToInt32(resultado) > 0;
        }

        public async Task<bool> Cadastrar(LivroModel livro)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            var query = "INSERT INTO livro (isbn, nome, descricao, valor) VALUES (@Isbn, @Nome, @Descricao, @Valor)";

            using var comando = new MySqlCommand(query, conexao);

            comando.Parameters.AddWithValue("@Isbn", livro.Isbn);
            comando.Parameters.AddWithValue("@Nome", livro.Nome);
            comando.Parameters.AddWithValue("@Descricao", (object?)livro.Descricao ?? DBNull.Value);
            comando.Parameters.AddWithValue("@Valor", livro.Valor);

            var linhasAfetadas = await comando.ExecuteNonQueryAsync();

            return linhasAfetadas > 0;
        }
    }
}
