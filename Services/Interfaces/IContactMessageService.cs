using Shop.Core.DTO;
using Shop.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApi.Services.Interfaces
{
    public interface IContactMessageService
    {
        Task SaveMessageAsync(ContactMessageDto dto);
        Task<List<ContactMessage>> GetAllMessagesAsync();
        Task<bool> DeleteMessageAsync(int id);
    }
}
