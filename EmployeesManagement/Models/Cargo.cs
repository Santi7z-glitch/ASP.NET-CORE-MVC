using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Cargo
        {

        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome do cargo é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        public bool Activo { get; set; }
    }
}