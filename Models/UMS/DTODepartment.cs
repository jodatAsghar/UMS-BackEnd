
using AutoMapper;
using UserManag.EFModels;
using UserManag.Utils;
//using FMSolution.Profiles;

namespace UserManag.Models.UMS;

public  class DTODepartment 
    //: IMapFrom<Department>
{

    public int Id { get; set; }

    public string? DepartmentId { get; set; } = null!;

    public string DepartmentCode { get; set; } = null!;

    public string DepartmentName { get; set; } = null!;

    public string? Description { get; set; }

    public string? HeadOfDepartment { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactPhone { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid Guid { get; set; }


    //public void Mapping(Profile profile)
    //{
    //    profile.CreateMap<Department, DTODepartment>()
    //    .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId))
    //    .ForMember(dest => dest.DepartmentCode, opt => opt.MapFrom(src => src.DepartmentCode))
    //    .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.DepartmentName))
    //    .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
    //    .ForMember(dest => dest.HeadOfDepartment, opt => opt.MapFrom(src => src.HeadOfDepartment))
    //    .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail))
    //    .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone))
    //    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
    //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
    //    .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Guid));
    //}


}
