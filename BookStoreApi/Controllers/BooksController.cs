using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("/[controller]")]
public class BooksController : ControllerBase
{

    private readonly List<string> allowedCategories = new List<string>()
    {
        "Novel",
        "Documentary"
    };
    public static List<Book> Books = new()
    {
        new Book() { Id = 1, Title = "Xyz", Category = "Novel" },
        new Book() { Id = 2, Title = "Abc", Category = "Documentary" },
    };


    [HttpGet]
    public ActionResult<PagedResponse<Book>> Get(
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = Books.AsQueryable();
        
        // Apply sorting
        if (!string.IsNullOrEmpty(sortBy))
        {
            Expression<Func<Book, object>> keySelector = sortBy.ToLower() switch
            {
                "title" => b => b.Title,
                "category" => b => b.Category,
                "id" => b => b.Id,
                _ => b => b.Id
            };
            
            query = sortOrder?.ToLower() == "desc" 
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);
        }
        
        var totalCount = query.Count();
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        
        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        var response = new PagedResponse<Book>
        {
            Data = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
        
        return Ok(response);
    }

    [HttpPost]
    public ActionResult CreateBook([FromBody] BookRequest request)
    {
        if (Books.Any(b => b.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
            return BadRequest("A book with this title already exists");
        
        var newId = Books.Max(b => b.Id) + 1;
        if (!allowedCategories.Contains(request.Category))
            return BadRequest("Category is invalid");
        var newBook = new Book()
        {
            Title = request.Title,
            Category = request.Category,
            Id = newId
        };
        Books.Add(newBook);
        return Created();
    }

    [HttpGet("{id:int}")]
    public ActionResult<Book> GetSingleBook(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
            return NotFound();
        return Ok(book);
    }

    [HttpPut("{id:int}")]
    public ActionResult UpdateBook(int id, [FromBody] BookRequest request)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
            return NotFound();
        
        if (!allowedCategories.Contains(request.Category))
            return BadRequest("Category is invalid");
        
        book.Title = request.Title;
        book.Category = request.Category;
        
        return NoContent();
    }

    [HttpGet("search")]
    public ActionResult<PagedResponse<Book>> SearchBooks(
        [FromQuery] string query,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var searchResults = Books
            .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
            .AsQueryable();
        
        // Apply sorting
        if (!string.IsNullOrEmpty(sortBy))
        {
            Expression<Func<Book, object>> keySelector = sortBy.ToLower() switch
            {
                "title" => b => b.Title,
                "category" => b => b.Category,
                "id" => b => b.Id,
                _ => b => b.Id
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
        
        var response = new PagedResponse<Book>
        {
            Data = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
        
        return Ok(response);
    }

    [HttpGet("category/{category}")]
    public ActionResult<PagedResponse<Book>> GetBooksByCategory(
        string category,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var booksInCategory = Books
            .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .AsQueryable();
        
        // Apply sorting
        if (!string.IsNullOrEmpty(sortBy))
        {
            Expression<Func<Book, object>> keySelector = sortBy.ToLower() switch
            {
                "title" => b => b.Title,
                "category" => b => b.Category,
                "id" => b => b.Id,
                _ => b => b.Id
            };
            
            booksInCategory = sortOrder?.ToLower() == "desc" 
                ? booksInCategory.OrderByDescending(keySelector)
                : booksInCategory.OrderBy(keySelector);
        }
        
        var totalCount = booksInCategory.Count();
        var items = booksInCategory
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        
        var response = new PagedResponse<Book>
        {
            Data = items,
            TotalCount = totalCount,
            CurrentPage = page,
            PageSize = pageSize
        };
        
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteBook(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
            return NotFound();
        Books.Remove(book);
        return NoContent();
    }

}
