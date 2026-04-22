using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleAdAuth.Data;
using SimpleAdAuth.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace SimpleAdAuth.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=SimpleAdAuth;Integrated Security=true;Trust Server Certificate=true;";

        public IActionResult Index()
        {
            var mgr = new UserRepository(_connectionString);
            var vm = new HomeViewModel
            {
                Ads = mgr.GetAllAds(),
            };

            if (User.Identity.IsAuthenticated)
            {
                var user = mgr.GetByEmail(User.Identity.Name);
                vm.UserId = user.Id;
            }
            return View(vm);
        }

        [HttpPost]
        public IActionResult DeleteAd(int id)
        {
            UserRepository repo = new UserRepository(_connectionString);
            repo.Delete(id);
            return RedirectToAction("Index");
        }

        [Authorize]
        public IActionResult MyAds()
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.GetByEmail(User.Identity.Name);
            var vm = new HomeViewModel
            {
                Ads = repo.GetAdsByUserId(user.Id),
                UserId = user.Id
            };
            return View(vm);
        }


        [Authorize]
        public IActionResult NewAd()
        {
            HomeViewModel vm = new HomeViewModel();
            UserRepository repo = new UserRepository(_connectionString);
            var user = repo.GetByEmail(User.Identity.Name);
            vm.UserId = user.Id;
            return View(vm);
        }
        [HttpPost]
        public IActionResult NewAd(Ad ad)
        {
            UserRepository repo = new UserRepository(_connectionString);
            var user = repo.GetByEmail(User.Identity.Name);
            ad.UserId = user.Id;
            repo.NewAd(ad);
            return RedirectToAction("Index");
        }


    }

}

