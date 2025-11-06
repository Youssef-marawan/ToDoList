using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models;

namespace ToDoList.Areas.User.Controllers
{
    [Area("User")]

    public class ItemController : Controller
    {
        private ApplicationDbContext _context = new();
        public IActionResult Index()
        {
            var Items = _context.Items.AsNoTracking().AsQueryable();
            return View(Items);
        }
        [HttpGet]
        public IActionResult CreateItem() { 

            return View();
        }
        [HttpPost]
        public IActionResult CreateItem(Item item,IFormFile file) {
            if (file != null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                item.File = fileName;
            }
            _context.Items.Add(item);
            _context.SaveChanges();

            TempData["success-message"] = "Add Task Successfully";

            return RedirectToAction(nameof(Index),"Item");
           
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.Items.FirstOrDefault(e => e.Id == id);
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Item item, IFormFile? file)
        {
            var itemID = _context.Items.AsNoTracking().FirstOrDefault(e => e.Id == item.Id);

            if (itemID == null)
                return NotFound();

            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
   
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", itemID.File);

                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);
                
                item.File = fileName;
            }
            else
            {
                item.File = itemID.File;
            }

            _context.Items.Update(item);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = _context.Items.FirstOrDefault(e => e.Id == id);

            if (item == null)
                return NotFound();

            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", item.File);

            if (System.IO.File.Exists(oldFilePath))
                System.IO.File.Delete(oldFilePath);

            _context.Items.Remove(item);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
