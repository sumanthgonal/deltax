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
    public class TagsController : ControllerBase
    {
        private readonly ITagRepository _tagRepository;

        public TagsController(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        /// <summary>
        /// Get all tags
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TagDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TagDto>>>> GetAllTags()
        {
            try
            {
                var tags = await _tagRepository.GetAllAsync();

                return Ok(ApiResponse<IEnumerable<TagDto>>.SuccessResponse(tags, "Tags retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<TagDto>>.ErrorResponse("An error occurred while retrieving tags", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Get tag by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TagDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse<TagDto>>> GetTag(int id)
        {
            try
            {
                var tag = await _tagRepository.GetByIdAsync(id);

                if (tag == null)
                {
                    return NotFound(ApiResponse<TagDto>.ErrorResponse($"Tag with ID {id} not found"));
                }

                return Ok(ApiResponse<TagDto>.SuccessResponse(tag, "Tag retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<TagDto>.ErrorResponse("An error occurred while retrieving the tag", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Create a new tag
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TagDto>), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<TagDto>>> CreateTag([FromBody] CreateTagDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<TagDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                var tag = await _tagRepository.CreateAsync(createDto);

                return CreatedAtAction(nameof(GetTag), new { id = tag.TagId }, ApiResponse<TagDto>.SuccessResponse(tag, "Tag created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<TagDto>.ErrorResponse("An error occurred while creating the tag", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Update an existing tag
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TagDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<TagDto>>> UpdateTag(int id, [FromBody] UpdateTagDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<TagDto>.ErrorResponse("Validation failed", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                var tag = await _tagRepository.UpdateAsync(id, updateDto);

                if (tag == null)
                {
                    return NotFound(ApiResponse<TagDto>.ErrorResponse($"Tag with ID {id} not found"));
                }

                return Ok(ApiResponse<TagDto>.SuccessResponse(tag, "Tag updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<TagDto>.ErrorResponse("An error occurred while updating the tag", new[] { ex.Message }.ToList()));
            }
        }

        /// <summary>
        /// Delete tag (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteTag(int id)
        {
            try
            {
                var success = await _tagRepository.DeleteAsync(id);

                if (!success)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse($"Tag with ID {id} not found"));
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while deleting the tag", new[] { ex.Message }.ToList()));
            }
        }
    }
}
