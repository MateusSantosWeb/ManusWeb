using Microsoft.AspNetCore.Mvc;
using WishListWeb.Models;
using WishListWeb.Services;

namespace WishListWeb.Controllers
{
    public class WishController : Controller
    {
        private readonly ApiServices _apiService;

        public WishController(ApiServices apiService)
        {
            _apiService = apiService;
        }

        private bool IsAuthenticated() => !string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken"));

        public async Task<IActionResult> Index()
        {
            if (!IsAuthenticated()) return RedirectToAction("Login", "Auth");
            var wishes = await _apiService.GetWishes();
            return View(wishes);
        }

        [HttpPost]
        public async Task<IActionResult> Create(WishViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _apiService.CreateWish(model);
            if (result.Success) return RedirectToAction("Index");
            ViewBag.Error = "Erro ao criar desejo";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _apiService.DeleteWish(id);
            if (!success) TempData["Error"] = "Erro ao deletar";
            return RedirectToAction("Index");
        }
    }
}