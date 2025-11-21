using Shop.Core.DTO;
using Shop.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApi.Services.Interfaces
{
    public interface IPlanRegistrationService
    {
        Task<PlanRegistration> CreateAsync(PlanRegistrationDto dto, CancellationToken cancellationToken = default);
        Task<IEnumerable<PlanRegistration>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
