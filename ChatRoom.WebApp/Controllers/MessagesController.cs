using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Models.Message;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int chatRoomId, MessageFormModel model)
        {
            var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (senderId == null) return Unauthorized();

            if (string.IsNullOrWhiteSpace(model.NewMessage))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction("Details", "ChatRoom", new { id = chatRoomId });
            }

            await _messageService.SendMessageAsync(chatRoomId, senderId, model.NewMessage);
            return RedirectToAction("Details", "ChatRoom", new { id = chatRoomId });
        }
    }
}