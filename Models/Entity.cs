namespace EmployeeManagement.Models
{
    public abstract class Entity
    {
        public long Id { get; set; }

        public virtual string DisplayDetails()
        {
            return $"Id = {Id}";
        }
    }
}
