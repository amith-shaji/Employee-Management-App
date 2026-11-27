namespace EmployeeManagement.Models
{
    public class EmployeeDetailsView
    {
        public EmployeeViewModel Employeedetails { get; set; }  = new();
        public List<AttendanceViewModel> Attendancedetails { get; set; } = [];
    }
}
