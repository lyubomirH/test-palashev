using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext dbContext;

        public MessageService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<IEnumerable<MessageModel>> GetMessagesByRoomAsync(int roomId)
        {
            return await this.dbContext.Messages
                .Include(m => m.Owner)
                .Where(m => m.ChatRoomId == roomId)
                .OrderBy(m => m.Id)
                .Select(m => new MessageModel
                {
                    Content = m.Content,
                    Owner = m.Owner.UserName!
                })
                .ToListAsync();
        }

        public async Task SendMessageAsync(int roomId, string senderId, string content)
        {
            var message = new Message
            {
                ChatRoomId = roomId,
                OwnerId = senderId,
                Content = content
            };

            this.dbContext.Messages.Add(message);
            await this.dbContext.SaveChangesAsync();
        }
    }
}