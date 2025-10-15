using MongoDB.Driver;
using System.Collections.Generic;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public class MongoReviewRepository
    {
        private readonly IMongoCollection<Review> reviews;

        public MongoReviewRepository(IMongoDatabase database)
        {
            reviews = database.GetCollection<Review>("reviews");
        }

        public void AddReview(Review review)
        {
            reviews.InsertOne(review);
        }

        public List<Review> GetReviewsForFreelancer(string freelancerUsername)
        {
            return reviews.Find(r => r.FreelancerUsername == freelancerUsername).ToList();
        }
    }
}
