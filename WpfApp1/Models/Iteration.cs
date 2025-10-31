using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public class Iteration
{
    public int Id { get; set; }
    public string IterationName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    public List<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}