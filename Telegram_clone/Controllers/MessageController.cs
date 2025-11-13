using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Telegram_clone.Models;

namespace Telegram_clone.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MessageController : ControllerBase
    {
        // тимчасове сховище повідомлень
        private static List<Message> _messages = new List<Message>();

        // message
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_messages);
        }

        // message/{username}
        [HttpGet("{username}")]
        public IActionResult GetByUser(string username)
        {
            var userMessages = _messages.Where(m => m.Sender == username).ToList();
            if (!userMessages.Any())
                return NotFound("No messages from this user");

            return Ok(userMessages);
        }

        // message/send
        [HttpPost("send")]
        public IActionResult Send([FromBody] Message message)
        {
            if (string.IsNullOrWhiteSpace(message.Sender) || string.IsNullOrWhiteSpace(message.Text))
                return BadRequest("Sender and text are required");

            message.Id = _messages.Count + 1;
            message.Timestamp = DateTime.Now;

            _messages.Add(message);

            return Ok("Message sent!");
        }

        // message/clear
        [HttpDelete("clear")]
        public IActionResult Clear()
        {
            _messages.Clear();
            return Ok("All messages cleared");
        }
    }
}