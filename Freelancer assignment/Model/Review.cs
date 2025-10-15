using System;

namespace Freelancer_assignment.Model
{
    public class Review
    {
        public string Id { get; set; }            // Unique ID
        public string ClientUsername { get; set; } // Who gave the review
        public string FreelancerUsername { get; set; } // Who received the review
        public int Rating { get; set; }           // e.g. 1–5 stars
        public string Comment { get; set; }       // Review message
        public DateTime Date { get; set; }        // When it was posted
    }
}
