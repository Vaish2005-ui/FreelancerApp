using System.Collections.Generic;
using Freelancer_assignment.Model;

namespace Freelancer.Repository
{
    public interface IProjectRepository
    {
        void AddProject(Project project);
        List<Project> GetAllProjects();
        Project GetProjectById(string projectId);
    }
}
