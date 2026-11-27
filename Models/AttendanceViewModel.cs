using EmployeeManagement.Enums;
namespace EmployeeManagement.Models
{
    public class AttendanceViewModel : Entity
    {
        public long EmployeeId { get; set; }

        public DateOnly AttendanceDate { get; set; }
        public string StatusName { get; set; } = "";

        public decimal? Hours { get; set; }
        public LeaveType? LeaveType { get; set; }
    }
}
