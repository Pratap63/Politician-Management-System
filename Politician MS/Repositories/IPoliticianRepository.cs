using Politician_MS.Models;
using Politician_MS.ViewModel;

namespace Politician_MS.Repositories
{
    public interface IPoliticianRepository
    {
        Task<PoliticianViewModel> GetByIdAsync(int id);
        Task<List<PoliticianViewModel>> GetAllAsync();
        Task AddAsync(PoliticianViewModel politician);
        Task UpdateAsync(PoliticianViewModel politician);
        Task DeleteAsync(int id);
        Task<List<Designation>> GetAllDesignations();
    }
}
