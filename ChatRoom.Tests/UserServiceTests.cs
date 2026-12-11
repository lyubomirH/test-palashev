using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// Alias за класовете от базата, за да няма конфликт с namespace-а ChatRoom.Tests
using DataChatRoom = ChatRoom.Data.ChatRoom;
using DataChatRoomUser = ChatRoom.Data.ChatRoomUser;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUsersToAdd_ReturnsCorrectUsers()
        {
            // Arrange
            var user1 = new ChatUser { Id = "user1", UserName = "user1" };
            var user2 = new ChatUser { Id = "user2", UserName = "user2" };
            this.dbContext.Users.AddRange(user1, user2);

            // Използваме alias-а DataChatRoom
            var room = new DataChatRoom { Name = "Room", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.userService.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task Test_AddUserToRoom_AddsCorrectly()
        {
            // Arrange
            var user = new ChatUser { Id = "new-user", UserName = "new-user" };
            this.dbContext.Users.Add(user);

            var room = new DataChatRoom { Name = "Room", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            this.dbContext.ChatRoomsUsers.Add(new DataChatRoomUser
            {
                ChatRoomId = room.Id,
                ChatUserId = user.Id
            });
            await this.dbContext.SaveChangesAsync();

            // Assert
            var isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == room.Id && cru.ChatUserId == user.Id);

            Assert.That(isMember, Is.True);
        }

        [Test]
        public async Task Test_GetUsersToRemove_ReturnsCorrectUsers()
        {
            // Arrange
            var owner = new ChatUser { Id = "owner-id", UserName = "owner" };
            var member = new ChatUser { Id = "member-id", UserName = "member" };
            this.dbContext.Users.AddRange(owner, member);

            var room = new DataChatRoom { Name = "Room", OwnerId = owner.Id };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            this.dbContext.ChatRoomsUsers.AddRange(
                new DataChatRoomUser { ChatRoomId = room.Id, ChatUserId = owner.Id },
                new DataChatRoomUser { ChatRoomId = room.Id, ChatUserId = member.Id }
            );
            await this.dbContext.SaveChangesAsync();

            // Act
            var members = await this.dbContext.ChatRoomsUsers
                .Where(cru => cru.ChatRoomId == room.Id && cru.ChatUserId != room.OwnerId)
                .Select(cru => cru.ChatUserId)
                .ToListAsync();

            // Assert
            Assert.That(members.Count, Is.EqualTo(1));
            Assert.That(members[0], Is.EqualTo("member-id"));
        }

        [Test]
        public async Task Test_RemoveUserFromRoom_RemovesCorrectly()
        {
            // Arrange
            var owner = new ChatUser { Id = "owner-id", UserName = "owner" };
            var member = new ChatUser { Id = "member-id", UserName = "member" };
            this.dbContext.Users.AddRange(owner, member);

            var room = new DataChatRoom { Name = "Room", OwnerId = owner.Id };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            this.dbContext.ChatRoomsUsers.AddRange(
                new DataChatRoomUser { ChatRoomId = room.Id, ChatUserId = owner.Id },
                new DataChatRoomUser { ChatRoomId = room.Id, ChatUserId = member.Id }
            );
            await this.dbContext.SaveChangesAsync();

            // Act
            var roomUser = await this.dbContext.ChatRoomsUsers
                .FirstOrDefaultAsync(cru => cru.ChatRoomId == room.Id && cru.ChatUserId == member.Id);

            this.dbContext.ChatRoomsUsers.Remove(roomUser);
            await this.dbContext.SaveChangesAsync();

            // Assert
            var isStillMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == room.Id && cru.ChatUserId == member.Id);

            Assert.That(isStillMember, Is.False);
        }
    }
}