using AutoMapper;
using Shop.Core.DTO;
using Shop.Core.Model;
using Shop.Infrastructure.Repository.Interfaces;
using ShopApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApi.Services.Implementation
{
    public class DeliveryService : IDeliveryService
    {
        private readonly IDeliveryRepository _repo;
        private readonly IMapper _mapper;

        public DeliveryService(IDeliveryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<DeliveryOrderDto> CreateOrderAsync(CreateDeliveryOrderDto dto, CancellationToken ct = default)
        {
            // Map DTO -> Entity
            var order = _mapper.Map<DeliveryOrder>(dto);

            // Ensure each item price/qty sanity (optionally adjust)
            foreach (var it in order.Items)
            {
                if (it.Quantity < 1) it.Quantity = 1;
                if (it.Price < 0) it.Price = 0;
            }

            var saved = await _repo.AddAsync(order, ct);
            var result = _mapper.Map<DeliveryOrderDto>(saved);
            return result;
        }

        public async Task<DeliveryOrderDto?> GetOrderAsync(int id, CancellationToken ct = default)
        {
            var order = await _repo.GetByIdAsync(id, ct);
            return order == null ? null : _mapper.Map<DeliveryOrderDto>(order);
        }

        public async Task<IEnumerable<DeliveryOrderDto>> ListOrdersAsync(CancellationToken ct = default)
        {
            var orders = await _repo.ListAsync(ct);
            return _mapper.Map<IEnumerable<DeliveryOrderDto>>(orders);
        }
    }
}
