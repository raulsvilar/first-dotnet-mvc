using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Caixa.Web.Data
{
    public class Aluno
    {
        public Guid? Id { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required]
        [DisplayName("Turma")]
        public Guid? TurmaId { get; set; }
        public Turma? Turma { get; set; }
    }
}
