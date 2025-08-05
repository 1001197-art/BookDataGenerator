using BookDataGenerator.Models;
using BookDataGenerator.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookDataGenerator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookGeneratorService _bookGenerator;
        private readonly SeedService _seedService;

        public BooksController(BookGeneratorService bookGenerator, SeedService seedService)
        {
            _bookGenerator = bookGenerator;
            _seedService = seedService;
        }

        [HttpGet]
        public IActionResult GetBooks([FromQuery] GeneratorRequest request)
        {
            try
            {
                ValidateRequest(request);
                var books = _bookGenerator.GenerateBooks(request);
                return Ok(ApiResponse<List<Book>>.Ok(books));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<Book>>.Fail(ex.Message));
            }
        }

        [HttpGet("random-seed")]
        public IActionResult GetRandomSeed()
        {
            var seed = _seedService.GenerateRandomSeed();
            return Ok(ApiResponse<int>.Ok(seed));
        }

        private void ValidateRequest(GeneratorRequest request)
        {
            if (request.AvgLikes < 0 || request.AvgLikes > 10)
                throw new ArgumentException("Likes must be between 0 and 10");
            
            if (request.AvgReviews < 0)
                throw new ArgumentException("Reviews cannot be negative");
            
            if (request.Page < 1)
                throw new ArgumentException("Page must be greater than 0");
        }
    }
}
