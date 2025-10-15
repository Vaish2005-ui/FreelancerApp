using System.Collections.Generic;
using Freelancer;
using Freelancer_assignment.Model;
using MongoDB.Driver;

public static class ProjectRepository
{
    private static IMongoCollection<Project> projectsCollection = MongoDBHelper.GetProjectsCollection();

    public static void AddProject(Project project)
    {
        projectsCollection.InsertOne(project);
    }

    public static List<Project> GetAllProjects()
    {
        return projectsCollection.Find(_ => true).ToList();
    }

    public static void AddBid(string projectId, Bid bid)
    {
        var filter = Builders<Project>.Filter.Eq(p => p.Id, new MongoDB.Bson.ObjectId(projectId));
        var update = Builders<Project>.Update.Push(p => p.Bids, bid);
        projectsCollection.UpdateOne(filter, update);
    }
}
