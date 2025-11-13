using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Linq;
using Telegram_clone.Hubs;
using Telegram_clone.Models;

namespace Telegram_clone.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IHubContext<ChatHub> _hubContext;

        // тимчасовий список чатів у пам’яті
        private static List<ChatMessage> _chatMessages = new List<ChatMessage>();

        public ChatController(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // chat
        [HttpGet]
        public IActionResult GetAllMessages()
        {
            return Ok(_chatMessages);
        }

        // chat/{username}
        [HttpGet("{username}")]
        public IActionResult GetMessagesByUser(string username)
        {
            var messages = _chatMessages
                .Where(m => m.Sender == username || m.Receiver == username)
                .ToList();

            if (!messages.Any())
                return NotFound("No messages found for this user");

            return Ok(messages);
        }

        // chat/send
        [HttpPost("send")]
        public IActionResult SendMessage([FromBody] ChatMessage msg)
        {
            if (string.IsNullOrWhiteSpace(msg.Sender) ||
                string.IsNullOrWhiteSpace(msg.Receiver) ||
                string.IsNullOrWhiteSpace(msg.Text))
            {
                return BadRequest("Sender, receiver, and text are required");
            }

            msg.Id = _chatMessages.Count + 1;
            msg.Timestamp = DateTime.Now;
            _chatMessages.Add(msg);

            // відправити повідомлення через SignalR
            _hubContext.Clients.All.SendAsync("ReceiveMessage", msg.Sender, msg.Receiver, msg.Text);

            return Ok("Message sent via chat");
        }

        // chat/clear
        [HttpDelete("clear")]
        public IActionResult ClearChat()
        {
            _chatMessages.Clear();
            return Ok("Chat cleared");
        }
    }
}