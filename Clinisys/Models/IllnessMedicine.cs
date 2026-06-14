namespace Clinisys.Models
{
    public class IllnessMedicine
    {
        public required string Id { get; set; }
        public string? IllnessId { get; set; }
        public string? MedicineId { get; set; }

        public Illness? Illness { get; set; }
        public Medicine? Medicine { get; set; }
    }
}
