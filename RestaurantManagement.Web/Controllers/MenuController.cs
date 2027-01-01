using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Web.Models;
using RestaurantManagement.Web.Services;

namespace RestaurantManagement.Web.Controllers;

public class MenuController : Controller
{
    private readonly MenuStore _store;

    public MenuController(MenuStore store) => _store = store;

    // GET /Menu  -> list page (see the menu)
    public IActionResult Index()
    {
        ViewData["Title"] = "Our Menu";
        return View(_store.GetAll());
    }

    // GET /Menu/Create  -> empty form (add an item)
    [HttpGet]
    public IActionResult Create() => View(new MenuItemViewModel());

    // POST /Menu/Create  -> form submitted
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MenuItemViewModel item)
    {
        if (!ModelState.IsValid) return View(item);   // show the form again with errors

        _store.Add(item);
        TempData["Message"] = $"{item.Name} was added.";
        return RedirectToAction(nameof(Index));
    }
}
