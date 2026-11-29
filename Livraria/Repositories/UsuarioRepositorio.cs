
using Livraria.Models;
using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;

namespace Livraria.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;

        private readonly PasswordHasher<UsuarioModel> _passwordHasher;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Connection") ?? string.Empty;

            _passwordHasher = new PasswordHasher<UsuarioModel>();
        }

        public async Task<bool> Cadastrar(UsuarioModel usuario, string senhaPura)
        {
            try
            {
                usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senhaPura);

                using var conexao = new MySqlConnection(_connectionString);

                await conexao.OpenAsync();

                var query = "INSERT INTO login (nome, email, senhahash) VALUES (@Nome, @Email, @SenhaHash)";

                using var comando = new MySqlCommand(query, conexao);

                comando.Parameters.AddWithValue("@Nome", usuario.Nome);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);

                var linhasAfetadas = await comando.ExecuteNonQueryAsync();

                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro detalhado no MySQL: {ex.Message}", ex);
            }
        }

        public async Task<UsuarioModel?> BuscarEmail(string email)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            var query = "SELECT id, nome, email, senhahash FROM login WHERE email = @Email";

            using var comando = new MySqlCommand(query, conexao);

            comando.Parameters.AddWithValue("@Email", email);

            using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new UsuarioModel
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nome = Convert.ToString(reader["nome"]) ?? string.Empty,
                    Email = Convert.ToString(reader["email"]) ?? string.Empty,
                    SenhaHash = Convert.ToString(reader["senhahash"]) ?? string.Empty
                };
            }

            return null;
        }
    }
}
