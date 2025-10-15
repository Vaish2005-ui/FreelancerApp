using System.Collections.Generic;
using MongoDB.Driver;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public class NotificationRepository
    {
        private readonly IMongoCollection<Notification> _notifications;

        public NotificationRepository()
        {
            _notifications = MongoDBHelper.Notifications;
        }

        // Send a notification (Client → Freelancer)
        public void SendNotification(Notification notification)
        {
            _notifications.InsertOne(notification);
        }

        // Get all notifications for a freelancer
        public List<Notification> GetNotificationsForFreelancer(string freelancerUsername)
        {
            return _notifications.Find(n => n.Receiver == freelancerUsername).ToList();
        }

        // Update status (Accept / Submit)
        public void UpdateNotificationStatus(string id, string newStatus)
        {
            var filter = Builders<Notification>.Filter.Eq("_id", id);
            var update = Builders<Notification>.Update.Set("Status", newStatus);
            _notifications.UpdateOne(filter, update);
        }
    }
}
