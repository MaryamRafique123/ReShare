using Microsoft.AspNetCore.Mvc;
using ReShare.Models;
using Reshare.Data.Repositories;

namespace ReShare.Controllers
{
    public class DonorController : Controller
    {
        private readonly IDonationRepository _repository;

        public DonorController(IDonationRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddDonation(Donation donation)
        {
            donation.Description = donation.Description?.Trim();

            _repository.Add(donation);

            return Json(new
            {
                success = true,
                redirectUrl = Url.Action("Index", "Recipient")
            });
        }
    }
}
