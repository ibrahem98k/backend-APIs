using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("/[controller]")]
public class AuthorsController : ControllerBase
{
    public static List<Author> authors = new List<Author>()
    {
        new Author { Id = 1, Name = "George Orwell" },
        new Author { Id = 2, Name = "Yuval Noah Harari" }
    };

    [HttpGet]
    public ActionResult<PagedResponse<Author>> Get(
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = authors.AsQueryable();
        
        // Apply sorting
        if (!string.IsNullOrEmpty(sortBy))
        {
            Expression<Func<Author, object>> keySelector = sortBy.ToLower() switch
            {
                "name" => a => a.Name,
                "id" => a => a.Id,
                _ => a => a.Id
            };
            
            query = sortOrder?.ToLower() == "desc" 
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }
        
        var totalCount = query.Count();
        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        var response = new PagedResponse<Author>
        {
            Data = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
        
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Author> GetSingleAuthor(int id)
    {
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author is null)
            return NotFound();
        return Ok(author);
    }

    [HttpPost]
    public ActionResult CreateAuthor([FromBody] AuthorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length < 3)
            return BadRequest("Name must be at least 3 characters long");
        
        var newId = authors.Max(a => a.Id) + 1;
        var newAuthor = new Author()
        {
            Name = request.Name,
            Id = newId
        };
        authors.Add(newAuthor);
        return Created();
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateAuthor(int id, [FromBody] AuthorRequest request)
    {
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author is null)
            return NotFound();
        
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length < 3)
            return BadRequest("Name must be at least 3 characters long");
        
        author.Name = request.Name;
        
        return NoContent();
    }

    [HttpGet("search")]
    public ActionResult<PagedResponse<Author>> SearchAuthors(
        [FromQuery] string query,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var searchResults = authors
            .Where(a => a.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .AsQueryable();
        
        // Apply sorting
        if (!string.IsNullOrEmpty(sortBy))
        {
            Expression<Func<Author, object>> keySelector = sortBy.ToLower() switch
            {
                "name" => a => a.Name,
                "id" => a => a.Id,
                _ => a => a.Id
            };
            
            searchResults = sortOrder?.ToLower() == "desc" 
                ? searchResults.OrderByDescending(keySelector)
                : searchResults.OrderBy(keySelector);
        }
        
        var totalCount = searchResults.Count();
        var items = searchResults
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        var response = new PagedResponse<Author>
        {
            Data = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
        
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteAuthor(int id)
    {
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author is null)
            return NotFound();
        authors.Remove(author);
        return NoContent();
    }
}
