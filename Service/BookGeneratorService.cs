using BookDataGenerator.Models;
using System.Text.Json;

namespace BookDataGenerator.Services
{
    public class BookGeneratorService
    {
        private readonly Dictionary<string, RegionData> _regionData;
        private readonly DataLoaderService _dataLoader;

        public BookGeneratorService(DataLoaderService dataLoader)
        {
            _dataLoader = dataLoader;
            _regionData = LoadAllRegionData();
        }

        private Dictionary<string, RegionData> LoadAllRegionData()
        {
            var bookTitles = _dataLoader.LoadJsonData<Dictionary<string, string[]>>("BookTitles.json");
            var names = _dataLoader.LoadJsonData<Dictionary<string, Dictionary<string, string[]>>>("Names.json");
            var publishers = _dataLoader.LoadJsonData<Dictionary<string, string[]>>("Publishers.json");
            var reviewData = _dataLoader.LoadJsonData<Dictionary<string, string[]>>("ReviewData.json");

            var regions = new Dictionary<string, RegionData>();
            var supportedRegions = new[] { "en-US", "fr-FR", "de-DE", "es-ES", "ja-JP" };

            foreach (var region in supportedRegions)
            {
                regions[region] = new RegionData
                {
                    Titles = bookTitles.ContainsKey(region) ? bookTitles[region] : bookTitles["en-US"],
                    FirstNames = names["firstNames"].ContainsKey(region) ? names["firstNames"][region] : names["firstNames"]["en-US"],
                    LastNames = names["lastNames"].ContainsKey(region) ? names["lastNames"][region] : names["lastNames"]["en-US"],
                    Publishers = publishers.ContainsKey(region) ? publishers[region] : publishers["en-US"],
                    ReviewTexts = reviewData["reviewTexts"],
                    Companies = reviewData["companies"]
                };
            }

            return regions;
        }

        public List<Book> GenerateBooks(GeneratorRequest request, int count = 20)
        {
            var combinedSeed = request.Seed + request.Page;
            
            if (!_regionData.TryGetValue(request.Region, out var region))
                throw new ArgumentException($"Unsupported region: {request.Region}");

            var books = new List<Book>();
            for (int i = 0; i < count; i++)
            {
                var bookRandom = new SeededRandom(combinedSeed + i);
                books.Add(GenerateSingleBook(request, region, bookRandom, i));
            }
            return books;
        }

        private Book GenerateSingleBook(GeneratorRequest request, RegionData region, SeededRandom random, int index)
        {
            var book = new Book
            {
                Index = (request.Page - 1) * 20 + index + 1,
                ISBN = GenerateISBN(random),
                Title = random.Choice(region.Titles),
                Author = region.GetRandomAuthor(random),
                Publisher = random.Choice(region.Publishers),
                Likes = CalculateFractionalCount(request.AvgLikes, random),
                Region = request.Region,
                CoverImageUrl = GenerateCoverUrl(request.Region, random)
            };

            book.Reviews = GenerateReviews(request.AvgReviews, random, region);
            return book;
        }

        private string GenerateISBN(SeededRandom random)
        {
            return $"{random.NextInt(900, 999)}-{random.NextInt(1, 9)}-{random.NextInt(10, 99)}-{random.NextInt(100000, 999999)}-{random.NextInt(0, 9)}";
        }

        private int CalculateFractionalCount(double value, SeededRandom random)
        {
            int floor = (int)Math.Floor(value);
            return floor + (random.Next() < (value - floor) ? 1 : 0);
        }

        private List<Review> GenerateReviews(double avgReviews, SeededRandom random, RegionData region)
        {
            var reviews = new List<Review>();
            int reviewCount = CalculateFractionalCount(avgReviews, random);

            for (int i = 0; i < reviewCount; i++)
            {
                var reviewRandom = new SeededRandom(random.NextInt(1, 10000));
                reviews.Add(new Review
                {
                    Text = reviewRandom.Choice(region.ReviewTexts),
                    Author = region.GetRandomAuthor(reviewRandom),
                    Company = reviewRandom.Choice(region.Companies)
                });
            }
            return reviews;
        }

        private string GenerateCoverUrl(string region, SeededRandom random)
        {
            var colors = new[] { "red", "blue", "green", "yellow", "purple", "orange" };
            var color = random.Choice(colors);
            var width = random.NextInt(300, 500);
            var height = random.NextInt(400, 600);
            return $"https://via.placeholder.com/{width}x{height}/{color}/FFFFFF?text=Cover";
        }
    }
}