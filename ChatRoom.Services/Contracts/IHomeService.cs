using ChatRoom.Services.Models.Home;

namespace ChatRoom.Services.Contracts
{
    public interface IHomeService
    {
        Task<HomeModel> GetHomePageAsync(string? currentUserId, string? currentUserName);
    }
}