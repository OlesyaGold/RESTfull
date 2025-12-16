using Microsoft.EntityFrameworkCore;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Data;

namespace RESTfull.Infrastructure.Repository
{
    public class AgeGroupDataRepository
    {
        private readonly Context _context;

        public AgeGroupDataRepository(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AgeGroupData>> GetAllAsync()
        {
            return await _context.AgeGroupData
                .Include(a => a.District)
                .OrderByDescending(a => a.Year)
                .ThenBy(a => a.AgeGroup)
                .ToListAsync();
        }

        public async Task<AgeGroupData?> GetByIdAsync(int id)
        {
            return await _context.AgeGroupData
                .Include(a => a.District)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<AgeGroupData>> GetByDistrictAndYearAsync(int districtId, int year)
        {
            return await _context.AgeGroupData
                .Where(a => a.DistrictId == districtId && a.Year == year)
                .OrderBy(a => a.AgeGroup)
                .ToListAsync();
        }

        public async Task<IEnumerable<AgeGroupData>> GetEvolutionAsync(int districtId)
        {
            return await _context.AgeGroupData
                .Where(a => a.DistrictId == districtId)
                .OrderBy(a => a.Year)
                .ThenBy(a => a.AgeGroup)
                .ToListAsync();
        }

        public async Task<IEnumerable<AgeGroupData>> GetCityWideByYearAsync(int year)
        {
            return await _context.AgeGroupData
                .Where(a => a.DistrictId == null && a.Year == year)
                .OrderBy(a => a.AgeGroup)
                .ToListAsync();
        }

        public async Task AddAsync(AgeGroupData ageGroupData)
        {
            await _context.AgeGroupData.AddAsync(ageGroupData);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AgeGroupData ageGroupData)
        {
            _context.AgeGroupData.Update(ageGroupData);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ageGroupData = await GetByIdAsync(id);
            if (ageGroupData != null)
            {
                _context.AgeGroupData.Remove(ageGroupData);
                await _context.SaveChangesAsync();
            }
        }
    }
}
