using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.Amenities;

public class AmenityCommandService(
    IAmenityRepository amenityRepository,
    IUnitOfWork unitOfWork) : IAmenityCommandService
{
    public async Task<Amenity> Handle(CreateAmenityCommand command)
    {
        if (await amenityRepository.ExistsByNameAsync(command.Name))
            throw new InvalidOperationException($"Amenity '{command.Name}' already exists.");

        var amenity = new Amenity(command.Name, command.Description, command.Active);
        await amenityRepository.AddAsync(amenity);
        await unitOfWork.CompleteAsync();
        return amenity;
    }

    public async Task<Amenity> Handle(UpdateAmenityCommand command)
    {
        var amenity = await amenityRepository.FindByIdAsync(command.Id);
        if (amenity is null) throw new InvalidOperationException("Amenity not found.");

        amenity.UpdateDetails(command.Name, command.Description, command.Active);
        amenityRepository.Update(amenity);
        await unitOfWork.CompleteAsync();
        return amenity;
    }

    public async Task Handle(DeleteAmenityCommand command)
    {
        var amenity = await amenityRepository.FindByIdAsync(command.Id);
        if (amenity is null) throw new InvalidOperationException("Amenity not found.");

        amenityRepository.Remove(amenity);
        await unitOfWork.CompleteAsync();
    }
}
