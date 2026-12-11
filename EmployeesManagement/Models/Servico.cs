using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Servico
        {

        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome do serviço é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "O valor por hora deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }
        
        public bool Activo { get; set; }
    }
}