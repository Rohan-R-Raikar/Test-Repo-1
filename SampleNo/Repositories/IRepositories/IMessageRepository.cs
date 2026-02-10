using SampleNo.Entity;

namespace SampleNo.Repositories.IRepositories
{
    public interface IMessageRepository
    {
        Task AddAsync(Message message);
        Task<List<Message>> GetConversationAsync(string user1Id, string user2Id);
        Task MarkAsReadAsync(string senderId, string receiverId);
    }
}
