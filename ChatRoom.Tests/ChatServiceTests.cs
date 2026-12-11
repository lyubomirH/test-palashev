using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// Alias за класовете от базата, за да няма конфликт с namespace-а ChatRoom.Tests
using DataChatRoom = ChatRoom.Data.ChatRoom;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IChatService chatService;

        [SetUp]
        public void SetUp()
        {
            this.chatService = new ChatService(this.dbContext);
        }

        [Test]
        public async Task Test_GetChatDetails_ReturnsCorrectInfo()
        {
            // Arrange
            // Използваме alias-а DataChatRoom
            var room = new DataChatRoom
            {
                Name = "Test Room",
                OwnerId = "owner-id"
            };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.chatService.GetChatRoomByIdAsync(room.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Test Room"));
        }

        [Test]
        public async Task Test_SaveChatRoom_AddsCorrectly()
        {
            // Arrange
            var ownerId = "owner-id";
            var roomName = "New Room";

            // Act
            await this.chatService.CreateChatRoomAsync(roomName, ownerId);

            // Assert
            var room = await this.dbContext.ChatRooms.FirstOrDefaultAsync(r => r.Name == roomName);
            Assert.That(room, Is.Not.Null);
            Assert.That(room.OwnerId, Is.EqualTo(ownerId));
        }

        [Test]
        public async Task Test_DeleteChatRoom_RemovesCorrectly()
        {
            // Arrange
            var room = new DataChatRoom { Name = "ToDelete", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.chatService.DeleteChatRoomAsync(room.Id, "owner-id");

            // Assert
            Assert.That(result, Is.True);
            var deletedRoom = await this.dbContext.ChatRooms.FindAsync(room.Id);
            Assert.That(deletedRoom, Is.Null);
        }

        [Test]
        public async Task Test_EditChatRoom_ChangesCorrectly()
        {
            // Arrange
            var room = new DataChatRoom { Name = "Old Name", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.chatService.EditChatRoomAsync(room.Id, "New Name", "owner-id");

            // Assert
            Assert.That(result, Is.True);
            var updatedRoom = await this.dbContext.ChatRooms.FindAsync(room.Id);
            Assert.That(updatedRoom.Name, Is.EqualTo("New Name"));
        }

        [Test]
        public async Task Test_AddUserToChatRoom_AddsCorrectly_WhenUserIsOwner()
        {
            // Arrange
            var room = new DataChatRoom { Name = "Room", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.chatService.AddUserToChatRoomAsync(room.Id, "new-user-id", "owner-id");

            // Assert
            Assert.That(result, Is.True);
            var isMember = await this.dbContext.ChatRoomsUsers
                .AnyAsync(cru => cru.ChatRoomId == room.Id && cru.ChatUserId == "new-user-id");
            Assert.That(isMember, Is.True);
        }

        [Test]
        public async Task Test_AddUserToChatRoom_ReturnsFalse_WhenUserIsNotOwner()
        {
            // Arrange
            var room = new DataChatRoom { Name = "Room", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.chatService.AddUserToChatRoomAsync(room.Id, "new-user-id", "hacker-id");

            // Assert
            Assert.That(result, Is.False);
        }
    }
}