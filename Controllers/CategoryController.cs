using Inventory.Dto;
using Inventory.Entities;
using Inventory.Models;
using Inventory.Repo;
using Inventory.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Inventory.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly ICategoryRepo _categoryRepo;

    public CategoryController(ICategoryService categoryService, ICategoryRepo categoryRepo)
    {
        _categoryService = categoryService;
        _categoryRepo = categoryRepo;
    }


    public async Task<IActionResult> Index()
    {
        var vm = await _categoryRepo.GetAllCategories();
        return View(vm);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoriesVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var dto = new CategoryDto()
            {
                Description = vm.Description,
                Name = vm.Name
            };
            await _categoryService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var category = await _categoryRepo.GetById(id);
            var vm = new CategoryEditVm()
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };
            return View(vm);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CategoryEditVm vm)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var category = await _categoryRepo.GetById(vm.Id);

            var dto = new CategoryDto
            {
                Id = vm.Id,
                Name = vm.Name,
                Description = vm.Description,
                IsActive = vm.IsActive

            };
            await _categoryService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _categoryService.DeltetAsync(id);
            return RedirectToAction(nameof(Index));

        }
        catch (Exception e)

        {
            Console.WriteLine(e);
            throw;
        }
    }
}