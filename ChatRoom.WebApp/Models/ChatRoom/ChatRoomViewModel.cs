using ChatRoom.WebApp.Models.Message;

namespace ChatRoom.WebApp.Models.ChatRoom
{
    public class ChatRoomViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string OwnerId { get; set; } = null!;
        public string CurrentUser { get; set; } = null!;
        public IEnumerable<string> Members { get; set; } = new List<string>();
        public IEnumerable<MessageViewModel> Messages { get; set; } = new List<MessageViewModel>();
    }
}