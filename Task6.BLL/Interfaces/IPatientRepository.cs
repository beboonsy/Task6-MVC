using Task6.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Task6.BLL.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<IEnumerable<Patient>> GetAllAsync(string search);
        Task<Patient?> GetWithAppointmentsAsync(int id);
    }
}
