namespace WebApi.Controllers;

using Core.Contracts;
using Core.DataTransferObjects;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// REST Controller for categories`s.
/// </summary>
[ApiController]
[Route("[controller]")]
public class CategoryController : ControllerBase
{
    private readonly IUnitOfWork               _uow;
    private readonly ILogger<CategoryController> _logger;

    /// <summary>
    /// Constructor of CategoryController.
    /// </summary>
    /// <param name="uow"></param>
    /// <param name="logger"></param>
    public CategoryController(IUnitOfWork uow, ILogger<CategoryController> logger)
    {
        _uow    = uow;
        _logger = logger;
    }

    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <returns>Returns a list of category DTOs. If no categories are present it returns a 404.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategories()
    {
        var dtos =
            (await _uow.CategoryRepository.GetNoTrackingAsync())
            .Select(c => new CategoryDto(
                c.Id,
                c.Description
            )).ToList();

        if (dtos.Count == 0)
        {
            return NotFound();
        }
        
        return Ok(dtos);
    }

    
    /// <summary>
    /// Gets a category by id.
    /// </summary>
    /// <param name="id">The id of the category.</param>
    /// <returns>Returns the DTO of the category if found, 404 otherwise.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _uow.CategoryRepository.GetByIdAsync(id);
        
        if(category == null)
        {
            return NotFound();
        }

        return Ok(new CategoryDto(
            category.Id,
            category.Description
        ));
    }
}