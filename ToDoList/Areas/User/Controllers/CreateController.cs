using Microsoft.AspNetCore.Mvc;

namespace ToDoList.Areas.User.Controllers
{
    [Area("User")]
    public class CreateController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            
            return View();
        }

        [HttpPost]
        public IActionResult Index(string userName)
        {
            
            if (!string.IsNullOrEmpty(userName))
            {
                Response.Cookies.Append("UserName", userName, new CookieOptions { Expires=DateTimeOffset.Now });
            }

            return RedirectToAction(nameof(Index), "Item", new {area="User"});
        }

    }
}
