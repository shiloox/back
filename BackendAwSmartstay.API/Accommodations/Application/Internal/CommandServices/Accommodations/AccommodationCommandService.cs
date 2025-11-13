using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.Accommodations;

public class AccommodationCommandService(
    IAccommodationRepository accommodationRepository,
    IAccommodationTypeRepository typeRepository,
    IAccommodationSubTypeRepository subTypeRepository,
    IUnitOfWork unitOfWork) : IAccommodationCommandService
{
    public async Task<Accommodation> Handle(CreateAccommodationCommand command)
    {
        var type = await typeRepository.FindByIdAsync(command.AccommodationTypeId);
        if (type is null) throw new InvalidOperationException("Accommodation type not found.");

        if (command.AccommodationSubTypeId.HasValue)
        {
            var subType = await subTypeRepository.FindByIdAsync(command.AccommodationSubTypeId.Value);
            if (subType is null || subType.AccommodationTypeId != command.AccommodationTypeId)
                throw new InvalidOperationException("Accommodation sub type does not belong to the provided type.");
        }

        var accommodation = new Accommodation(
            command.HostId,
            command.Name,
            command.Location,
            command.BasePrice,
            command.ImageUrl,
            command.Description,
            command.Status,
            command.AccommodationTypeId,
            command.AccommodationSubTypeId);

        await accommodationRepository.AddAsync(accommodation);
        await unitOfWork.CompleteAsync();
        return accommodation;
    }
}
