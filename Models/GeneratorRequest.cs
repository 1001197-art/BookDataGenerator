namespace BookDataGenerator.Models
{
    public class GeneratorRequest
    {
        public string Region { get; set; } = "en-US";
        public int Seed { get; set; } = 42;
        public double AvgLikes { get; set; } = 0.0;
        public double AvgReviews { get; set; } = 0.0;
        public int Page { get; set; } = 1;
    }
}