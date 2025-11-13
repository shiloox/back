using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AmenityAccommodationTypes;

public class AmenityAccommodationTypeCommandService(
    IAmenityAccommodationTypeRepository mappingRepository,
    IAmenityRepository amenityRepository,
    IAccommodationTypeRepository typeRepository,
    IAccommodationSubTypeRepository subTypeRepository,
    IUnitOfWork unitOfWork) : IAmenityAccommodationTypeCommandService
{
    public async Task<AmenityAccommodationType> Handle(AssignAmenityToAccommodationTypeCommand command)
    {
        var amenity = await amenityRepository.FindByIdAsync(command.AmenityId);
        if (amenity is null) throw new InvalidOperationException("Amenity not found.");

        var type = await typeRepository.FindByIdAsync(command.AccommodationTypeId);
        if (type is null) throw new InvalidOperationException("Accommodation type not found.");

        var subType = await subTypeRepository.FindByIdAsync(command.AccommodationSubTypeId);
        if (subType is null || subType.AccommodationTypeId != command.AccommodationTypeId)
            throw new InvalidOperationException("Accommodation sub type not found for the provided type.");

        if (await mappingRepository.ExistsAsync(command.AmenityId, command.AccommodationTypeId, command.AccommodationSubTypeId))
            throw new InvalidOperationException("Amenity already assigned to accommodation sub type.");

        var mapping = new AmenityAccommodationType(command.AmenityId, command.AccommodationTypeId, command.AccommodationSubTypeId);
        await mappingRepository.AddAsync(mapping);
        await unitOfWork.CompleteAsync();
        return mapping;
    }
}
