using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("/[Controller]")]
public class BooksController : ControllerBase
{

    private readonly List<string> allowedCategories = new List<string>()
    {
        "Novel",
        "Documentary"
    };
    public static List<Book> Books = new()
    {
        new Book { Id = 1, Title = "Xyz", Category = "Novel" },
        new Book { Id = 2, Title = "Abc", Category = "Documentary" },
    };

    [HttpGet]
    public ActionResult<IEnumerable<Book>> Get()
    {
        return Ok(Books);
    }

    [HttpGet("{id}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound();
        return Ok(book);
    }

    [HttpGet("category/{category}")]
    public ActionResult<IEnumerable<Book>> GetByCategory(string category)
    {
        var books = Books
            .Where(b => string.Equals(b.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(books);
    }

    [HttpPost]
    public ActionResult createBook([FromBody] BookRequest request)
    {
        if (Books.Any(b => string.Equals(b.Title, request.Title, StringComparison.OrdinalIgnoreCase)))
            return BadRequest("A book with the same title already exists.");
        var newId = Books.Any() ? Books.Max(p => p.Id) + 1 : 1;
        if(!allowedCategories.Contains(request.Category))
            return BadRequest("category not allowed");
        var newBook = new Book
        {
        Id = newId,
        Title = request.Title,
        Category = request.Category
        };
        Books.Add(newBook);
        return Created("",newBook);
    }

    [HttpPut("{id}")]
    public IActionResult updateBook([FromRoute] int id, [FromBody] BookRequest request)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound("Book not found");
        if (!allowedCategories.Contains(request.Category))
            return BadRequest("category not allowed");
        book.Title = request.Title;
        book.Category = request.Category;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult deleteBook(int id)
    {
        var book = Books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound("Book not found");
        Books.Remove(book);
        return NoContent();
    }
}



