
namespace MyChatApp.Models
{
    // Represents a single message in the chat
    public class ChatMessageModel
    {
        public string Role { get; set; } = string.Empty;// "User" or "Assistant"
        public string Content { get; set; } = string.Empty;
    }

    
    public class ChatViewModel
    {
        // The history of all messages
        public List<ChatMessageModel> Messages { get; set; } = new List<ChatMessageModel>();

        // The new message the user is typing
        public string CurrentMessage { get; set; } = string.Empty;
    }
}