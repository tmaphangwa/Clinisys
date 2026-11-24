namespace Clinisys.RequestDTo
{
    public class Signup
    {
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required string phone { get; set; }
        public required string ClinicName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
