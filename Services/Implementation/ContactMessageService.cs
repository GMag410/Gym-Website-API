using AutoMapper;
using Shop.Core.DTO;
using Shop.Core.Model;
using Shop.Infrastructure.Repository.Interfaces;
using ShopApi.Services.Interfaces;

namespace ShopApi.Services.Implementation
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly IContactMessageRepository _repo;
        private readonly IMapper _mapper;

        public ContactMessageService(IContactMessageRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // SAVE MESSAGE
        public async Task SaveMessageAsync(ContactMessageDto dto)
        {
            var message = _mapper.Map<ContactMessage>(dto);
            message.CreatedAt = DateTime.UtcNow;

            await _repo.AddMessageAsync(message);
        }

        // GET ALL MESSAGES
        public async Task<List<ContactMessage>> GetAllMessagesAsync()
        {
            return await _repo.GetAllMessagesAsync();
        }

        // DELETE MESSAGE
        public async Task<bool> DeleteMessageAsync(int id)
        {
            var existing = await _repo.GetMessageByIdAsync(id);
            if (existing == null)
                return false;

            await _repo.DeleteMessageAsync(existing);
            return true;
        }
    }
}
