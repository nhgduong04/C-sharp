using BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Controllers
{
    public class BookController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment ;

        // GET: BookController
        public ActionResult Index()
        {
            var books = Data.Books.Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Price = b.Price,
                PublishYear = b.PublishYear,
                CoverImage = b.CoverImage,
                Description = b.Description,
                AuthorId = b.AuthorId,
                Author = Data.Authors.FirstOrDefault(a => a.Id == b.AuthorId)
            }).ToList();
            ViewBag.TopExpensiveBooks = books
                .OrderByDescending(b => b.Price)
                .Take(3)
                .ToList();
            return View(books);
        }

        // GET: BookController/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var book = Data.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            book.Author = Data.Authors.FirstOrDefault(a => a.Id == book.AuthorId);
            return View(book);
        }

        // GET: BookController/Create
        public ActionResult Create()
        {
            ViewBag.Authors = new SelectList(Data.Authors, "Id", "Name");
            return View();
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Book book, IFormFile imageFile)
        {
            // Xử lý upload ảnh trước khi validate model
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/books");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                book.CoverImage = uniqueFileName; // Gán tên file ảnh cho CoverImage
            }
            else
            {
                ModelState.AddModelError("CoverImage", "Ảnh bìa là bắt buộc");
                ViewBag.Authors = new SelectList(Data.Authors, "Id", "Name", book.AuthorId);
                return View(book);
            }

            if (ModelState.IsValid)
            {
                // Tạo Id mới
                book.Id = Data.Books.Any() ? Data.Books.Max(b => b.Id) + 1 : 1;
                Data.Books.Add(book);

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Authors = new SelectList(Data.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        // GET: BookController/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = Data.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            ViewBag.Authors = new SelectList(Data.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Book book, IFormFile imageFile)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            var existingBook = Data.Books.FirstOrDefault(b => b.Id == id);
            if (existingBook == null)
            {
                return NotFound();
            }

            // Xử lý upload ảnh mới nếu có
            if (imageFile != null && imageFile.Length > 0)
            {
                // Xóa ảnh cũ
                string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images/books", existingBook.CoverImage);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }

                // Upload ảnh mới
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/books");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                book.CoverImage = uniqueFileName; // Gán tên file ảnh mới cho CoverImage
            }
            else
            {
                book.CoverImage = existingBook.CoverImage; // Giữ nguyên ảnh cũ nếu không có ảnh mới
            }

            if (ModelState.IsValid)
            {
                // Cập nhật thông tin sách
                existingBook.Title = book.Title;
                existingBook.Price = book.Price;
                existingBook.PublishYear = book.PublishYear;
                existingBook.Description = book.Description;
                existingBook.AuthorId = book.AuthorId;
                existingBook.CoverImage = book.CoverImage;

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Authors = new SelectList(Data.Authors, "Id", "Name", book.AuthorId);
            return View(book);
        }

        // GET: BookController/Delete/5
        public ActionResult Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = Data.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            book.Author = Data.Authors.FirstOrDefault(a => a.Id == book.AuthorId);
            return View(book);
        }

        // POST: BookController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = Data.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                // Xóa ảnh
                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, "images/books", book.CoverImage);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }

                Data.Books.Remove(book);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
