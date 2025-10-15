using System.Collections.Generic;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{

    public interface IBidRepository
    {
        void PlaceBid(Bid bid);
        List<Bid> GetBidsByProjectId(string projectId);
        List<Bid> GetBidsByFreelancer(string freelancerUsername);
    }
}
