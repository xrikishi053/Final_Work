using Final_Work.Models;
using Microsoft.AspNetCore.Mvc;

namespace Final_Work.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = _context.Books.ToList();
            return Ok(books);
        }

        [HttpPut("{sku}")]
        public IActionResult UpdateBook(string sku, [FromBody] Books updatedBook)
        {
            if (updatedBook == null || sku != updatedBook.SKU)
            {
                return BadRequest(new { message = "Некорректные данные товара или артикул" });
            }

            var existingBook = _context.Books.FirstOrDefault(b => b.SKU == sku);

            if (existingBook == null)
            {
                return NotFound(new { message = "Товар с таким артикулом не найден" });
            }

            existingBook.Title = updatedBook.Title;
            existingBook.Unit = updatedBook.Unit;
            existingBook.Price = updatedBook.Price;
            existingBook.Author = updatedBook.Author;
            existingBook.Publisher = updatedBook.Publisher;
            existingBook.Category = updatedBook.Category;
            existingBook.Discount = updatedBook.Discount;
            existingBook.StockQuantity = updatedBook.StockQuantity;
            existingBook.Description = updatedBook.Description;
            existingBook.ImageName = updatedBook.ImageName;

            _context.SaveChanges();

            return Ok(new { message = "Товар успешно обновлен!" });
        }
    }
}
