using System.Text.Json.Serialization;

namespace Movie_Review_API.Models
{
    public class Rating
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int MovieId { get; set; }

        public int Score { get; set; }

        public DateTime CreatedAt { get; set; }


        [JsonIgnore]
        public User User { get; set; } = null!;


        [JsonIgnore]
        public Movie Movie { get; set; } = null!;
    }
}