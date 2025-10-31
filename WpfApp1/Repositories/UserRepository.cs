using System.Collections.Generic;
using System.Data.Common; 
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnection _dbConnection;

    public UserRepository(DbConnection connection)
    {
        _dbConnection = connection;
    }

    public User GetById(int userId)
    {
        Console.WriteLine($"Get user {userId} from database");
        return new User { Id = userId, UserName = "Demo User" };
    }

    public IEnumerable<User> GetAll()
    {
        Console.WriteLine("Get all users from database");
        return new List<User>();
    }

    public void Add(User user)
    {
        Console.WriteLine($"Add user '{user.UserName}' to database");
    }
}