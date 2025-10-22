using AutoMapper;
using UserManag.EFModels;
using UserManag.Models.FMS;
using UserManag.Models.UMS;

namespace UserManag.Profiles
{
    public class UMSProfiles : Profile
    {
        public UMSProfiles()
        {
            // Define mappings here
            CreateMap<AppUser, DTOUser>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't overwrite Id
                .ForAllMembers(opts =>
                    opts.Condition((src, dest, srcMember) =>
                        srcMember != null));


            CreateMap<AppDepartment, DTODepartment>().ReverseMap();
        }
    }
}
