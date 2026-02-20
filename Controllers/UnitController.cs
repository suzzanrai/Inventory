using Inventory.Dto;
using Inventory.Models;
using Inventory.Repo;
using Inventory.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Inventory.Controllers;
[AllowAnonymous]
public class UnitController : Controller
{

private readonly IUnitService _unitService;
private readonly IUnitRepo  _unitRepo;

public UnitController(IUnitService unitService, IUnitRepo unitRepo)
{
  _unitService = unitService;
  _unitRepo = unitRepo;
}

    public async Task<ActionResult> Index()
    {
      try
      {
        var units = await _unitRepo.GellAllUnits();
        return View(units);
      }
      catch (Exception e)
      {
          Console.WriteLine(e);
          throw;
      }
    }
  
      public IActionResult Create()
      {
        return View();
      }
      [HttpPost]
      public async Task<IActionResult> Create(UnitVm vm)
      {
        try
        { 
            if(!ModelState.IsValid) return View(vm);
            var dto = new UnitDto()
            {
              Descroption = vm.Description,
              Name = vm.Name,
              Symbol = vm.Symbol
            };
            
            await _unitService.AddAsync(dto);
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
          var unit = await _unitRepo.GetById(id);
          var vm = new UnitEditVm()
          {
            Id = unit.Id,
            Name = unit.Name,
            Description = unit.Description,
            Symbol = unit.Symbol,
            IsActive = unit.IsActive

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
      public async Task<IActionResult> Edit(UnitEditVm vm)
      {
        try
        { 
          if(!ModelState.IsValid) return View(vm);
          var dto = new UnitDto()
          {
            Id = vm.Id,
            Descroption = vm.Description,
            Name = vm.Name,
            Symbol = vm.Symbol,
            IsActive = vm.IsActive
          };
            
          await _unitService.UpdateAsync(dto);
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
          await _unitService.DeleteAsync(id);
          return RedirectToAction(nameof(Index));
        }
        catch (Exception e)
        {
          Console.WriteLine(e);
          throw;
        }
      }
}