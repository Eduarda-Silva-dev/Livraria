using Livraria.Models;
using Livraria.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Livraria.Controllers
{
    [Authorize]
    public class LivroController : Controller
    {
        private readonly ILivroRepositorio _livroRepositorio;

        public LivroController(ILivroRepositorio livroRepositorio)
        {
            _livroRepositorio = livroRepositorio;
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(LivroModel livro)
        {
            if (!ModelState.IsValid)
            {
                return View(livro);
            }

            livro.Isbn = livro.Isbn.Trim();
            livro.Nome = livro.Nome.Trim();

            var livroExistente = await _livroRepositorio.ExisteIsbn(livro.Isbn);

            if (livroExistente)
            {
                ModelState.AddModelError(
                    "Isbn",
                    "Já existe um livro cadastrado com este ISBN."
                );

                return View(livro);
            }

            var sucesso = await _livroRepositorio.Cadastrar(livro);

            if (sucesso)
            {
                TempData["Sucesso"] = "Livro cadastrado com sucesso!";

                return RedirectToAction(nameof(Cadastrar));
            }

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível cadastrar o livro."
            );

            return View(livro);
        }
    }
}