using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AccommodationSubTypes;

public class AccommodationSubTypeQueryService(IAccommodationSubTypeRepository subTypeRepository)
    : IAccommodationSubTypeQueryService
{
    public async Task<IEnumerable<AccommodationSubType>> Handle(ListAccommodationSubTypesQuery query)
    {
        return query.AccommodationTypeId.HasValue
            ? await subTypeRepository.ListByTypeIdAsync(query.AccommodationTypeId.Value)
            : await subTypeRepository.ListAsync();
    }

    public async Task<AccommodationSubType?> Handle(GetAccommodationSubTypeByIdQuery query)
    {
        return await subTypeRepository.FindByIdAsync(query.Id);
    }
}
