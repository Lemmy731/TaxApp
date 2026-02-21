using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TaxCalulatorApp.Models;
using TaxCalulatorApp.Models.BusinessLogic.Interface;

namespace TaxCalulatorApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITaxCalculator _taxCalculator;

        public HomeController(ILogger<HomeController> logger, ITaxCalculator taxCalculator)
        {
            _logger = logger;
            _taxCalculator = taxCalculator;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult PageThree() 
        {
            return View();  
        }
        public IActionResult PageFour() 
        {
            return View();  
        }
        public IActionResult PageFive() 
        {
            return View();  
        }
        public IActionResult TaxForm()
        {
            return View();
        }
        [HttpPost]  
        public IActionResult PersonalIncomeTax(TaxModel taxModel)
        {
            if(ModelState.IsValid)
            {
                taxModel.Tax = _taxCalculator.Calculator(taxModel.TaxableIncome);
            }
            return View(taxModel.Tax);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
