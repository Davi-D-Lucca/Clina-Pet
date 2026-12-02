using System.ComponentModel.DataAnnotations;

namespace DTO.Donos
{
    public class DonoRequestDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefone { get; set; }
    }
}
