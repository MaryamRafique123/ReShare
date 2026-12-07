
using Microsoft.AspNetCore.Mvc;
using Reshare.Data.Repositories;

namespace Reshare.ViewComponents
{
    public class DonationCountViewComponent : ViewComponent
    {
        private readonly IDonationRepository _donationRepository;

        public DonationCountViewComponent(
            IDonationRepository donationRepository)
        {
            _donationRepository = donationRepository;
        }

        public IViewComponentResult Invoke()
        {
            int count = _donationRepository.GetAll().Count;

            return Content($"Total Donations: {count}");
        }
    }
}
