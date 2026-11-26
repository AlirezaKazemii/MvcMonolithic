using Microsoft.AspNetCore.Mvc;
using MvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using MvcMonolithic.ApplicationServices.Services.Contracts;

namespace MvcMonolithic.Controllers
{
    public class ProductController : Controller
    {
        #region Private Fields
        private readonly IProductApplicationService _productApplicationService;
        #endregion

        #region Constructor
        public ProductController(IProductApplicationService productApplicationService)
        {
            _productApplicationService = productApplicationService;
        }
        #endregion

        #region [-Create-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductDto productDto)
        {
            if (!ModelState.IsValid)
                return View(productDto);

            await _productApplicationService.Create(productDto);
            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #endregion

        #region [-Get-]

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(ProductIdDto productIdDto)
        {
            var result = await _productApplicationService.GetById(productIdDto.Id);
            return View(result);
        }
        #endregion

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _productApplicationService.GetAll();
            return View(result);
        }
        #endregion

        #endregion

        #region [-Update-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProductDto productDto)
        {
            if (!ModelState.IsValid)
                return View(productDto);

            await _productApplicationService.Update(productDto);
            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(ProductIdDto productIdDto)
        {
            var result = await _productApplicationService.GetById(productIdDto.Id);

            var model = new UpdateProductDto
            {
                Id = result.Id,
                ProductName = result.ProductName,
                ProductDescription = result.ProductDescription,
                UnitPrice = result.UnitPrice,
                Quantity = result.Quantity
            };

            return View(model);
        }
        #endregion

        #endregion

        #region [-Delete-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(DeleteProductDto deleteProductDto)
        {
            await _productApplicationService.Delete(deleteProductDto);
            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Delete(ProductIdDto productIdDto)
        {
            var result = await _productApplicationService.GetById(productIdDto.Id);
            return View(result);
        }
        #endregion

        #endregion
    }
}
