using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Contracts
{
    public interface IChatService
    {
        Task<IEnumerable<ChatRoomModel>> GetAllChatRoomsAsync();
        Task<ChatRoomModel?> GetChatRoomByIdAsync(int id);
        Task CreateChatRoomAsync(string name, string ownerId);
        Task<bool> EditChatRoomAsync(int id, string newName, string currentUserId);
        Task<bool> DeleteChatRoomAsync(int id, string currentUserId);
        Task<bool> AddUserToChatRoomAsync(int roomId, string targetUserId, string currentUserId);
        Task<bool> RemoveUserFromChatRoomAsync(int roomId, string targetUserId, string currentUserId);
        Task<IEnumerable<ChatUserModel>> GetUsersForChatRoomAsync(int roomId, string currentUserId, bool isForAdding);
    }
}