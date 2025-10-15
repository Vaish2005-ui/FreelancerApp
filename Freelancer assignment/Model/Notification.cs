using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Freelancer_assignment.Model
{
    public class Notification
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Sender { get; set; }          // client who sends
        public string Receiver { get; set; }        // freelancer who receives
        public string ProjectName { get; set; }     // which project
        public string Message { get; set; }         // notification text
        public DateTime Timestamp { get; set; }
    }
}
