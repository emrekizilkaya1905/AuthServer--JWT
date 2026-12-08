using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MiniApp2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        public IActionResult GetInvoice()
        {
            var userName = HttpContext.User.Identity?.Name;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            //veritabaninda username ve userId ile alanlari uzerinden gerekli datalari cek
            return Ok($"Hello {userName}, your user ID is {userId}. Here is your invoice data.");
        }
    }
}
