using GestionsecretariaTns.Models;

namespace GestionsecretariaTns.Services
{
    public interface IServiceService
    {
        Task<List<Service>> GetAllServicesAsync();

        Task<Service?> GetServiceByIdAsync(int id);

        Task AddServiceAsync(Service service);

        Task UpdateServiceAsync(Service service);

        Task DeleteServiceAsync(int id);
    }
}