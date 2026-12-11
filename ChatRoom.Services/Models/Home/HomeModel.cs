using ChatRoom.Services.Models.ChatRoom;

namespace ChatRoom.Services.Models.Home
{
    public class HomeModel
    {
        public IEnumerable<ChatRoomModel> ChatRooms { get; set; } = new List<ChatRoomModel>();
    }
}