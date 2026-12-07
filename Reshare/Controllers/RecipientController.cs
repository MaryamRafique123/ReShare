
using Microsoft.AspNetCore.Mvc;
using Reshare.Data.Repositories;

namespace ReShare.Controllers
{
    public class RecipientController : Controller
    {
        private readonly IDonationRepository _repository;

        public RecipientController(IDonationRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var donations = _repository.GetAll();

            return View(donations);
        }
    }
}
