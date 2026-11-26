using Microsoft.AspNetCore.Mvc;
using MvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using MvcMonolithic.ApplicationServices.Services.Contracts;

namespace MvcMonolithic.Controllers;

public class ProductController : Controller
{
    #region Private Fields
    private readonly IProductApplicationService _service;
    #endregion

    #region Constructor
    public ProductController(IProductApplicationService service) => _service = service;
    #endregion

    #region Get

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _service.GetAll());

    #endregion

    #region Create

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDto model)
    {
        if (!ModelState.IsValid) return View(model);
        await _service.Create(model);
        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region Details

    [HttpGet]
    public async Task<IActionResult> Details(ProductIdDto productIdDto)
    {
        try { return View(await _service.GetById(productIdDto.Id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    #endregion

    #region Update

    [HttpGet]
    public async Task<IActionResult> Edit(ProductIdDto productIdDto)
    {
        try
        {
            var product = await _service.GetById(productIdDto.Id);
            return View(new UpdateProductDto { Id = product.Id, ProductName = product.ProductName,
                ProductDescription = product.ProductDescription, UnitPrice = product.UnitPrice, Quantity = product.Quantity });
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateProductDto model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _service.Update(model);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    #endregion

    #region Delete

    [HttpGet]
    public async Task<IActionResult> Delete(ProductIdDto productIdDto)
    {
        try { return View(await _service.GetById(productIdDto.Id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(DeleteProductDto model)
    {
        try
        {
            await _service.Delete(model);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
    #endregion
}
