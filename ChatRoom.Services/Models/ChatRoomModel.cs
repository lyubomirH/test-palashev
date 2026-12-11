namespace ChatRoom.Services.Models.ChatRoom
{
    public class ChatRoomModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Owner { get; set; } = null!;
    }
}