using AutoMapper;

namespace CityInfo.API.Profiles
{
    public class PointOfInterestProfile : Profile
    {
        public PointOfInterestProfile() 
        {
            CreateMap<Entities.PointOfInterest, Models.PointOfInterestDto>();
            CreateMap<Models.CreatePointOfInterestDto, Entities.PointOfInterest>();
            CreateMap<Models.UpdatePointOfInterestDto, Entities.PointOfInterest>();
            CreateMap<Entities.PointOfInterest, Models.UpdatePointOfInterestDto>();
        }
    }
}
