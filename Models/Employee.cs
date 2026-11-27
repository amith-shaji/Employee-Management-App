
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee: Entity, IHasDepartment
    {

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string EmployeeName { get; set; } = "";

        [Required(ErrorMessage = "Please select a department")]
        [Range(1, long.MaxValue, ErrorMessage = "Invalid Department Id")]
        public long? DepartmentId { get; set; }

        [Required(ErrorMessage = "Position is required")]
        [StringLength(50)]
        public string Position { get; set; } = "";

        [Required(ErrorMessage = "Select a date")]
        [CustomValidation(typeof(Employee), nameof(ValidateJoiningDate))]
        public DateOnly? JoiningDate { get; set; }

        public static ValidationResult? ValidateJoiningDate(DateOnly? date)
        {
            if (!date.HasValue)
                return ValidationResult.Success;

            return date.HasValue && date.Value <= DateOnly.FromDateTime(DateTime.Today)
                ? ValidationResult.Success
                : new ValidationResult("Joining date cannot be in the future.");
        }

        [Required(ErrorMessage = "Salary is required")]
        [Range(typeof(decimal), "0.01", "99999999.99",
        ErrorMessage = "Salary must be greater than zero.")]
        public decimal? Salary { get; set; }

        [Required(ErrorMessage = "Please select a qualification")]
        [Range(1, long.MaxValue, ErrorMessage = "Invalid Qualification Id")]
        public long? QualificationId { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(20)]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage ="Enter a valid 10-digit mobile number")]
        public string Mobile { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = "";

        //Method Overiding
        public override string DisplayDetails()
        {
            return $"Welcome, {EmployeeName}!";
        }

        // Method Overloading
        public string GetEmployee()
        {
            return $"Employee Name: {EmployeeName}, Position: {Position}";
        }

        public string GetEmployee(long employeeId)
        {
            return $"Employee ID: {employeeId}, Employee Name: {EmployeeName}";
        }

        public string GetEmployee(string email)
        {
            return $"Employee Name: {EmployeeName}, Email: {email}";
        }

    }
}
