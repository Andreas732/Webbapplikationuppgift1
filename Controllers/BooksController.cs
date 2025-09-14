using BookApi.DTOs;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service) => _service = service;

    /// <summary>
    /// Hämta böcker med filter/sortering/paginering.
    /// Exempel: /api/books?tag=author:Martin&filter=year>2010&sort=desc&page=1&pageSize=10
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] BookListQuery query)
    {
        var (items, total) = await _service.GetAllAsync(query);
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _service.GetAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BookCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BookUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }

    /// <summary>
    /// Skapa bok från ISBN via OpenLibrary (extern API).
    /// </summary>
    [HttpPost("from-isbn")]
    public async Task<IActionResult> CreateFromIsbn([FromBody] BookFromIsbnDto dto)
    {
        var created = await _service.CreateFromIsbnAsync(dto.Isbn);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
}