using System.Collections.Generic;
using Freelancer_assignment.Model;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Freelancer.Repository
{
    public class MongoProjectRepository : IProjectRepository
    {
        private readonly IMongoCollection<Project> projects;

        public MongoProjectRepository(IMongoDatabase database)
        {
            projects = database.GetCollection<Project>("projects");
        }

        public void AddProject(Project project)
        {
            projects.InsertOne(project);
        }

        public List<Project> GetAllProjects()
        {
            return projects.Find(_ => true).ToList();
        }

        public Project GetProjectById(string projectId)
        {
            var objectId = ObjectId.Parse(projectId);   
            return projects.Find(p => p.Id == objectId).FirstOrDefault();
        }
    }
}
