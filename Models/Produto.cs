using System.ComponentModel.DataAnnotations;

namespace ControleMercadinho.Models
{
    public class Produto
    {
        public int Id { get; set; }

        [StringLength(100, MinimumLength = 1, ErrorMessage = "O Nome deve ter entre 1 e 100 letras.")]
        [Required(ErrorMessage = "O Campo é obrigatório.")]
        public string Nome { get; set; }
        [Display(Name = "Preço (R$)")]
        [Required(ErrorMessage = "O Campo é obrigatório.")]
        public decimal Preco { get; set; }
        [Required(ErrorMessage = "O Campo é obrigatório.")]
        public int Estoque { get; set; }
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        [Display(Name = "Fornecedor")]
        public int FornecedorId { get; set; }
        public Fornecedor? Fornecedor { get; set; }


    }
}
