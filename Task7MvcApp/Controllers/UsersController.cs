using Microsoft.AspNetCore.Mvc;
using Task7MvcApp.Models;

namespace Task7MvcApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly UsersContext _db;

        public UsersController(UsersContext db)
        {
            _db = db;
        }

        // URL: /Users/MaddieView
        public IActionResult MaddieView()
        {
            var data = _db.MyTables.ToList();
            return View(data);
        }
    }
}