using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<ChatUserModel>> GetAllUsersAsync();
        Task<ChatUserModel?> GetUserByIdAsync(string id);
    }
}