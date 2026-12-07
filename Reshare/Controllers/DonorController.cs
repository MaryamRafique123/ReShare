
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
            // Validate Description
            if (string.IsNullOrWhiteSpace(donation.Description))
            {
                ModelState.AddModelError(
                    nameof(donation.Description),
                    "Description is required."
                );
            }

            // Check whether the request came through AJAX
            bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            // If validation fails
            if (!ModelState.IsValid)
            {
                if (isAjax)
                {
                    var errors = ModelState
                        .Where(x => x.Value!.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage)
                        );

                    return BadRequest(new
                    {
                        success = false,
                        errors = errors
                    });
                }

                return View("Index", donation);
            }

            // Save donation using Dapper
            donation.Description = donation.Description.Trim();

            _repository.Add(donation);

            // AJAX response
            if (isAjax)
            {
                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("Index", "Recipient")
                });
            }

            // Normal form submission response
            return RedirectToAction("Index", "Recipient");
        }
    }
}
