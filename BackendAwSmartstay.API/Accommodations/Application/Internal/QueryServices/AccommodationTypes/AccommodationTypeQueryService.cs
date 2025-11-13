using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AccommodationTypes;

public class AccommodationTypeQueryService(IAccommodationTypeRepository typeRepository)
    : IAccommodationTypeQueryService
{
    public async Task<IEnumerable<AccommodationType>> Handle(ListAccommodationTypesQuery query)
    {
        if (query.IncludeSubTypes)
            return await typeRepository.ListAsync();
        // In absence of include toggle, fallback to same list.
        return await typeRepository.ListAsync();
    }

    public async Task<AccommodationType?> Handle(GetAccommodationTypeByIdQuery query)
    {
        return await typeRepository.FindByIdAsync(query.Id);
    }

    public async Task<AccommodationType?> Handle(GetAccommodationTypeByCodeQuery query)
    {
        return await typeRepository.FindByCodeAsync(query.Code);
    }
}
