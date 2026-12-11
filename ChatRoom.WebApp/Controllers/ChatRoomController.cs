using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.WebApp.Models.ChatRoom;
using ChatRoom.WebApp.Models.Message;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChatRoom.WebApp.Controllers
{
    [Authorize]
    public class ChatRoomController : Controller
    {
        private readonly IChatService _chatService;
        private readonly IMessageService _messageService;

        public ChatRoomController(IChatService chatService, IMessageService messageService)
        {
            _chatService = chatService;
            _messageService = messageService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Взимаме данните от сервиза
            var roomDto = await _chatService.GetChatRoomByIdAsync(id);
            if (roomDto == null) return NotFound();

            // Взимаме съобщенията
            var messagesDto = await _messageService.GetMessagesByRoomAsync(id);

            // Мапинг към ViewModel-а, който се очаква от Details.cshtml
            var viewModel = new ChatRoomViewModel
            {
                Id = roomDto.Id,
                Name = roomDto.Name,
                OwnerId = roomDto.Owner, // В DTO-то Owner е string (username), а тук може да трябва Id. Ако е нужно, коригирай.
                CurrentUser = User.Identity?.Name ?? string.Empty,
                // Members = ... (ако имаш метод за взимане на членовете)
                Messages = messagesDto.Select(m => new MessageViewModel
                {
                    Content = m.Content,
                    Owner = m.Owner
                }).ToList()
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new ChatRoomFormModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChatRoomFormModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _chatService.CreateChatRoomAsync(model.Name, currentUserId!);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roomDto = await _chatService.GetChatRoomByIdAsync(id);

            // Проверка дали потребителят е собственик
            if (roomDto == null || roomDto.Owner != User.Identity?.Name)
            {
                return Forbid();
            }

            var model = new ChatRoomFormModel
            {
                Id = roomDto.Id,
                Name = roomDto.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ChatRoomFormModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var success = await _chatService.EditChatRoomAsync(model.Id, model.Name, currentUserId!);

            if (!success) return Forbid();

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var roomDto = await _chatService.GetChatRoomByIdAsync(id);
            if (roomDto == null || roomDto.Owner != User.Identity?.Name)
            {
                return Forbid();
            }

            var model = new ChatRoomModel
            {
                Id = roomDto.Id,
                Name = roomDto.Name,
                Owner = roomDto.Owner
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(ChatRoomModel model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var success = await _chatService.DeleteChatRoomAsync(model.Id, currentUserId!);

            if (!success) return Forbid();

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> AddUser(int chatRoomId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var usersToAdd = await _chatService.GetUsersForChatRoomAsync(chatRoomId, currentUserId!, isForAdding: true);
            var roomDto = await _chatService.GetChatRoomByIdAsync(chatRoomId);

            if (roomDto == null) return NotFound();

            var model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = roomDto.Name,
                Users = usersToAdd.Select(u => new ChatUser { Id = u.Id, UserName = u.UserName }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(UserFormModel model, string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var success = await _chatService.AddUserToChatRoomAsync(model.Id, userId, currentUserId!);

            if (!success) return Forbid();

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        public async Task<IActionResult> RemoveUser(int chatRoomId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var usersToRemove = await _chatService.GetUsersForChatRoomAsync(chatRoomId, currentUserId!, isForAdding: false);
            var roomDto = await _chatService.GetChatRoomByIdAsync(chatRoomId);

            if (roomDto == null) return NotFound();

            var model = new UserFormModel
            {
                Id = chatRoomId,
                RoomName = roomDto.Name,
                Users = usersToRemove.Select(u => new ChatUser { Id = u.Id, UserName = u.UserName }).ToList()
            };

            return View("AddUser", model); // Използваме същия изглед за премахване
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveUser(UserFormModel model, string userId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var success = await _chatService.RemoveUserFromChatRoomAsync(model.Id, userId, currentUserId!);

            if (!success) return Forbid();

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
    }
}