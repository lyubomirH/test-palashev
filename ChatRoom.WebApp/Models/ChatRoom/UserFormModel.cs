using ChatRoom.Data;

namespace ChatRoom.WebApp.Models.ChatRoom
{
    public class UserFormModel
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = null!;
        public IEnumerable<ChatUser> Users { get; set; } = new List<ChatUser>();
    }
}