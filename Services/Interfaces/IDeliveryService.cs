using Shop.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApi.Services.Interfaces
{

    public interface IDeliveryService
    {
        Task<DeliveryOrderDto> CreateOrderAsync(CreateDeliveryOrderDto dto, CancellationToken ct = default);
        Task<DeliveryOrderDto?> GetOrderAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<DeliveryOrderDto>> ListOrdersAsync(CancellationToken ct = default);
    }
}
