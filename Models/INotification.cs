namespace EmployeeManagement.Models
{
    public interface INotification
    {
        void Send(string message, string recipient);
    }
}
