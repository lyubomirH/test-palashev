using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Home;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext dbContext;

        public HomeService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<HomeModel> GetHomePageAsync(string? currentUserId, string? currentUserName)
        {
            var rooms = await this.dbContext.ChatRooms
                .Include(r => r.Owner)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Owner = r.Owner.UserName!
                })
                .ToListAsync();

            return new HomeModel
            {
                ChatRooms = rooms
            };
        }
    }
}