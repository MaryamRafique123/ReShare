
using ReShare.Models;

namespace Reshare.Data.Repositories
{
    public interface IDonationRepository
    {
        List<Donation> GetAll();

        Donation GetById(int id);

        void Add(Donation donation);

        void Update(Donation donation);

        void Delete(int id);
    }
}
