using ApiLivraria.Entities;
using ApiLivraria.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiLivraria.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BookstoreController : ControllerBase
    {
        private static List<Book> _books = new List<Book>();

        [HttpPost]
        public IActionResult CreateBook([FromBody] CreateBookInput request)
        {
            if (request.Title.Length < 2 || request.Author.Length < 2)
            {
                return BadRequest("O título e o autor devem ter pelo menos 2 caracteres.");
            }

            if (request.Price < 0 || request.Stock < 0)
            {
                return BadRequest("O preço e o estoque não podem ser negativos.");
            }

            bool isDuplicate = _books.Any(b => b.Title == request.Title && b.Author == request.Author);
            if (isDuplicate)
            {
                return Conflict("Já existe um livro com este Título e Autor.");
            }

            var newBook = new Book
            {
                Title = request.Title,
                Author = request.Author,
                Genre = request.Genre,
                Price = request.Price,
                Stock = request.Stock
            };

            _books.Add(newBook);

            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(_books);
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(Guid id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound("Livro não encontrado.");
            }

            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(Guid id, [FromBody] CreateBookInput request)
        {
            var existingBook = _books.FirstOrDefault(b => b.Id == id);

            if (existingBook == null)
            {
                return NotFound("Livro não encontrado.");
            }

            if (request.Title.Length < 2 || request.Author.Length < 2)
            {
                return BadRequest("O título e o autor devem ter pelo menos 2 caracteres.");
            }

            if (request.Price < 0 || request.Stock < 0)
            {
                return BadRequest("O preço e o estoque não podem ser negativos.");
            }

            bool isDuplicate = _books.Any(b => b.Title == request.Title && b.Author == request.Author && b.Id != id);
            if (isDuplicate)
            {
                return Conflict("Essa alteração conflita com outro livro já existente.");
            }

            existingBook.Title = request.Title;
            existingBook.Author = request.Author;
            existingBook.Genre = request.Genre;
            existingBook.Price = request.Price;
            existingBook.Stock = request.Stock;
            existingBook.UpdatedAt = DateTime.UtcNow;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(Guid id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound("Livro não encontrado.");
            }

            _books.Remove(book);

            return NoContent();
        }
    }
}