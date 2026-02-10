using SampleNo.Entity;
using SampleNo.Repositories.IRepositories;
using SampleNo.Services.IServices;

namespace SampleNo.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;

        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public async Task SendMessageAsync(Message message)
        {
            await _messageRepository.AddAsync(message);
        }

        public async Task<List<Message>> GetConversationAsync(string user1Id, string user2Id)
        {
            return await _messageRepository.GetConversationAsync(user1Id, user2Id);
        }

        public async Task MarkAsReadAsync(string senderId, string receiverId)
        {
            await _messageRepository.MarkAsReadAsync(senderId, receiverId);
        }
    }
}
