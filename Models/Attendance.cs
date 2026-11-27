using EmployeeManagement.Enums;
using System.ComponentModel.DataAnnotations;
namespace EmployeeManagement.Models
{
    public class Attendance: Entity
    {
        public long EmployeeId { get; set; }

        [Required(ErrorMessage = "Select a date")]
        [CustomValidation(typeof(Attendance), nameof(ValidateAttendanceDate))]
        public DateOnly? AttendanceDate { get; set; }

        [Required(ErrorMessage = "Select status")]
        [Range(1, long.MaxValue, ErrorMessage = "Invalid Status Id")]
        public long? StatusId { get; set; }

        [Range(typeof(decimal), "0.01", "24.00",
            ErrorMessage = "Hours must be greater than zero and cannot exceed 24.")]
        public decimal? Hours { get; set; }
        public LeaveType? LeaveType { get; set; }

        public static ValidationResult? ValidateAttendanceDate(DateOnly? date)
        {
            if (!date.HasValue)
                return ValidationResult.Success;
            return date.HasValue && date.Value <= DateOnly.FromDateTime(DateTime.Today) ? ValidationResult.Success : new ValidationResult("Attendance date cannot be in the future");
        }
    }
}
