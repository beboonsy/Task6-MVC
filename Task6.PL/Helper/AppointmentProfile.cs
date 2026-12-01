using AutoMapper;
using Task6.DAL.Models;
using Task6.ViewModels;

namespace Task6.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentViewModel>().ReverseMap();
        }
    }
}
