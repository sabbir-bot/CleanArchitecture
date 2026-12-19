using Microsoft.AspNetCore.Mvc;
using Opal.Application.Contracts;
using Opal.Domain.Entities;
using Opal.Web.Models;
using System.Diagnostics;

namespace Opal.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApplicationUnitOfWork _applicationUnitOfWork;

        public HomeController(ILogger<HomeController> logger,IApplicationUnitOfWork applicationUnitOfWork)
        {
            _logger = logger;
            _applicationUnitOfWork = applicationUnitOfWork;
        }

        public IActionResult Test()
        {
            Employee employee = new Employee { Id = Guid.NewGuid() , Name = "Sabbir", Designation = "Developer", Salary = 50000};
            _applicationUnitOfWork.Employees.Add(employee);
            _applicationUnitOfWork.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
