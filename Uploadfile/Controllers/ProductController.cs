using Microsoft.AspNetCore.Mvc;
using Uploadfile.Models;

namespace Uploadfile.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> ds = new();

        private readonly IWebHostEnvironment _env;

        public ProductController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View(ds);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            Product product,
            IFormFile file)
        {
            if (file != null)
            {
                string ext =
                    Path.GetExtension(file.FileName)
                    .ToLower();

                if (ext != ".jpg"
                    && ext != ".jpeg"
                    && ext != ".png")
                {
                    ViewBag.Error =
                        "Chỉ cho phép file JPG hoặc PNG";

                    return View(product);
                }

                string folder =
                    Path.Combine(
                        _env.WebRootPath,
                        "uploads",
                        "products");

                Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid() + ext;

                string filePath =
                    Path.Combine(folder, fileName);

                using (var stream =
                    new FileStream(
                        filePath,
                        FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                product.ImageUrl =
                    "/uploads/products/" + fileName;
            }

            ds.Add(product);

            return RedirectToAction(nameof(Index));
        }
    }
}