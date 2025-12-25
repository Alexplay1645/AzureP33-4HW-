using AzureP33.Models;
using Microsoft.AspNetCore.Mvc;

namespace AzureP33.Controllers
{
    public class TranslatorController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new TranslatorViewModel());
        }

        [HttpPost]
        public IActionResult Index(TranslatorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.TranslatedText = model.TargetLanguage switch
            {
                "en" => $"[EN] {model.InputText}",
                "uk" => $"[UK] {model.InputText}",
                "ru" => $"[RU] {model.InputText}",
                _ => model.InputText
            };

            return View(model);
        }
    }
}
