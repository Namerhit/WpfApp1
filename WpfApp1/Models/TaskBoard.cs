using System.Collections.Generic;

namespace WpfApp1.Models;

public class TaskBoard
{
    public int Id { get; set; }
    public string BoardName { get; set; }
    public List<string> Columns { get; set; } = new List<string>();
}