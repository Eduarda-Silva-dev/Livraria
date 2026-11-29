using Livraria.Models;

namespace Livraria.Repositories
{
    public interface ILivroRepositorio
    {
        Task<bool> Cadastrar(LivroModel livro);

        Task<bool> ExisteIsbn(string isbn);
    }
}
