namespace WpfApp1.Models;

public abstract class WorkItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }

    public virtual void UpdateStatus(string newStatus)
    {
        this.Status = newStatus;
    }
}