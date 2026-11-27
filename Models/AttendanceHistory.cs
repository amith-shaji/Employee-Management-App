namespace EmployeeManagement.Models
{
    public class AttendanceHistory
    {
        public string Action { get; set; } = "";
        public long AttendanceId { get; set; }
        public DateTime ActionDate {  get; set; }
    }
}
