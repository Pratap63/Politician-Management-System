using Microsoft.EntityFrameworkCore;
using Politician_MS.Data;
using Politician_MS.Models;
using Politician_MS.ViewModel;

namespace Politician_MS.Repositories
{
    public class DesignationRepository: IDesignationRepository
    {
        private readonly AppDbContext _dbContext;

        //Dependency Injection
        public DesignationRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(DesignationViewModel designation)
        {
            var newDesignation = new Designation()
            {
                Title = designation.Title
            };

            await _dbContext.Designations.AddAsync(newDesignation);
            await  _dbContext.SaveChangesAsync();
        }

        public async Task<List<DesignationViewModel>> GetAllAsync()
        {
            var designations = await _dbContext.Designations.ToListAsync();
            List<DesignationViewModel> designationViewModels = new List<DesignationViewModel>();
            foreach (var designation in designations)
            {
                var designationViewModel = new DesignationViewModel
                {
                    DesignationId = designation.DesignationId,
                    Title = designation.Title
                };

                designationViewModels.Add(designationViewModel);
            }

            return designationViewModels;
        }

        public async Task<DesignationViewModel> GetIdAsync(int id)
        {
            var designation = await _dbContext.Designations.FindAsync(id);
            var designationViewModel = new DesignationViewModel
            {
                DesignationId = designation.DesignationId,
                Title = designation.Title
            };
            return designationViewModel;
        }

        public async Task UpdateAsync(DesignationViewModel designationUpdated)
        {
            var designation = await _dbContext.Designations.FindAsync(designationUpdated.DesignationId); ;
            designation.Title = designationUpdated.Title;

            _dbContext.Designations.Update(designation);
            await _dbContext.SaveChangesAsync();
           
        }

        public async Task DeleteAsync(int Id)
        {
            Designation designation = await _dbContext.Designations.FindAsync(Id);
            _dbContext.Designations.Remove(designation);
            await _dbContext.SaveChangesAsync();
        }
    }
}
