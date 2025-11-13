using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AccommodationTypes;

public class AccommodationTypeCommandService(
    IAccommodationTypeRepository typeRepository,
    IUnitOfWork unitOfWork) : IAccommodationTypeCommandService
{
    public async Task<AccommodationType> Handle(CreateAccommodationTypeCommand command)
    {
        var normalizedCode = command.Code.Trim().ToLower();
        if (await typeRepository.ExistsByCodeAsync(normalizedCode))
            throw new InvalidOperationException($"Accommodation type code '{normalizedCode}' is already in use.");

        var type = new AccommodationType(normalizedCode, command.Name, command.Description);
        await typeRepository.AddAsync(type);
        await unitOfWork.CompleteAsync();
        return type;
    }
}
