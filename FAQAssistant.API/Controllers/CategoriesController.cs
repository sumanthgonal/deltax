using FAQAssistant.Core.DTOs;
using FAQAssistant.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace FAQAssistant.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Get all categories
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDto>>>> GetAllCategories()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();

                return Ok(ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(categories, "Categories retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<CategoryDto>>.ErrorResponse("An error occurred while retrieving categories", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Get category by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategory(int id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);

                if (category == null)
                {
                    return NotFound(ApiResponse<CategoryDto>.ErrorResponse($"Category with ID {id} not found"));
                }

                return Ok(ApiResponse<CategoryDto>.SuccessResponse(category, "Category retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CategoryDto>.ErrorResponse("An error occurred while retrieving the category", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Create a new category
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory([FromBody] CreateCategoryDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<CategoryDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                var category = await _categoryRepository.CreateAsync(createDto);

                return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, ApiResponse<CategoryDto>.SuccessResponse(category, "Category created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CategoryDto>.ErrorResponse("An error occurred while creating the category", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Update an existing category
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(int id, [FromBody] UpdateCategoryDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<CategoryDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                var category = await _categoryRepository.UpdateAsync(id, updateDto);

                if (category == null)
                {
                    return NotFound(ApiResponse<CategoryDto>.ErrorResponse($"Category with ID {id} not found"));
                }

                return Ok(ApiResponse<CategoryDto>.SuccessResponse(category, "Category updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CategoryDto>.ErrorResponse("An error occurred while updating the category", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Delete category (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var success = await _categoryRepository.DeleteAsync(id);

                if (!success)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse($"Category with ID {id} not found"));
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while deleting the category", new[] { ex.Message }.ToList()));
            }
        }
    }
}
