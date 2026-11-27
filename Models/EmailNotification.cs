namespace EmployeeManagement.Models
{
    public class EmailNotification: INotification
    {
        public void Send(string message, string recipient)
        {
            Console.WriteLine("Sending email to " + recipient);
            Console.WriteLine(message);
        }
    }
}
