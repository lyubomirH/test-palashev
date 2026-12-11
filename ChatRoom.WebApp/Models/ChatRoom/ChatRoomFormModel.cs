using System.ComponentModel.DataAnnotations;

namespace ChatRoom.WebApp.Models.ChatRoom
{
    public class ChatRoomFormModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = null!;
    }
}