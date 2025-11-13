using Politician_MS.Models;
using Politician_MS.ViewModel;

namespace Politician_MS.Repositories
{
    public interface IDesignationRepository
    {
        Task<DesignationViewModel> GetIdAsync(int id);
        Task<List<DesignationViewModel>> GetAllAsync();
        Task AddAsync(DesignationViewModel designation);
        Task UpdateAsync(DesignationViewModel designation);
        Task DeleteAsync(int id);
        
    }
}
