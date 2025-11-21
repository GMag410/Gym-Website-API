using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Core.DTO;
using ShopApi.Services.Interfaces;
using Shop.Core.Model;

namespace ShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactMessageService _service;

        public ContactController(IContactMessageService service)
        {
            _service = service;
        }

        // --------------------- POST /api/Contact ---------------------
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ContactMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _service.SaveMessageAsync(dto);

            return Ok(new { message = "Message saved successfully" });
        }

        // -------------------- GET /api/Contact -----------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactMessage>>> GetMessages()
        {
            var messages = await _service.GetAllMessagesAsync();
            return Ok(messages); // <--- returns array correctly
        }

        // -------------------- DELETE /api/Contact/{id} ---------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var deleted = await _service.DeleteMessageAsync(id);

            if (!deleted)
                return NotFound(new { error = "Message not found" });

            return Ok(new { message = "Deleted successfully" });
        }
    }
}
