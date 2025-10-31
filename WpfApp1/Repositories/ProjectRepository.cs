using System.Collections.Generic;
using System.Data.Common;
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly DbConnection _dbConnection;

    public ProjectRepository(DbConnection connection)
    {
        _dbConnection = connection;
    }

    public Project GetById(int projectId)
    {
        Console.WriteLine($"Get project {projectId} from database");
        return new Project { Id = projectId, ProjectName = "Demo Project" };
    }

    public IEnumerable<Project> GetAll()
    {
        Console.WriteLine("Get all projects form database");
        return new List<Project>();
    }

    public void Add(Project project)
    { 
        Console.WriteLine($"Add project '{project.ProjectName}' to database");
    }

    public void Update(Project project)
    {
        Console.WriteLine($"Update project {project.Id} in database");
    }

    public void Delete(int projectId)
    {
        Console.WriteLine($"Delete project {projectId} from database");
    }
}