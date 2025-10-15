using MongoDB.Driver;
using System.Collections.Generic;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public class MongoBidRepository : IBidRepository
    {
        private readonly IMongoCollection<Bid> bids;

        public MongoBidRepository(IMongoDatabase database)
        {
            bids = database.GetCollection<Bid>("bids");
        }

        public void PlaceBid(Bid bid)
        {
            bids.InsertOne(bid);
        }

        public List<Bid> GetBidsByProjectId(string projectName)
        {
            return bids.Find(b => b.ProjectName == projectName).ToList();
        }

        public List<Bid> GetBidsByFreelancer(string freelancerUsername)
        {
            return bids.Find(b => b.FreelancerUsername == freelancerUsername).ToList();
        }
    }
}
