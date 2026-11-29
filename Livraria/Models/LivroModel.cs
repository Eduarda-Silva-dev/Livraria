
using System.ComponentModel.DataAnnotations;

namespace Livraria.Models
{
    public class LivroModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o ISBN do livro.")]
        [StringLength(20)]
        public string Isbn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o nome do livro.")]
        [StringLength(200)]
        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        [Range(typeof(decimal), "0,01", "99999999,99",
            ErrorMessage = "Informe um valor maior que zero.")]
        public decimal Valor { get; set; }
    }
}
