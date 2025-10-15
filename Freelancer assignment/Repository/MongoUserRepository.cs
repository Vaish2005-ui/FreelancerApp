using MongoDB.Driver;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<AppUser> users;

        public MongoUserRepository(IMongoDatabase database)
        {
            users = database.GetCollection<AppUser>("users");
        }

        public void RegisterUser(AppUser user)
        {
            users.InsertOne(user);
        }

        public AppUser GetUserByUsername(string username)
        {
            return users.Find(u => u.Username == username).FirstOrDefault();
        }
    }
}
