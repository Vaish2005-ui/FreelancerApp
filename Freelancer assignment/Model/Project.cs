using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace Freelancer_assignment.Model
{

    public class Project
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string ClientUsername { get; set; }
        public string ClientReview { get; set; }
        public int ClientRating { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public decimal Budget { get; set; }
        public string FreelancerUsername { get; set; }
        public string Title { get; set; }
        public DateTime Deadline { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string AssignedFreelancer { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public string Review { get; set; } // Client feedback text
        public int? Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Bid> Bids { get; set; } = new List<Bid>();
    }

    public class Bid
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string ProjectName { get; set; }
        public string FreelancerUsername { get; set; }
        public decimal BidAmount { get; set; }
        public string Proposal { get; set; }
        public string Status { get; set; }
       
        public DateTime CreatedAt { get; set; }

    }

    public class PortfolioItem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string FreelancerUsername { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Technologies { get; set; }
        public string Link { get; set; } 
        public List<byte[]> Images { get; set; } = new List<byte[]>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}