using System.ComponentModel.DataAnnotations;

namespace Fujiyama.Models
{
    public class Fornecedor
    {
        [Key]
        public string? CNPJ { get; set; }
        [Required]
        public string? Nome { get; set; }
        public string? Endereco { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
    }
}
