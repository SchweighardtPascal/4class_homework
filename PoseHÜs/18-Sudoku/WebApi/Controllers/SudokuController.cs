namespace WebApi.Controllers;

using Base.Web.Controller;

using Core.Contracts;
using Core.DataTransferObjects;
using Core.Entities;

using Microsoft.AspNetCore.Mvc;

/// <summary>
/// REST Controller for sudoku`s.
/// </summary>
[ApiController]
[Route("[controller]")]
public class SudokuController : ControllerBase
{
    private readonly IUnitOfWork               _uow;
    private readonly ILogger<SudokuController> _logger;

    /// <summary>
    /// Constructor of SudokuController.
    /// </summary>
    /// <param name="uow"></param>
    /// <param name="logger"></param>
    public SudokuController(IUnitOfWork uow, ILogger<SudokuController> logger)
    {
        _uow    = uow;
        _logger = logger;
    }

    /// <summary>
    /// Gets all sudokus.
    /// </summary>
    /// <returns>Returns a list of sudoku DTOs. If no sudokus are present it returns a 404.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<SudokuDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSudokus()
    {
        var dtos =
            (await _uow.SudokuRepository.GetNoTrackingAsync())
            .Select(s => new SudokuDto(
                s.Id,
                s.Content,
                s.Description,
                s.CategoryId
            )).ToList();

        if (dtos.Count == 0)
        {
            return NotFound();
        }
        
        return Ok(dtos);
    }

    
    /// <summary>
    /// Gets a sudoku by id.
    /// </summary>
    /// <param name="id">The id of the sudoku.</param>
    /// <returns>Returns the DTO of the sudoku if found, 404 otherwise.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SudokuDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSudoku(int id)
    {
        var sudoku = await _uow.SudokuRepository.GetByIdAsync(id);
        
        if(sudoku == null)
        {
            return NotFound();
        }

        return Ok(new SudokuDto(
            sudoku.Id,
            sudoku.Content,
            sudoku.Description,
            sudoku.CategoryId
        ));
    }
}