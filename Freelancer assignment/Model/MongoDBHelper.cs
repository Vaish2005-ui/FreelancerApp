using System;
using MongoDB.Bson;
using MongoDB.Driver;

public class MongoDBHelper : IDisposable
{
    private IMongoDatabase database;
    private MongoClient client;
    private bool disposed = false;

    public MongoDBHelper()
    {
        client = new MongoClient("mongodb://localhost:27017");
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

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            disposed = true;
        }
    }
}
