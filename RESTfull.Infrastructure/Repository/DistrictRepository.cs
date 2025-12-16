using Microsoft.EntityFrameworkCore;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Data;

namespace RESTfull.Infrastructure.Repository
{
    public class DistrictRepository
    {
        private readonly Context _context;

        public DistrictRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<District>> GetAllAsync()
        {
            return await _context.Districts
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<District?> GetByIdAsync(int id)
        {
            return await _context.Districts
                .Include(d => d.PopulationRecords)
                .Include(d => d.DemographicIndicators)
                .Include(d => d.AgeGroupRecords)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<District?> GetByNameAsync(string name)
        {
            return await _context.Districts
                .FirstOrDefaultAsync(d => d.Name == name);
        }

        public async Task AddAsync(District district)
        {
            await _context.Districts.AddAsync(district);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(District district)
        {
            _context.Districts.Update(district);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var district = await GetByIdAsync(id);
            if (district != null)
            {
                _context.Districts.Remove(district);
                await _context.SaveChangesAsync();
            }
        }
    }
}
