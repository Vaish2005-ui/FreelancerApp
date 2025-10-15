using System;
using MongoDB.Bson;
using MongoDB.Driver;
using Freelancer_assignment.Model;

namespace Freelancer
{
    public static class MongoDBHelper
    {
        private static readonly string ConnectionString =
            "mongodb+srv://freelancerAdmin:ggeD0P8mc6gbg11t@cluster0.jqodogb.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0";

        private static readonly MongoClient Client = new MongoClient(ConnectionString);
        private static readonly IMongoDatabase Database = Client.GetDatabase("freelancer");

        public static IMongoDatabase GetDatabase()
        {
            return Database;
        }

        public static IMongoCollection<AppUser> GetUsersCollection() =>
            Database.GetCollection<AppUser>("vaishnavi");

        public static IMongoCollection<Freelancer_assignment.Model.Freelancer> GetFreelancersCollection() =>
            Database.GetCollection<Freelancer_assignment.Model.Freelancer>("freelancers");

        public static IMongoCollection<Project> GetProjectsCollection() =>
            Database.GetCollection<Project>("projects"); 

        public static IMongoCollection<Bid> GetBidsCollection() =>
            Database.GetCollection<Bid>("bids");

        public static IMongoCollection<Activity> GetActivitiesCollection() =>
            Database.GetCollection<Activity>("Activities");

        public static IMongoCollection<Freelancer_assignment.Model.Freelancer> GetClientsCollection() =>
            Database.GetCollection<Freelancer_assignment.Model.Freelancer>("clients");

        public static IMongoCollection<PortfolioItem> GetPortfolioCollection =>
            Database.GetCollection<PortfolioItem>("portfolioItems");

        // FIXED: Use consistent collection name for notifications
        public static IMongoCollection<Notification> Notifications =>
            Database.GetCollection<Notification>("notification"); // Changed from "notification" to "notifications"

        public static void InsertUserProfile(string username, string email, string profilePicPath)
        {
            var collection = GetUsersCollection();

            var newUser = new AppUser
            {
                Username = username,
                Email = email,
                PasswordHash = "",
                Role = "freelancer",
                CreatedAt = DateTime.Now
            };

            collection.InsertOne(newUser);
        }
        public static bool TestConnection()
        {
            try
            {
                Database.ListCollectionNames().FirstOrDefault();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}");
                return false;
            }
        }
    }
}