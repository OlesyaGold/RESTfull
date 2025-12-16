using Microsoft.AspNetCore.Mvc;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Repository;

namespace RESTfull.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PopulationDataController : ControllerBase
    {
        private readonly PopulationDataRepository _repository;
        private readonly ILogger<PopulationDataController> _logger;

        public PopulationDataController(PopulationDataRepository repository, ILogger<PopulationDataController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все записи о населении
        /// Get all population records
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PopulationData>>> GetAll()
        {
            try
            {
                var data = await _repository.GetAllAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving population data");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить запись по ID
        /// Get population record by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PopulationData>> GetById(int id)
        {
            try
            {
                var data = await _repository.GetByIdAsync(id);
                if (data == null)
                {
                    return NotFound($"Population data with ID {id} not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving population data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить данные о населении по району
        /// Get population data for specific district
        /// </summary>
        [HttpGet("district/{districtId}")]
        public async Task<ActionResult<IEnumerable<PopulationData>>> GetByDistrict(int districtId)
        {
            try
            {
                var data = await _repository.GetByDistrictIdAsync(districtId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving population data for district {DistrictId}", districtId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить данные о населении за определенный год
        /// Get population data for specific year
        /// </summary>
        [HttpGet("year/{year}")]
        public async Task<ActionResult<IEnumerable<PopulationData>>> GetByYear(int year)
        {
            try
            {
                var data = await _repository.GetByYearAsync(year);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving population data for year {Year}", year);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить тренд изменения населения для района
        /// Get population trend over time for district
        /// </summary>
        [HttpGet("trend/{districtId}")]
        public async Task<ActionResult<IEnumerable<PopulationData>>> GetTrend(int districtId)
        {
            try
            {
                var data = await _repository.GetTrendAsync(districtId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving population trend for district {DistrictId}", districtId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить тренд изменения населения для всего города
        /// Get city-wide population trend over time
        /// </summary>
        [HttpGet("trend/citywide")]
        public async Task<ActionResult<IEnumerable<PopulationData>>> GetCityWideTrend()
        {
            try
            {
                var data = await _repository.GetCityWideTrendAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving city-wide population trend");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Добавить новую запись о населении
        /// Add new population record
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PopulationData>> Create([FromBody] PopulationData populationData)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _repository.AddAsync(populationData);
                return CreatedAtAction(nameof(GetById), new { id = populationData.Id }, populationData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating population data");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Обновить запись о населении
        /// Update population record
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] PopulationData populationData)
        {
            try
            {
                if (id != populationData.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFound($"Population data with ID {id} not found");
                }

                await _repository.UpdateAsync(populationData);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating population data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Удалить запись о населении
        /// Delete population record
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var data = await _repository.GetByIdAsync(id);
                if (data == null)
                {
                    return NotFound($"Population data with ID {id} not found");
                }

                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting population data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
