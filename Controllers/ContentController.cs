using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace api_footballer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        private readonly ILogger<ContentController> _logger;

        public ContentController(ILogger<ContentController> logger)
        {
            _logger = logger;
        }

        [HttpGet("homepage")]
        public async Task<IActionResult> GetHomepageContent()
        {
            try
            {
                var filePath = Path.Combine("Data", "homepage-content.json");
                
                if (!System.IO.File.Exists(filePath))
                {
                    _logger.LogWarning("Homepage content file not found: {FilePath}", filePath);
                    return NotFound("Homepage content not found");
                }

                var jsonContent = await System.IO.File.ReadAllTextAsync(filePath);
                var content = JsonSerializer.Deserialize<object>(jsonContent);
                
                return Ok(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving homepage content");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("carousel")]
        public async Task<IActionResult> GetCarouselImages()
        {
            try
            {
                var filePath = Path.Combine("Data", "homepage-content.json");
                
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("Carousel content not found");
                }

                var jsonContent = await System.IO.File.ReadAllTextAsync(filePath);
                using var document = JsonDocument.Parse(jsonContent);
                
                if (document.RootElement.TryGetProperty("carousel", out var carouselElement))
                {
                    return Ok(carouselElement);
                }
                
                return NotFound("Carousel data not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving carousel content");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}