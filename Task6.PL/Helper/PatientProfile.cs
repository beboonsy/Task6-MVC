using AutoMapper;
using Task6.DAL.Models;
using Task6.ViewModels;

namespace Task6.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientViewModel>().ReverseMap();
        }
    }
}
