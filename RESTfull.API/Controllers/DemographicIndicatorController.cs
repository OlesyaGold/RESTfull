using Microsoft.AspNetCore.Mvc;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Repository;

namespace RESTfull.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DemographicIndicatorController : ControllerBase
    {
        private readonly DemographicIndicatorRepository _repository;
        private readonly ILogger<DemographicIndicatorController> _logger;

        public DemographicIndicatorController(DemographicIndicatorRepository repository, ILogger<DemographicIndicatorController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все демографические показатели
        /// Get all demographic indicators
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DemographicIndicator>>> GetAll()
        {
            try
            {
                var indicators = await _repository.GetAllAsync();
                return Ok(indicators);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving demographic indicators");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить показатель по ID
        /// Get demographic indicator by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DemographicIndicator>> GetById(int id)
        {
            try
            {
                var indicator = await _repository.GetByIdAsync(id);
                if (indicator == null)
                {
                    return NotFound($"Demographic indicator with ID {id} not found");
                }
                return Ok(indicator);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving demographic indicator {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить демографические показатели по району
        /// Get demographic indicators for specific district
        /// </summary>
        [HttpGet("district/{districtId}")]
        public async Task<ActionResult<IEnumerable<DemographicIndicator>>> GetByDistrict(int districtId)
        {
            try
            {
                var indicators = await _repository.GetByDistrictIdAsync(districtId);
                return Ok(indicators);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving demographic indicators for district {DistrictId}", districtId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить демографические показатели за год
        /// Get demographic indicators for specific year
        /// </summary>
        [HttpGet("year/{year}")]
        public async Task<ActionResult<IEnumerable<DemographicIndicator>>> GetByYear(int year)
        {
            try
            {
                var indicators = await _repository.GetByYearAsync(year);
                return Ok(indicators);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving demographic indicators for year {Year}", year);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Сравнить демографические показатели двух лет
        /// Compare demographic indicators between two years
        /// </summary>
        [HttpGet("compare/{year1}/{year2}")]
        public async Task<ActionResult<object>> CompareYears(int year1, int year2)
        {
            try
            {
                var comparison = await _repository.CompareYearsAsync(year1, year2);
                return Ok(comparison);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing years {Year1} and {Year2}", year1, year2);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Добавить новый демографический показатель
        /// Add new demographic indicator
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<DemographicIndicator>> Create([FromBody] DemographicIndicator indicator)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _repository.AddAsync(indicator);
                return CreatedAtAction(nameof(GetById), new { id = indicator.Id }, indicator);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating demographic indicator");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Обновить демографический показатель
        /// Update demographic indicator
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] DemographicIndicator indicator)
        {
            try
            {
                if (id != indicator.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFound($"Demographic indicator with ID {id} not found");
                }

                await _repository.UpdateAsync(indicator);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating demographic indicator {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Удалить демографический показатель
        /// Delete demographic indicator
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var indicator = await _repository.GetByIdAsync(id);
                if (indicator == null)
                {
                    return NotFound($"Demographic indicator with ID {id} not found");
                }

                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting demographic indicator {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
