using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using NUnit.Framework;

// Alias за класа от базата, за да няма конфликт с namespace-а ChatRoom.Tests
using DataChatRoom = ChatRoom.Data.ChatRoom;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IHomeService homeService;

        [SetUp]
        public void SetUp()
        {
            this.homeService = new HomeService(this.dbContext);
        }

        [Test]
        public async Task Test_GetUserRooms_ReturnsCorrectChatRooms()
        {
            // Arrange
            // Използваме alias-а DataChatRoom
            var room1 = new DataChatRoom { Name = "Room1", OwnerId = "owner-id" };
            var room2 = new DataChatRoom { Name = "Room2", OwnerId = "owner-id" };
            this.dbContext.ChatRooms.AddRange(room1, room2);
            await this.dbContext.SaveChangesAsync();

            // Act
            var result = await this.homeService.GetHomePageAsync("owner-id", "owner");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ChatRooms.Count(), Is.EqualTo(2));
        }
    }
}