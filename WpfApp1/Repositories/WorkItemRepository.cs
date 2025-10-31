using System.Collections.Generic;
using System.Data.Common;
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public class WorkItemRepository : IWorkItemRepository
{
    private readonly DbConnection _dbConnection;

    public WorkItemRepository(DbConnection connection)
    {
        _dbConnection = connection;
    }

    public WorkItem GetById(int workItemId)
    {
        Console.WriteLine($"Get Task {workItemId} from database");
        return new Models.Task() { Id = workItemId, Title = "Demo Task" }; 
    }

    public IEnumerable<WorkItem> GetByProjectId(int projectId)
    {
        Console.WriteLine($"Get all tasks for project {projectId}");
        return new List<WorkItem>();
    }

    public void Add(WorkItem item)
    {
        Console.WriteLine($"Add task '{item.Title}' to database");
    }

    public void Update(WorkItem item)
    {
        Console.WriteLine($"Update task {item.Id} in database");
    }

    public void Delete(int workItemId)
    {
        Console.WriteLine($"Delete task {workItemId} from database");
    }
}