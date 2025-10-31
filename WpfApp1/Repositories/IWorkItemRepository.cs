using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public interface IWorkItemRepository
{
    WorkItem GetById(int workItemId);
    IEnumerable<WorkItem> GetByProjectId(int projectId); 
    void Add(WorkItem item);
    void Update(WorkItem item);
    void Delete(int workItemId);
}