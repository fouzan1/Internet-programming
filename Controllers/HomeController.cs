using Microsoft.AspNetCore.Mvc;
using prescription.Models;
using PrescriptionList.Models;

namespace PrescriptionList.Controllers
{
    public class HomeController : Controller
    {
        private PrescriptionContext context { get; set; }

        public HomeController(PrescriptionContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var Prescriptions = context.Prescriptions.OrderBy(m => m.Name).ToList();
            return View(Prescriptions);
        }
    }
}