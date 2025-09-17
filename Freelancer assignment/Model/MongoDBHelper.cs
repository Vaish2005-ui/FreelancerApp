using System;
using MongoDB.Bson;
using MongoDB.Driver;

public class MongoDBHelper
{
    private IMongoDatabase database;

    public MongoDBHelper()
    {
        var client = new MongoClient("mongodb://localhost:27017"); 
        database = client.GetDatabase("freelancer");
    }

    public void InsertUserProfile(string username, string email, string profilePicPath)
    {
        var collection = database.GetCollection<BsonDocument>("vaishnavi");

        var document = new BsonDocument
        {
            { "Username", username },
            { "Email", email },
            { "ProfilePicPath", profilePicPath },
            { "CreatedAt", DateTime.Now }
        };

        collection.InsertOne(document);
    }
}
