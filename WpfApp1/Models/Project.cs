using System.Collections.Generic;

namespace WpfApp1.Models;

public class Project
{
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string Description { get; set; }
    
    public List<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
    public List<Iteration> Iterations { get; set; } = new List<Iteration>();
    public TaskBoard Board { get; set; }

    public Team AssignedTeam { get; set; }
    
    public Task CreateTask()
    {
        var newTask = new Task { Title = "New Task", Status = "ToDo" };
        this.WorkItems.Add(newTask);
        return newTask;
    }

    public TaskBoard GetTaskBoard()
    {
        return this.Board;
    }
}
