using System.Text.Json.Serialization;

namespace Movie_Review_API.Models
{
    public class Review
    {
        public int Id { get; set; }

        public string Content { get; set; } = string.Empty;


        public int MovieId { get; set; }

        [JsonIgnore]
        public Movie Movie { get; set; } = null!;


        public int UserId { get; set; }

        [JsonIgnore]
        public User User { get; set; } = null!;
    }
}