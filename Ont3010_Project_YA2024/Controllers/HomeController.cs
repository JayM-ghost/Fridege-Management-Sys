using Microsoft.AspNetCore.Mvc;
using Microsoft.SqlServer.Server;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models;
using System.Diagnostics;

namespace Ont3010_Project_YA2024.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(BusinessService businessService, ApplicationDbContext context, ILogger<HomeController> logger)
         : base(businessService, context) // Provide all required parameters here
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            await SetLayoutData(); // Set layout data
            return View();
        }

        public async Task<IActionResult> Privacy()
        {
            await SetLayoutData();
            return View();
        }
        public async Task<IActionResult> About()
        {
            await SetLayoutData();
            return View();
        }

        public async Task<IActionResult> Contact()
        {
            await SetLayoutData();
            return View();
        }
        public async Task<IActionResult> FAQs()
        {
            await SetLayoutData();
            return View();
        }

        public async Task<IActionResult> Products()
        {
            await SetLayoutData();
            return View();
        }

        public async Task<IActionResult> Services()
        {
            await SetLayoutData();
            return View();
        }

        public async Task<IActionResult> TermsOfService()
        {
            await SetLayoutData();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}


//1

//I am using forms authentication with Asp.Net 4. At the moment when the users click on logout link,
//    I clear the session and call FormsAuthentication.SignOut() and this prevents the users from going back to the site without a logging in again.

//Now I want to kill the session when the browser or tab is closed. I tried doing this by handling onbeforeunload event,
//but I ended up killing the session after clicking any internal links.

//Any ideas how I can do this?