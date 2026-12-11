using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext dbContext;

        public UserService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<IEnumerable<ChatUserModel>> GetAllUsersAsync()
        {
            return await this.dbContext.Users
                .Select(u => new ChatUserModel
                {
                    Id = u.Id,
                    UserName = u.UserName!
                })
                .ToListAsync();
        }

        public async Task<ChatUserModel?> GetUserByIdAsync(string id)
        {
            return await this.dbContext.Users
                .Where(u => u.Id == id)
                .Select(u => new ChatUserModel
                {
                    Id = u.Id,
                    UserName = u.UserName!
                })
                .FirstOrDefaultAsync();
        }
    }
}