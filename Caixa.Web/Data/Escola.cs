using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Caixa.Web.Data
{
    public class Escola
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        // Navegação para Turmas
        public ICollection<Turma> Turmas { get; set; }
    }
}
