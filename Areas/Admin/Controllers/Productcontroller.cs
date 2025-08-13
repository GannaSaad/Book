
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Book.Data.Repo.IRepo;
using Book.Models.Models;
using Book.Models.ViewModels.ProductVM;

namespace Book.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        // /Admin/Product
        public IActionResult Index()
        {
            var objProductList = _unitOfWork.Product
                .GetAll(includeProperties: "Category")
                .ToList();

            return View(objProductList);
        }

        // GET: /Admin/Product/Upsert/{id?}
        public IActionResult Upsert(int? id)
        {
            var productVM = new ProductVM
            {
                Product = new Product(),
                CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
                // create
                return View(productVM);
            }

            // update
            productVM.Product = _unitOfWork.Product.Get(u => u.Id == id);
            if (productVM.Product == null) return NotFound();

            return View(productVM);
        }

        // POST: /Admin/Product/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM productVM, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                productVM.CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                });
                return View(productVM);
            }

            var wwwRootPath = _webHostEnvironment.WebRootPath;

            if (file != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                // ensure folder exists: wwwroot/images/product
                var productFolder = Path.Combine(wwwRootPath, "images", "Product");
                if (!Directory.Exists(productFolder))
                {
                    Directory.CreateDirectory(productFolder);
                }

                // delete old image if updating
                if (!string.IsNullOrEmpty(productVM.Product.ImageUrl))
                {
                    var oldImagePath = Path.Combine(wwwRootPath, productVM.Product.ImageUrl.TrimStart('/', '\\'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // save new image
                var destPath = Path.Combine(productFolder, fileName);
                using (var stream = new FileStream(destPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // store as web-relative path
                productVM.Product.ImageUrl = "/images/Product/" + fileName;
            }

            if (productVM.Product.Id == 0)
            {
                _unitOfWork.Product.Add(productVM.Product);
            }
            else
            {
                _unitOfWork.Product.Update(productVM.Product);
            }

            _unitOfWork.Save();
            TempData["success"] = "Product saved successfully";
            return RedirectToAction(nameof(Index));
        }

        #region API CALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            var objProductList = _unitOfWork.Product
                .GetAll(includeProperties: "Category")
                .ToList();

            return Json(new { data = objProductList });
        }

        [HttpDelete]
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            if (id is null) return Json(new { success = false, message = "Invalid id" });

            var product = _unitOfWork.Product.Get(u => u.Id == id);
            if (product == null) return Json(new { success = false, message = "Not found" });

            // delete image from wwwroot if exists
            if (!string.IsNullOrWhiteSpace(product.ImageUrl))
            {
                var oldPath = Path.Combine(_webHostEnvironment.WebRootPath,
                                        product.ImageUrl.TrimStart('/', '\\'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            _unitOfWork.Product.Remove(product);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Delete Successful" });
        }


        #endregion
    }
}
