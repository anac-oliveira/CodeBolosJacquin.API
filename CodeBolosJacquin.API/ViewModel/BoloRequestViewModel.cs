using System.ComponentModel.DataAnnotations;

namespace CodeBolosJacquin.API.ViewModel
{
    public class BoloRequestViewModel
    {
        [Required(ErrorMessage = "O nome do bolo é obrigatório.")]
        public required string Nome { get; set; }
        public string? Descricao { get; set; }//? para permitir que seja nulo, ou seja , opcional

        [Required(ErrorMessage = "O preço do bolo é obrigatório.")]
        public decimal Preco { get; set; }
        public decimal? Peso { get; set; }

        [Required(ErrorMessage = "Insira ao menos uma categoria.")]
        public List<string> Categoria { get; set; } = new();
        public List<string>? Imagens { get; set; } = new();
    }
}
