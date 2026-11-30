using MySqlX.XDevAPI;
using System.Text.Json.Serialization;

namespace GymApi.Models
{
    public class Member
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        [JsonIgnore]
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
