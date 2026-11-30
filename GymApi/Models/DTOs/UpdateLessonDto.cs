namespace GymApi.Models.DTOs
{
    public class UpdateLessonDto
    {
        public string Name { get; set; } = string.Empty;
        public string Trainer { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int Level { get; set; }
    }
}
