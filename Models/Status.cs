using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Status: Entity
    {
        [Required(ErrorMessage = "Please select a status")]
        [StringLength(10)]
        [Range(1, long.MaxValue, ErrorMessage = "Please select a valid status")]
        public string StatusName { get; set; } = "";
    }
}
