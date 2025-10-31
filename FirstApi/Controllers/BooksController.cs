using FirstApi.Model;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "The great gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
            new Book { Id = 2, Title = "To kill a Mockingword", Author = "Harper Lee", YearPublished = 1960 },
            new Book { Id = 3, Title = "The great gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
            new Book { Id = 4, Title = "The great gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
            new Book { Id = 5, Title = "Moby-Dick", Author = "Herman Melville", YearPublished = 1851 }
        };

        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }

        [HttpGet("{id}")]

        public ActionResult<Book> GetBookById(int id) {
            var book = books.FirstOrDefault(x => x.Id == id);
            if (book == null) { return NotFound(); }
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book>  AddBook(Book newBook)
        {
            if(newBook == null)
            {
                return BadRequest();
            }

            books.Add(newBook);
            return CreatedAtAction(nameof(GetBookById), new { id= newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if(book == null)
            {
                return NotFound();
            }

            book.Id = updatedBook.Id;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;
            book.Title = updatedBook.Title;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(x => x.Id == id);
            if(book == null)
            {
                return NotFound();
            }

            books.Remove(book);
            return NoContent();
        }
    }
}
