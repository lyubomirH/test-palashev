using ChatRoom.Services.Models.Message;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<IEnumerable<MessageModel>> GetMessagesByRoomAsync(int roomId);
        Task SendMessageAsync(int roomId, string senderId, string content);
    }
}