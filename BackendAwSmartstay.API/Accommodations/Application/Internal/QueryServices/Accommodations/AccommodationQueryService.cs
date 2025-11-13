using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.Accommodations;

public class AccommodationQueryService(IAccommodationRepository accommodationRepository)
    : IAccommodationQueryService
{
    public async Task<IEnumerable<Accommodation>> Handle(ListAccommodationsQuery query)
    {
        return query.HostId.HasValue
            ? await accommodationRepository.ListByHostIdAsync(query.HostId.Value)
            : await accommodationRepository.ListAsync();
    }

    public async Task<Accommodation?> Handle(GetAccommodationByIdQuery query)
    {
        return await accommodationRepository.FindByIdAsync(query.Id);
    }
}
