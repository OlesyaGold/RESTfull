using Microsoft.EntityFrameworkCore;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Data;

namespace RESTfull.Infrastructure.Repository
{
    public class DemographicIndicatorRepository
    {
        private readonly Context _context;

        public DemographicIndicatorRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DemographicIndicator>> GetAllAsync()
        {
            return await _context.DemographicIndicators
                .Include(d => d.District)
                .OrderByDescending(d => d.Year)
                .ToListAsync();
        }

        public async Task<DemographicIndicator?> GetByIdAsync(int id)
        {
            return await _context.DemographicIndicators
                .Include(d => d.District)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<DemographicIndicator>> GetByDistrictIdAsync(int districtId)
        {
            return await _context.DemographicIndicators
                .Where(d => d.DistrictId == districtId)
                .OrderByDescending(d => d.Year)
                .ToListAsync();
        }

        public async Task<IEnumerable<DemographicIndicator>> GetByYearAsync(int year)
        {
            return await _context.DemographicIndicators
                .Include(d => d.District)
                .Where(d => d.Year == year)
                .ToListAsync();
        }

        public async Task<object> CompareYearsAsync(int year1, int year2)
        {
            var data1 = await _context.DemographicIndicators
                .Where(d => d.Year == year1)
                .ToListAsync();

            var data2 = await _context.DemographicIndicators
                .Where(d => d.Year == year2)
                .ToListAsync();

            return new
            {
                Year1 = year1,
                Year2 = year2,
                Data1 = data1,
                Data2 = data2
            };
        }

        public async Task AddAsync(DemographicIndicator indicator)
        {
            await _context.DemographicIndicators.AddAsync(indicator);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DemographicIndicator indicator)
        {
            _context.DemographicIndicators.Update(indicator);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var indicator = await GetByIdAsync(id);
            if (indicator != null)
            {
                _context.DemographicIndicators.Remove(indicator);
                await _context.SaveChangesAsync();
            }
        }
    }
}
