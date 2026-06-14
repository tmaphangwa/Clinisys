namespace Clinisys.Models
{
    public class Occupation
    {
        public required string Id { get; set; }
        public required string Name { get; set; }

        public ICollection<Employee>? Employees { get; set; }= null;
    }
}
