using System.Collections.Generic;
using System.Linq;

public static class ProjectRepository
{
    private static List<Project> projects = new List<Project>();

    public static void AddProject(Project project)
    {
        projects.Add(project);
    }

    public static List<Project> GetAllProjects()
    {
        return projects.ToList();
    }
}
