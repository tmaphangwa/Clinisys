namespace Clinisys.Models
{
    public class Notification: BaseModel
    {
        public required string Title { get; set; }
        public required string Message { get; set; }
        public string? ImgUrl { get; set; }
    }
}
