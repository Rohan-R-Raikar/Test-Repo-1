using SampleNo.Entity;

namespace SampleNo.Services.IServices
{
    public interface IMessageService
    {
        Task SendMessageAsync(Message message);
        Task<List<Message>> GetConversationAsync(string user1Id, string user2Id);
        Task MarkAsReadAsync(string senderId, string receiverId);
    }
}
