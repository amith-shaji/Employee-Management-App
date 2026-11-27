using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Qualification: Entity, IHasDepartment
    {
        [Required]
        [StringLength(50)]
        public string QualificationName { get; set; } = "";

        [Range(1, long.MaxValue, ErrorMessage = "Invalid Department Id")]
        public long? DepartmentId { get; set; }

        public override string DisplayDetails()
        {
            return $"Qualification: {QualificationName}";
        }
    }
}
