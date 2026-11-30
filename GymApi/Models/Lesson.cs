using System.Text.Json.Serialization;

namespace GymApi.Models
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TrainerName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public int MaxCapacity { get; set; }
        public DateTime CreatedAt { get; set; }

        
        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}
