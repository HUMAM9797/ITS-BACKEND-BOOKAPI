using Microsoft.AspNetCore.Mvc;
using BookStoreApi;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("/authors")]
public class AuthorsController : ControllerBase
{
    public static List<Author> authors = new List<Author>
    {
        new Author { Id = 1, Name = "George Orwell" },
        new Author { Id = 2, Name = "Yuval Noah Harari" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Author>> Get()
    {
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public ActionResult<Author> GetById(int id)
    {
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author == null)
            return NotFound();
        return Ok(author);
    }

    [HttpPost]
    public ActionResult<Author> Create([FromBody] AuthorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length < 3)
            return BadRequest("Name must be at least 3 characters long.");
        var newId = authors.Any() ? authors.Max(a => a.Id) + 1 : 1;
        var newAuthor = new Author { Id = newId, Name = request.Name.Trim() };
        authors.Add(newAuthor);
        return CreatedAtAction(nameof(GetById), new { id = newAuthor.Id }, newAuthor);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var author = authors.FirstOrDefault(a => a.Id == id);
        if (author == null)
            return NotFound();
        authors.Remove(author);
        return NoContent();
    }
}
