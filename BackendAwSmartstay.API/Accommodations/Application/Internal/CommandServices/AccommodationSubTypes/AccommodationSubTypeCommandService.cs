using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AccommodationSubTypes;

public class AccommodationSubTypeCommandService(
    IAccommodationSubTypeRepository subTypeRepository,
    IAccommodationTypeRepository typeRepository,
    IUnitOfWork unitOfWork) : IAccommodationSubTypeCommandService
{
    public async Task<AccommodationSubType> Handle(CreateAccommodationSubTypeCommand command)
    {
        var type = await typeRepository.FindByIdAsync(command.AccommodationTypeId);
        if (type is null) throw new InvalidOperationException("Accommodation type not found.");

        if (await subTypeRepository.ExistsByCodeWithinTypeAsync(command.Code, command.AccommodationTypeId))
            throw new InvalidOperationException($"Sub type code '{command.Code}' already exists for this accommodation type.");

        var subType = new AccommodationSubType(command.AccommodationTypeId, command.Code, command.Name, command.Description);
        await subTypeRepository.AddAsync(subType);
        await unitOfWork.CompleteAsync();
        return subType;
    }
}
