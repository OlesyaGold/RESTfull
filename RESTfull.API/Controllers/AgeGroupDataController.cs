using Microsoft.AspNetCore.Mvc;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Repository;

namespace RESTfull.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AgeGroupDataController : ControllerBase
    {
        private readonly AgeGroupDataRepository _repository;
        private readonly ILogger<AgeGroupDataController> _logger;

        public AgeGroupDataController(AgeGroupDataRepository repository, ILogger<AgeGroupDataController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все данные о возрастной структуре
        /// Get all age group data records
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgeGroupData>>> GetAll()
        {
            try
            {
                var data = await _repository.GetAllAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving age group data");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить запись по ID
        /// Get age group record by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AgeGroupData>> GetById(int id)
        {
            try
            {
                var data = await _repository.GetByIdAsync(id);
                if (data == null)
                {
                    return NotFound($"Age group data with ID {id} not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving age group data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить возрастную структуру для района и года
        /// Get age distribution for district and year
        /// </summary>
        [HttpGet("district/{districtId}/year/{year}")]
        public async Task<ActionResult<IEnumerable<AgeGroupData>>> GetByDistrictAndYear(int districtId, int year)
        {
            try
            {
                var data = await _repository.GetByDistrictAndYearAsync(districtId, year);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving age group data for district {DistrictId} and year {Year}", districtId, year);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить эволюцию возрастной структуры для района
        /// Get age structure evolution over time for district
        /// </summary>
        [HttpGet("evolution/{districtId}")]
        public async Task<ActionResult<IEnumerable<AgeGroupData>>> GetEvolution(int districtId)
        {
            try
            {
                var data = await _repository.GetEvolutionAsync(districtId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving age structure evolution for district {DistrictId}", districtId);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить возрастную структуру города за год
        /// Get city-wide age distribution for specific year
        /// </summary>
        [HttpGet("citywide/year/{year}")]
        public async Task<ActionResult<IEnumerable<AgeGroupData>>> GetCityWideByYear(int year)
        {
            try
            {
                var data = await _repository.GetCityWideByYearAsync(year);
                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving city-wide age group data for year {Year}", year);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Добавить новую запись о возрастной структуре
        /// Add new age group record
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AgeGroupData>> Create([FromBody] AgeGroupData ageGroupData)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _repository.AddAsync(ageGroupData);
                return CreatedAtAction(nameof(GetById), new { id = ageGroupData.Id }, ageGroupData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating age group data");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Обновить запись о возрастной структуре
        /// Update age group record
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] AgeGroupData ageGroupData)
        {
            try
            {
                if (id != ageGroupData.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFound($"Age group data with ID {id} not found");
                }

                await _repository.UpdateAsync(ageGroupData);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating age group data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Удалить запись о возрастной структуре
        /// Delete age group record
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var data = await _repository.GetByIdAsync(id);
                if (data == null)
                {
                    return NotFound($"Age group data with ID {id} not found");
                }

                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting age group data {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
