
namespace EmployeeManagement.Models
{
    public class EmployeeViewModel
    {
        public long? Id { get; set; }
        public string? EmployeeName { get; set; } = "";
        public string? DepartmentName { get; set; } = "";
        public string? Position { get; set; } = "";

        public DateOnly? JoiningDate { get; set; }
        public decimal? Salary { get; set; }
        public string? QualificationName { get; set; } = "";
        public string? Mobile { get; set; } = "";
        public string? Email { get; set; } = "";
    }
}
