using System.Collections.Generic;
using Freelancer_assignment.Model;
using MongoDB.Driver;

namespace Freelancer.Repository
{
    public class BidRepository : IBidRepository
    {
        private readonly IMongoCollection<Bid> bidsCollection;
        public BidRepository(IMongoDatabase database)
        {
            bidsCollection = database.GetCollection<Bid>("Bids");
        }

        public void PlaceBid(Bid bid)
        {
            bidsCollection.InsertOne(bid);
        }

        public List<Bid> GetBidsByFreelancer(string freelancerUsername)
        {
            return bidsCollection.Find(b => b.FreelancerUsername == freelancerUsername).ToList();
        }

        public List<Bid> GetBidsByProjectId(string projectId)
        {
            return bidsCollection.Find(b => b.ProjectName == projectId).ToList();
        }
    }
}
