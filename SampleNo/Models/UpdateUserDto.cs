namespace SampleNo.Models
{
    public class UpdateUserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
