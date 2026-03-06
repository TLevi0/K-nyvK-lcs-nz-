using Microsoft.AspNetCore.Mvc;
using BookApi.Data;
using BookApi.Models;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private AppDbContext _context;
        public BooksController(AppDbContext context)
        {
        _context=context;
        }
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
           _context.Books.Add(book);
            _context.SaveChanges();

        return Ok(book);
        }

        [HttpPut("{id}/borrow")]
        public IActionResult Borrow(int id,int userId)
        {
            var book = _context.Books.Find(id);
            if (book==null)
            {
            return NotFound();
            }
            book.UserId=userId;
            _context.SaveChanges();
            return Ok(book);
        }

        [HttpGet("borrowed")]
        public IActionResult BorrowedBooks()
        {
        var books=from b in _context.Books
                        join u in _context.Users
                        on b.UserId equals u.Id
                        select new
                        {
                            b.Title,
                          b.Author,
                            u.Username
                        };






            return Ok(books.ToList());
        }
    }
}