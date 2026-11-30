namespace GymApi.Models.DTOs
{
    public class UpdateLessonDto
    {
        public string Title { get; set; } = string.Empty;
        public string TrainerName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int MaxCapacity { get; set; }
    }
}
