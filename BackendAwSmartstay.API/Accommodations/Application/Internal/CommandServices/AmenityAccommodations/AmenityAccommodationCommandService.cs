using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AmenityAccommodations;

public class AmenityAccommodationCommandService(
    IAmenityAccommodationRepository amenityAccommodationRepository,
    IAmenityRepository amenityRepository,
    IAccommodationRepository accommodationRepository,
    IUnitOfWork unitOfWork) : IAmenityAccommodationCommandService
{
    public async Task<AmenityAccommodation> Handle(AssignAmenityToAccommodationCommand command)
    {
        var amenity = await amenityRepository.FindByIdAsync(command.AmenityId);
        if (amenity is null) throw new InvalidOperationException("Amenity not found.");

        var accommodation = await accommodationRepository.FindByIdAsync(command.AccommodationId);
        if (accommodation is null) throw new InvalidOperationException("Accommodation not found.");

        if (await amenityAccommodationRepository.ExistsAsync(command.AmenityId, command.AccommodationId))
            throw new InvalidOperationException("Amenity already assigned to this accommodation.");

        var assignment = new AmenityAccommodation(command.AmenityId, command.AccommodationId);
        await amenityAccommodationRepository.AddAsync(assignment);
        await unitOfWork.CompleteAsync();
        return assignment;
    }
}
