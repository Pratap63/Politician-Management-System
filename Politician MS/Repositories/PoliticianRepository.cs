using System.IO;
using System.Net;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Politician_MS.Data;
using Politician_MS.Models;
using Politician_MS.ViewModel;

namespace Politician_MS.Repositories
{
    public class PoliticianRepository: IPoliticianRepository
    {
        private readonly AppDbContext _dbContext;

        public PoliticianRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;

        }

        public async Task AddAsync(PoliticianViewModel politician)
        {
            var newPolitician = new Politician()
            {
                Honorific = politician.Honorific,
                Name = politician.Name,
                DateOfBirth = politician.DateOfBirth,
                Gender = politician.Gender,
                Party = politician.Party,
                Constituency = politician.Constituency,
                Address = politician.Address,
                DesignationId = politician.DesignationId

            };

            await _dbContext.Politicians.AddAsync(newPolitician);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            Politician politician = await _dbContext.Politicians.FindAsync(Id);
            _dbContext.Politicians.Remove(politician);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<PoliticianViewModel>> GetAllAsync()
        {
            List<Politician> politicians = await _dbContext.Politicians
                .Include(p => p.Designation) // Include the Designation navigation property
                .ToListAsync();

            List<PoliticianViewModel> politicianViewModels = new List<PoliticianViewModel>();

            foreach (var politician in politicians)
            {
                var politicianViewModel = new PoliticianViewModel
                {
                    Honorific = politician.Honorific,
                    Id = politician.Id,
                    Name = politician.Name,
                    DateOfBirth = politician.DateOfBirth,
                    Party = politician.Party,
                    Gender = politician.Gender,
                    Constituency = politician.Constituency,
                    Address = politician.Address,
                    IsActive = politician.IsActive,
                    DesignationTitle = politician.Designation?.Title // Map Designation.Title
                };

                politicianViewModels.Add(politicianViewModel);
            }

            return politicianViewModels;
        }
        public async Task<PoliticianViewModel> GetByIdAsync(int id)
        {
            var politician = await _dbContext.Politicians.FindAsync(id);
            var politicianViewModel = new PoliticianViewModel
            {
                Honorific = politician.Honorific,
                Id = politician.Id,
                Name = politician.Name,
                Constituency = politician.Constituency,
                DateOfBirth = politician.DateOfBirth,
                Gender = politician.Gender,
                Party = politician.Party,
                Address = politician.Address,
                IsActive = politician.IsActive,
                DesignationId = politician.DesignationId
            };

            return politicianViewModel;
        }

        public async Task UpdateAsync(PoliticianViewModel politicianUpdated)
        {
            var politician = await _dbContext.Politicians.FindAsync(politicianUpdated.Id);
            if (politician == null) return;

            // Check if the DesignationId exists in the Designations table
            var designationExists = await _dbContext.Designations.AnyAsync(d => d.DesignationId == politicianUpdated.DesignationId);
            if (!designationExists)
            {
                // Optionally log or handle gracefully
                return;
            }

            politician.Honorific = politician.Honorific;
            politician.Name = politicianUpdated.Name;
            politician.DateOfBirth = politicianUpdated.DateOfBirth;
            politician.Gender = politicianUpdated.Gender;
            politician.Party = politicianUpdated.Party;
            politician.Constituency = politicianUpdated.Constituency;
            politician.Address = politicianUpdated.Address;
            politician.DesignationId = politicianUpdated.DesignationId;
            politician.IsActive = politicianUpdated.IsActive;

            _dbContext.Politicians.Update(politician);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Designation>> GetAllDesignations()
        {
            return await _dbContext.Designations.ToListAsync();
        }
    }
}
