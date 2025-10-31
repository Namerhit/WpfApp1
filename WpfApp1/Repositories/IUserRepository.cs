using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Repositories;

public interface IUserRepository
{
    User GetById(int userId);
    IEnumerable<User> GetAll();
    void Add(User user);
}