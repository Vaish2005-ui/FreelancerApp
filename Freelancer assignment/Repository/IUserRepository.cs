using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public interface IUserRepository
    {
        void RegisterUser(AppUser user);
        AppUser GetUserByUsername(string username);
    }
}
