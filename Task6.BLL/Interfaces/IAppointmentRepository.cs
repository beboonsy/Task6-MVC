using Task6.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Task6.BLL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAllWithDetailsAsync(string? search = null);
        Task<Appointment?> GetWithDetailsAsync(int id);
    }
}
