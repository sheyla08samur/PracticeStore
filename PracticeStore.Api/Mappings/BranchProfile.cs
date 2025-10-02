//using ActividadEnClase.Api.DTOs.Branches;
//using ps.Entities;
//using AutoMapper;
//
//namespace ps.Mappings;
//
//public class BranchProfile : Profile
//{
//    public BranchProfile()
//    {
//        CreateMap<Branch, BranchDto>()
//            .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.Name))
//            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.City.Region.Name))
//            .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.City.Region.Country.Name))
//            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.Name));
//
//        CreateMap<CreateBranchDto, Branch>();
//        CreateMap<UpdateBranchDto, Branch>();
//    }
//}
//