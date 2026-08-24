using Microsoft.AspNetCore.Mvc;
using ProductManagementTest.DTOs.Products;
using ProductManagementTest.Models;
using ProductManagementTest.Services;

namespace ProductManagementTest.Controllers;

public sealed class ProductsController(IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await productService.GetPagedAsync(page, pageSize, cancellationToken);
        if (!result.IsSuccess) return BadRequest(result.Error);

        return View(new PaginationViewModel<ProductDto>
        {
            Items = result.Value!.Items,
            PageNumber = result.Value.PageNumber,
            PageSize = result.Value.PageSize,
            TotalItems = result.Value.TotalItems,
            TotalPages = result.Value.TotalPages
        });
    }

    public IActionResult Create() => View(new ProductInputModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        await productService.CreateAsync(ToRequest(model), cancellationToken);
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var result = await productService.GetByIdAsync(id, cancellationToken);

        if (!result.IsSuccess)
            return NotFound();

        return View(new ProductInputModel
        {
            Id = result.Value!.Id,
            Name = result.Value.Name,
            Description = result.Value.Description,
            Price = result.Value.Price
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductInputModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await productService.UpdateAsync(id, ToRequest(model), cancellationToken);
        if (!result.IsSuccess) return NotFound();

        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await productService.GetByIdAsync(id, cancellationToken);
        return !result.IsSuccess ? NotFound() : View(result.Value);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await productService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess) return NotFound();

        TempData["Success"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private static ProductRequestDto ToRequest(ProductInputModel model) => new()
    {
        Name = model.Name,
        Description = model.Description,
        Price = model.Price
    };
}
