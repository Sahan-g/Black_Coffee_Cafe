using Black_Coffee_Cafe.Data;
using Black_Coffee_Cafe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Black_Coffee_Cafe.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public MenuController(ApplicationDbContext dbContext, IWebHostEnvironment hostEnvironment)
        {
            _context = dbContext;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            return View(_context.MenuItems.ToList());
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AddItem()
        {
            return View(new MenuItemVm());
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(MenuItemVm vm)
        {
            if (vm.Image != null)
            {
                vm.Item.ImageUrl = UploadFile(vm.Image);
            }

            await _context.MenuItems.AddAsync(vm.Item);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult EditItem(int id)
        {
            var vm = new MenuItemVm
            {
                Item = _context.MenuItems.First(i => i.Id == id),
            };
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult EditItem(MenuItemVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var itemToEdit = _context.MenuItems.FirstOrDefault(u => u.Id == vm.Item.Id);

            if (itemToEdit == null)
            {
                return View();
            }

            itemToEdit.Name = vm.Item.Name;
            itemToEdit.Price = vm.Item.Price;
            itemToEdit.Description = vm.Item.Description;
            itemToEdit.CookingMethod0 = vm.Item.CookingMethod0;
            itemToEdit.CookingMethod1 = vm.Item.CookingMethod1;
            itemToEdit.Flavor1 = vm.Item.Flavor1;
            itemToEdit.Flavor2 = vm.Item.Flavor2;
            itemToEdit.Topping0 = vm.Item.Topping0;
            itemToEdit.Topping1 = vm.Item.Topping1;
            itemToEdit.Topping2 = vm.Item.Topping2;
            itemToEdit.Topping3 = vm.Item.Topping3;

            if (vm.Image != null)
            {
                itemToEdit.ImageUrl = UploadFile(vm.Image);
            }

            _context.Update(itemToEdit);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DeleteItem(int id)
        {
            var vm = new MenuItemVm
            {
                Item = _context.MenuItems.First(i => i.Id == id),
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult DeleteItemPost(int id)
        {
            var itemToDelete = _context.MenuItems.FirstOrDefault(u => u.Id == id);

            if (itemToDelete == null)
            {
                return NotFound();
            }

            _context.MenuItems.Remove(itemToDelete);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        private string UploadFile(IFormFile image)
        {
            string filename = " ";
            if (image != null)
            {
                string uploadDirLocation = Path.Combine(_hostEnvironment.WebRootPath, "Images");
                filename = Guid.NewGuid() + "_" + image.FileName;
                string filePath = Path.Combine(uploadDirLocation, filename);
                using var fileStream = new FileStream(filePath, FileMode.Create);
                image.CopyTo(fileStream);
            }

            return filename;
        }
    }
}
