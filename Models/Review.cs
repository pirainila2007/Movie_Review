namespace Movie_Review_API.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; }
    }
}
