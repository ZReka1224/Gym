using System.Text.Json.Serialization;

namespace GymApi.Models
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Trainer { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int Level { get; set; }
        public DateTime RegTime { get; set; }

        [JsonIgnore]
        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}
