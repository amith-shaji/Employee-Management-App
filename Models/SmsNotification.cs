namespace EmployeeManagement.Models
{
    public class SmsNotification: INotification
    {
        public void Send(string message, string recipient)
        {
            Console.WriteLine("Sending SMS to " + recipient);
            Console.WriteLine(message);
        }
    }
}
