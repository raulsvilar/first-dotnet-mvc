using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Caixa.Web.Data
{
    public class Turma
    {
        [DisplayName("Identificação da Turma")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [MinLength(3, ErrorMessage = "O campo {0} deve ter no máximo {1} caracteres.")]
        [MaxLength(15, ErrorMessage = "O campo {0} deve ter no máximo {1} caracteres.")]
        public string Nome {  get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório.")]
        [MinLength(3, ErrorMessage = "O campo {0} deve ter no máximo {1} caracteres.")]
        public string Professor {  get; set; }

        [Required]
        public Guid? EscolaId { get; set; }
        public Escola Escola { get; set; }
    }
}
