using AutoMapper;
using Task6.DAL.Models;
using Task6.ViewModels;

namespace Task6.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorViewModel>().ReverseMap();
        }
    }
}
