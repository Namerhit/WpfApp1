using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public interface IProjectRepository
{
    Project GetById(int projectId);
    IEnumerable<Project> GetAll();
    void Add(Project project);
    void Update(Project project);
    void Delete(int projectId);
}