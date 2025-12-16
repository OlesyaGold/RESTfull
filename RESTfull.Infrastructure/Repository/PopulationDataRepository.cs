using Microsoft.EntityFrameworkCore;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Data;

namespace RESTfull.Infrastructure.Repository
{
    public class PopulationDataRepository
    {
        private readonly Context _context;

        public PopulationDataRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PopulationData>> GetAllAsync()
        {
            return await _context.PopulationData
                .Include(p => p.District)
                .OrderByDescending(p => p.Year)
                .ToListAsync();
        }

        public async Task<PopulationData?> GetByIdAsync(int id)
        {
            return await _context.PopulationData
                .Include(p => p.District)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<PopulationData>> GetByDistrictIdAsync(int districtId)
        {
            return await _context.PopulationData
                .Where(p => p.DistrictId == districtId)
                .OrderByDescending(p => p.Year)
                .ToListAsync();
        }

        public async Task<IEnumerable<PopulationData>> GetByYearAsync(int year)
        {
            return await _context.PopulationData
                .Include(p => p.District)
                .Where(p => p.Year == year)
                .ToListAsync();
        }

        public async Task<IEnumerable<PopulationData>> GetTrendAsync(int districtId)
        {
            return await _context.PopulationData
                .Where(p => p.DistrictId == districtId)
                .OrderBy(p => p.Year)
                .ToListAsync();
        }

        public async Task<IEnumerable<PopulationData>> GetCityWideTrendAsync()
        {
            return await _context.PopulationData
                .Where(p => p.DistrictId == null)
                .OrderBy(p => p.Year)
                .ToListAsync();
        }

        public async Task AddAsync(PopulationData populationData)
        {
            await _context.PopulationData.AddAsync(populationData);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PopulationData populationData)
        {
            _context.PopulationData.Update(populationData);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var populationData = await GetByIdAsync(id);
            if (populationData != null)
            {
                _context.PopulationData.Remove(populationData);
                await _context.SaveChangesAsync();
            }
        }
    }
}
