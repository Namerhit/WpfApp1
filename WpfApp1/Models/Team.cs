using System.Collections.Generic;

namespace WpfApp1.Models;

public class Team
{
    public int Id { get; set; }
    public string TeamName { get; set; }

    public List<User> Members { get; set; } = new List<User>();

    public void AddMember(User user)
    {
        Members.Add(user);
    }
}