using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AccommodationSubTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.Accommodations;
using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AmenityAccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.AmenityAccommodations;
using BackendAwSmartstay.API.Accommodations.Application.Internal.CommandServices.Amenities;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AccommodationSubTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.Accommodations;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AmenityAccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AmenityAccommodations;
using BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Interfaces.Configuration.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddAccommodationsContextServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IAccommodationTypeRepository, AccommodationTypeRepository>();
        builder.Services.AddScoped<IAccommodationSubTypeRepository, AccommodationSubTypeRepository>();
        builder.Services.AddScoped<IAccommodationRepository, AccommodationRepository>();
        builder.Services.AddScoped<IAmenityRepository, AmenityRepository>();
        builder.Services.AddScoped<IAmenityAccommodationTypeRepository, AmenityAccommodationTypeRepository>();
        builder.Services.AddScoped<IAmenityAccommodationRepository, AmenityAccommodationRepository>();

        builder.Services.AddScoped<IAccommodationTypeCommandService, AccommodationTypeCommandService>();
        builder.Services.AddScoped<IAccommodationTypeQueryService, AccommodationTypeQueryService>();
        builder.Services.AddScoped<IAccommodationSubTypeCommandService, AccommodationSubTypeCommandService>();
        builder.Services.AddScoped<IAccommodationSubTypeQueryService, AccommodationSubTypeQueryService>();
        builder.Services.AddScoped<IAccommodationCommandService, AccommodationCommandService>();
        builder.Services.AddScoped<IAccommodationQueryService, AccommodationQueryService>();
        builder.Services.AddScoped<IAmenityCommandService, AmenityCommandService>();
        builder.Services.AddScoped<IAmenityQueryService, AmenityQueryService>();
        builder.Services.AddScoped<IAmenityAccommodationTypeCommandService, AmenityAccommodationTypeCommandService>();
        builder.Services.AddScoped<IAmenityAccommodationTypeQueryService, AmenityAccommodationTypeQueryService>();
        builder.Services.AddScoped<IAmenityAccommodationCommandService, AmenityAccommodationCommandService>();
        builder.Services.AddScoped<IAmenityAccommodationQueryService, AmenityAccommodationQueryService>();
    }
}
