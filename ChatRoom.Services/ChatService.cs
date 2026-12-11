using ChatRoom.Data;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models.ChatRoom;
using ChatRoom.Services.Models.Message;
using Microsoft.EntityFrameworkCore;

// Този alias решава проблема с конфликта на имена!
using DataChatRoom = ChatRoom.Data.ChatRoom;
using DataChatRoomUser = ChatRoom.Data.ChatRoomUser;

namespace ChatRoom.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext dbContext;

        public ChatService(ApplicationDbContext context)
        {
            this.dbContext = context;
        }

        public async Task<IEnumerable<ChatRoomModel>> GetAllChatRoomsAsync()
        {
            return await this.dbContext.ChatRooms
                .Include(r => r.Owner)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Owner = r.Owner.UserName!
                })
                .ToListAsync();
        }

        public async Task<ChatRoomModel?> GetChatRoomByIdAsync(int id)
        {
            return await this.dbContext.ChatRooms
                .Include(r => r.Owner)
                .Where(r => r.Id == id)
                .Select(r => new ChatRoomModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Owner = r.Owner.UserName!
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateChatRoomAsync(string name, string ownerId)
        {
            // Използваме alias-а DataChatRoom, за да избегнем конфликта
            var room = new DataChatRoom
            {
                Name = name,
                OwnerId = ownerId
            };

            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Собственикът автоматично става член
            this.dbContext.ChatRoomsUsers.Add(new DataChatRoomUser
            {
                ChatRoomId = room.Id,
                ChatUserId = ownerId
            });
            await this.dbContext.SaveChangesAsync();
        }

        public async Task<bool> EditChatRoomAsync(int id, string newName, string currentUserId)
        {
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Id == id);
            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            room.Name = newName;
            await this.dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteChatRoomAsync(int id, string currentUserId)
        {
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Id == id);
            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            this.dbContext.ChatRooms.Remove(room);
            await this.dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddUserToChatRoomAsync(int roomId, string targetUserId, string currentUserId)
        {
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Id == roomId);
            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            var isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == roomId && cru.ChatUserId == targetUserId);
            if (isMember) return true;

            this.dbContext.ChatRoomsUsers.Add(new DataChatRoomUser
            {
                ChatRoomId = roomId,
                ChatUserId = targetUserId
            });
            await this.dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveUserFromChatRoomAsync(int roomId, string targetUserId, string currentUserId)
        {
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Id == roomId);
            if (room == null || room.OwnerId != currentUserId)
            {
                return false;
            }

            if (targetUserId == currentUserId) return false; // Не може сам да се премахне

            var roomUser = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(cru => cru.ChatRoomId == roomId && cru.ChatUserId == targetUserId);
            if (roomUser == null) return false;

            this.dbContext.ChatRoomsUsers.Remove(roomUser);
            await this.dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ChatUserModel>> GetUsersForChatRoomAsync(int roomId, string currentUserId, bool isForAdding)
        {
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Id == roomId);
            if (room == null || room.OwnerId != currentUserId)
            {
                return Enumerable.Empty<ChatUserModel>();
            }

            var memberIds = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == roomId)
                .Select(cru => cru.ChatUserId)
                .ToListAsync();

            var query = this.dbContext.Users.AsQueryable();

            if (isForAdding)
            {
                query = query.Where(u => !memberIds.Contains(u.Id));
            }
            else
            {
                query = query.Where(u => memberIds.Contains(u.Id) && u.Id != room.OwnerId);
            }

            return await query
                .Select(u => new ChatUserModel
                {
                    Id = u.Id,
                    UserName = u.UserName!
                })
                .ToListAsync();
        }
    }
}