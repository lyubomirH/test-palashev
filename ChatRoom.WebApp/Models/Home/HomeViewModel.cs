using ChatRoom.WebApp.Models.ChatRoom;

namespace ChatRoom.WebApp.Models.Home
{
    public class HomeViewModel
    {
        public IEnumerable<ChatRoomModel> ChatRooms { get; set; } = new List<ChatRoomModel>();
    }
}