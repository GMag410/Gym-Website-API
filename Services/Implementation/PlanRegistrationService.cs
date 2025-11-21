using Shop.Core.DTO;
using Shop.Core.Mappings;
using Shop.Core.Model;
using ShopApi.Services.Interfaces;
using Shop.Infrastructure.Repository.Interfaces;

namespace ShopApi.Services.Implementation
{
    public class PlanRegistrationService : IPlanRegistrationService
    {
        private readonly IPlanRegistrationRepository _repo;

        public PlanRegistrationService(IPlanRegistrationRepository repo) => _repo = repo;

        public async Task<PlanRegistration> CreateAsync(PlanRegistrationDto dto, CancellationToken cancellationToken = default)
        {
            var entity = dto.ToEntity(); // Mapping DTO → Entity
            await _repo.AddAsync(entity, cancellationToken); // Save to DB
            return entity; // Return saved entity
        }

        public async Task<IEnumerable<PlanRegistration>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repo.GetAllAsync(cancellationToken);
            // Fetch from DB
        }

    }
}
