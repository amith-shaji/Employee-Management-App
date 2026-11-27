using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Department: Entity
    {
        [Required]
        [StringLength(50)]
        public string DepartmentName { get; set; } = "";

        public override string DisplayDetails()
        {
            return $"Department: {DepartmentName}";
        }
    }
}
