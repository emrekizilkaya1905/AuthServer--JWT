using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MiniApp1.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        public IActionResult GetStock()
        {
            var userName = HttpContext.User.Identity?.Name;
            var userId=User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            //veritabaninda username ve userId ile alanlari uzerinden gerekli datalari cek
            return Ok($"Hello {userName}, your user ID is {userId}. Here is your stock data.");
        }
    }
}
