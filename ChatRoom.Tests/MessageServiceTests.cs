using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// Alias за класа от базата
using DataChatRoom = ChatRoom.Data.ChatRoom;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
        }

        [Test]
        public async Task Test_SaveComment_AddsCorrectly()
        {
            // Arrange
            var room = new DataChatRoom { Name = "Room", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.Add(room);
            await this.dbContext.SaveChangesAsync();

            // Act
            await this.messageService.SendMessageAsync(room.Id, "sender-id", "Hello, world!");

            // Assert
            var message = await this.dbContext.Messages.FirstOrDefaultAsync();
            Assert.That(message, Is.Not.Null);
            Assert.That(message.Content, Is.EqualTo("Hello, world!"));
            Assert.That(message.ChatRoomId, Is.EqualTo(room.Id));
            Assert.That(message.OwnerId, Is.EqualTo("sender-id"));
        }
    }
}