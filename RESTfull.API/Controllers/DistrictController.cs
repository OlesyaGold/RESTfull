using Microsoft.AspNetCore.Mvc;
using RESTfull.Domain.Model;
using RESTfull.Infrastructure.Repository;

namespace RESTfull.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DistrictController : ControllerBase
    {
        private readonly DistrictRepository _repository;
        private readonly ILogger<DistrictController> _logger;

        public DistrictController(DistrictRepository repository, ILogger<DistrictController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Получить все районы Санкт-Петербурга
        /// Get all Saint Petersburg districts
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<District>>> GetAll()
        {
            try
            {
                var districts = await _repository.GetAllAsync();
                return Ok(districts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving districts");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Получить район по ID
        /// Get district by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<District>> GetById(int id)
        {
            try
            {
                var district = await _repository.GetByIdAsync(id);
                if (district == null)
                {
                    return NotFound($"District with ID {id} not found");
                }
                return Ok(district);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving district {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Создать новый район
        /// Create new district
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<District>> Create([FromBody] District district)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                await _repository.AddAsync(district);
                return CreatedAtAction(nameof(GetById), new { id = district.Id }, district);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating district");
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Обновить район
        /// Update district
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] District district)
        {
            try
            {
                if (id != district.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFound($"District with ID {id} not found");
                }

                await _repository.UpdateAsync(district);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating district {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Удалить район
        /// Delete district
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var district = await _repository.GetByIdAsync(id);
                if (district == null)
                {
                    return NotFound($"District with ID {id} not found");
                }

                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting district {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
